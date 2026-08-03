#!/usr/bin/env dotnet-script
// =============================================================================
// AI Cost Estimator
// Computes a low/expected/high monthly cost range for an AI solution based on
// the cost drivers gathered in the discovery worksheet.
//
// Usage:
//   dotnet script estimate-ai-cost.csx -- \
//     --users 500 --active-ratio 0.5 --interactions-per-day 5 \
//     --pct-faq 60 --pct-multiturn 30 --pct-docanalysis 10 --pct-agentic 0 \
//     --model-tier mid --grounding true --corpus-gb 10 \
//     --licensing payg --confidence 65
//
// Arguments:
//   --users                Total potential users (int, required)
//   --active-ratio         Fraction of users active (0-1, default 0.5)
//   --interactions-per-day Interactions per active user/day (default 3)
//   --pct-faq              % simple FAQ interactions (default 100)
//   --pct-multiturn        % multi-turn interactions (default 0)
//   --pct-docanalysis      % document-analysis interactions (default 0)
//   --pct-agentic          % agentic multi-step interactions (default 0)
//   --model-tier           frontier | mid | small (default mid)
//   --grounding            true|false — RAG grounding enabled (default false)
//   --corpus-gb            Grounding corpus size in GB (default 0)
//   --licensing            payg | packs | seats (default payg)
//   --seat-price           $/user/month if licensing=seats (default 30)
//   --confidence           Confidence % from cost-drivers checklist (default 60)
//
// Output: structured JSON with monthly range, breakdown, and recommendations.
// All rates are representative planning numbers — validate against current
// vendor pricing before issuing any proposal.
// =============================================================================

using System.Text.Json;

// ---------- Argument parsing ----------
var argMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
for (int i = 0; i < Args.Count - 1; i++)
{
    if (Args[i].StartsWith("--"))
        argMap[Args[i].TrimStart('-')] = Args[i + 1];
}

double GetD(string key, double fallback) =>
    argMap.TryGetValue(key, out var v) && double.TryParse(v, out var d) ? d : fallback;
string GetS(string key, string fallback) =>
    argMap.TryGetValue(key, out var v) ? v.ToLowerInvariant() : fallback;
bool GetB(string key, bool fallback) =>
    argMap.TryGetValue(key, out var v) && bool.TryParse(v, out var b) ? b : fallback;

if (!argMap.ContainsKey("users"))
{
    Console.WriteLine(JsonSerializer.Serialize(new
    {
        error = "Missing required argument --users. See header comment for usage."
    }, new JsonSerializerOptions { WriteIndented = true }));
    return;
}

double users = GetD("users", 0);
double activeRatio = GetD("active-ratio", 0.5);
double perDay = GetD("interactions-per-day", 3);
double pctFaq = GetD("pct-faq", 100);
double pctMulti = GetD("pct-multiturn", 0);
double pctDoc = GetD("pct-docanalysis", 0);
double pctAgentic = GetD("pct-agentic", 0);
string modelTier = GetS("model-tier", "mid");
bool grounding = GetB("grounding", false);
double corpusGb = GetD("corpus-gb", 0);
string licensing = GetS("licensing", "payg");
double seatPrice = GetD("seat-price", 30);
double confidence = GetD("confidence", 60);

// Normalize mix
double mixTotal = pctFaq + pctMulti + pctDoc + pctAgentic;
if (mixTotal <= 0) { pctFaq = 100; mixTotal = 100; }
pctFaq /= mixTotal; pctMulti /= mixTotal; pctDoc /= mixTotal; pctAgentic /= mixTotal;

// ---------- Planning rates (representative; validate before proposals) ----------
// Token rates $/1M tokens (input, output)
var tokenRates = new Dictionary<string, (double In, double Out)>
{
    ["frontier"] = (8.0, 40.0),
    ["mid"]      = (1.5, 6.0),
    ["small"]    = (0.25, 1.0),
};
if (!tokenRates.ContainsKey(modelTier)) modelTier = "mid";
var (rateIn, rateOut) = tokenRates[modelTier];

// Token profiles per interaction type (input, output)
var profiles = new (double Pct, double In, double Out, string Name)[]
{
    (pctFaq,     1200,   250,  "simple-faq"),
    (pctMulti,   5000,   650,  "multi-turn"),
    (pctDoc,    20000,  1200,  "doc-analysis"),
    (pctAgentic,40000,  3000,  "agentic"),
};

// Message-pack weights and pricing
double packPrice = 200.0, packMessages = 25000.0;
var packWeights = new double[] { 1.5, 3.0, 3.0, 10.0 };

// ---------- Volume ----------
double monthlyInteractions = users * activeRatio * perDay * 22.0;

double groundingBonus = grounding ? 3000.0 : 0.0; // extra input tokens per grounded query
double inputTokens = 0, outputTokens = 0, weightedMessages = 0;
for (int i = 0; i < profiles.Length; i++)
{
    var p = profiles[i];
    double n = monthlyInteractions * p.Pct;
    inputTokens += n * (p.In + groundingBonus);
    outputTokens += n * p.Out;
    weightedMessages += n * packWeights[i];
}

// ---------- Component costs (expected) ----------
double inferenceCost = (inputTokens / 1_000_000.0) * rateIn
                     + (outputTokens / 1_000_000.0) * rateOut;

double indexCost = 0, embedRefresh = 0, oneTimeIngestion = 0;
if (grounding && corpusGb > 0)
{
    indexCost = corpusGb <= 2 ? 75 : corpusGb <= 25 ? 250 : corpusGb <= 100 ? 1000 : 2500;
    // ~150M tokens/GB text (rough), embedding at ~$0.10/1M tokens
    oneTimeIngestion = corpusGb * 150.0 * 0.10;
    embedRefresh = oneTimeIngestion * 0.15; // ~15% monthly churn assumption
}

double licensingCost = 0;
string licensingLabel;
switch (licensing)
{
    case "seats":
        licensingCost = users * seatPrice;
        licensingLabel = $"{users:N0} seats × ${seatPrice}/mo";
        break;
    case "packs":
        double packs = Math.Ceiling(weightedMessages / packMessages);
        licensingCost = packs * packPrice;
        licensingLabel = $"{packs:N0} message pack(s) ({weightedMessages:N0} weighted messages)";
        inferenceCost = 0; // inference is inside pack pricing
        break;
    default:
        licensingLabel = "Pay-as-you-go tokens (no fixed licensing)";
        break;
}

double opsCost = Math.Max(50, monthlyInteractions * 0.001); // monitoring/logging floor

double expected = inferenceCost + indexCost + embedRefresh + licensingCost + opsCost;

// ---------- Range from confidence ----------
double rangeWidth = confidence >= 80 ? 0.25 : confidence >= 60 ? 0.50 : 1.00;
double low = expected * (1 - Math.Min(rangeWidth, 0.9));
double high = expected * (1 + rangeWidth);

// ---------- Recommendations ----------
var recs = new List<string>();
if (modelTier == "frontier" && pctAgentic < 0.25)
    recs.Add("Frontier tier selected but agentic share is low — evaluate mid-tier or routed models (potential 5-20x inference savings).");
if (licensing == "payg")
    recs.Add("Pay-as-you-go selected — configure budgets, alerts, and rate limits before launch (unbounded cost risk).");
if (grounding)
    recs.Add("Grounding enabled — enable prompt caching on repeated grounding context (typical 30-70% input-token savings).");
if (licensing == "seats" && perDay < 2)
    recs.Add("Low per-user frequency — per-seat licensing may overpay; compare consumption-based break-even.");
if (confidence < 60)
    recs.Add("Confidence below 60% — complete the discovery worksheet before presenting this estimate externally.");
recs.Add("Run a 30-60 day pilot on consumption billing to validate real usage before any capacity or seat commitment.");

double totalTokens = inputTokens + outputTokens;
string rating = expected < 500 ? "Light" : expected < 5000 ? "Moderate" : expected < 25000 ? "Significant" : "Enterprise-scale";

var result = new
{
    disclaimer = "Planning estimate only. Representative rates — validate against current vendor pricing. Not a quote.",
    inputs = new
    {
        users, activeRatio, interactionsPerDay = perDay,
        interactionMix = new { faq = pctFaq, multiTurn = pctMulti, docAnalysis = pctDoc, agentic = pctAgentic },
        modelTier, grounding, corpusGb, licensing, confidencePct = confidence
    },
    volume = new
    {
        monthlyInteractions = Math.Round(monthlyInteractions),
        monthlyInputTokensM = Math.Round(inputTokens / 1_000_000.0, 1),
        monthlyOutputTokensM = Math.Round(outputTokens / 1_000_000.0, 1),
        weightedMessages = Math.Round(weightedMessages)
    },
    monthlyBreakdownUsd = new
    {
        inference = Math.Round(inferenceCost),
        groundingIndex = Math.Round(indexCost),
        embeddingRefresh = Math.Round(embedRefresh),
        licensing = Math.Round(licensingCost),
        licensingDetail = licensingLabel,
        operations = Math.Round(opsCost)
    },
    oneTimeUsd = new { dataIngestion = Math.Round(oneTimeIngestion) },
    monthlyRangeUsd = new
    {
        low = Math.Round(low),
        expected = Math.Round(expected),
        high = Math.Round(high),
        rangeWidthPct = rangeWidth * 100
    },
    rating,
    recommendations = recs
};

Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));

#!/usr/bin/env dotnet-script
// Transition Packet Scoring Script
// Grades the documents produced for a Transition Packet against the 13 required
// sections (A–M) of the Governor's Transition Memo, using weighted scoring.
// Usage: dotnet script score-transition-plan.csx -- --department-overview 4 --full-overview 3
//        --achievements 4 --active-projects 3 --legislative 4 --priority-legislative 3
//        --legislative-history 3 --early-action 4 --policy-workflows 3 --core-operations 4
//        --budget 4 --communications 3 --attachments 3

using System.Text.Json;

// Each section maps to its weight (importance to a successful handoff).
var weights = new Dictionary<string, double>
{
    ["department-overview"] = 1.5,
    ["full-overview"] = 1.2,
    ["achievements"] = 0.9,
    ["active-projects"] = 1.3,
    ["legislative"] = 1.1,
    ["priority-legislative"] = 1.1,
    ["legislative-history"] = 0.8,
    ["early-action"] = 1.3,
    ["policy-workflows"] = 0.8,
    ["core-operations"] = 1.2,
    ["budget"] = 1.5,
    ["communications"] = 0.9,
    ["attachments"] = 1.0
};

// Friendly display names for each section.
var displayNames = new Dictionary<string, string>
{
    ["department-overview"] = "A. Department Overview / Executive Summary",
    ["full-overview"] = "B. Full Department Overview",
    ["achievements"] = "C. Achievements of the Past Eight Years",
    ["active-projects"] = "D. Active & Ongoing Projects",
    ["legislative"] = "E. Legislative",
    ["priority-legislative"] = "F. Priority Legislative Needs (Next Administration)",
    ["legislative-history"] = "G. Legislative History & Context",
    ["early-action"] = "H. Recommendations for Early Action (First 60 Days)",
    ["policy-workflows"] = "I. Legislative & Policy Workflows",
    ["core-operations"] = "J. Core Operations & Processes",
    ["budget"] = "K. Budget & Financial Overview",
    ["communications"] = "L. Communications & External Relations",
    ["attachments"] = "M. Required Attachments"
};

// Parse args
var scores = new Dictionary<string, int>();
for (int i = 0; i < Args.Count - 1; i++)
{
    if (Args[i].StartsWith("--"))
    {
        string key = Args[i].TrimStart('-');
        if (int.TryParse(Args[i + 1], out int value))
        {
            scores[key] = Math.Clamp(value, 1, 5);
        }
    }
}

// Calculate weighted score (missing sections default to 1 = not started)
double totalWeightedScore = 0;
double totalWeight = 0;
var breakdown = new List<object>();

foreach (var attr in weights)
{
    int score = scores.ContainsKey(attr.Key) ? scores[attr.Key] : 1;
    double weighted = score * attr.Value;
    totalWeightedScore += weighted;
    totalWeight += attr.Value;

    breakdown.Add(new
    {
        section = displayNames[attr.Key],
        flag = attr.Key,
        rawScore = score,
        weight = attr.Value,
        weightedScore = Math.Round(weighted, 2),
        status = StatusFor(score)
    });
}

double finalScore = Math.Round(totalWeightedScore / totalWeight, 2);
string rating = finalScore switch
{
    >= 4.5 => "EXCELLENT — Review-ready; proceed to submission",
    >= 3.5 => "GOOD — Solid packet; address minor gaps before secretary review",
    >= 2.5 => "ADEQUATE — Core content present; close citation/detail gaps",
    >= 1.5 => "NEEDS WORK — Significant sections incomplete; reassign owners",
    _ => "CRITICAL — Packet not viable yet; restart artifact gathering"
};

var result = new
{
    overallScore = finalScore,
    maxPossible = 5.0,
    rating = rating,
    breakdown = breakdown,
    recommendations = GetRecommendations(scores, weights.Keys)
};

Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions
{
    WriteIndented = true
}));

static string StatusFor(int score) => score switch
{
    5 => "Review-ready",
    4 => "Minor gaps",
    3 => "Needs detail/citations",
    2 => "Major gaps",
    _ => "Not started"
};

static List<string> GetRecommendations(Dictionary<string, int> scores, IEnumerable<string> allSections)
{
    var recs = new List<string>();

    // Sections explicitly scored low
    foreach (var score in scores.Where(s => s.Value <= 2))
    {
        recs.Add(score.Key switch
        {
            "department-overview" => "URGENT: Complete the Executive Summary — mission, strategic priorities, Day-1 top 5, budget posture, partnerships.",
            "full-overview" => "Add statutory authority, org chart, program descriptions, and leadership roster.",
            "achievements" => "Compile 8-year legislative, program, infrastructure, workforce, and partnership wins.",
            "active-projects" => "URGENT: List every unfinished initiative with status, dependencies, risks, and next steps.",
            "legislative" => "Document pending, rerun, rulemaking, and federal-compliance bills.",
            "priority-legislative" => "Identify required statutory changes, funding/authority gaps, and expiring provisions.",
            "legislative-history" => "Add committee hearings, stakeholder positions, fiscal notes, and unresolved conflicts.",
            "early-action" => "URGENT: Capture high-risk deadlines, urgent clean-up bills, and time-sensitive wins for the first 60 days.",
            "policy-workflows" => "Document bill analysis, committee prep, statutory duties, and cross-agency coordination.",
            "core-operations" => "Provide step-by-step operations: regulatory, internal, grants, fiscal, IT access, key contacts.",
            "budget" => "URGENT: Complete the budget snapshot, multi-year trends, grants, contracts, fiscal risks, and calendar.",
            "communications" => "Add stakeholder lists, crisis comms protocols, and recurring public-facing duties.",
            "attachments" => "Attach org charts, contracts, grants list, IT inventory, MOUs/IGAs, SOPs, and legislation cover sheets.",
            _ => $"Improve section: {score.Key}"
        });
    }

    // Sections never scored at all (likely missing from the grading run)
    foreach (var section in allSections.Where(s => !scores.ContainsKey(s)))
    {
        recs.Add($"Section not yet graded/started: {section} — confirm it exists and score it.");
    }

    if (!recs.Any())
        recs.Add("No critical gaps found — proceed to final QA, sensitivity labeling, and submission packaging.");

    return recs;
}

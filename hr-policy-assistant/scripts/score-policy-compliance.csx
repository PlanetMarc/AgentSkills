#!/usr/bin/env dotnet-script
// Policy Compliance Scoring Script
// Evaluates an organization's HR policy coverage against key compliance areas
// Usage: dotnet script score-policy-compliance.csx -- --employment-basics 4 --compensation 5 
//        --workplace-conduct 4 --time-attendance 3 --health-safety 4 --data-privacy 3 
//        --separation 4 --performance 3 --leave-management 5 --diversity-inclusion 4

using System.Text.Json;

// Parse command-line arguments
var scores = new Dictionary<string, int>();
var weights = new Dictionary<string, double>
{
    ["employment-basics"] = 1.3,
    ["compensation"] = 1.2,
    ["workplace-conduct"] = 1.1,
    ["time-attendance"] = 1.0,
    ["health-safety"] = 1.2,
    ["data-privacy"] = 1.0,
    ["separation"] = 0.9,
    ["performance"] = 0.8,
    ["leave-management"] = 1.1,
    ["diversity-inclusion"] = 1.0
};

// Parse args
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

// Calculate weighted score
double totalWeightedScore = 0;
double totalWeight = 0;
var breakdown = new List<object>();

foreach (var attr in weights)
{
    int score = scores.ContainsKey(attr.Key) ? scores[attr.Key] : 3;
    double weighted = score * attr.Value;
    totalWeightedScore += weighted;
    totalWeight += attr.Value;
    
    breakdown.Add(new
    {
        category = attr.Key,
        rawScore = score,
        weight = attr.Value,
        weightedScore = Math.Round(weighted, 2)
    });
}

double finalScore = Math.Round(totalWeightedScore / totalWeight, 2);
string rating = finalScore switch
{
    >= 4.5 => "EXCELLENT — Comprehensive policy coverage with strong compliance posture",
    >= 3.5 => "GOOD — Solid policy foundation with minor gaps to address",
    >= 2.5 => "ADEQUATE — Basic policies in place but significant gaps exist",
    >= 1.5 => "NEEDS WORK — Critical policy gaps that expose the organization to risk",
    _ => "CRITICAL — Immediate policy development needed to mitigate legal exposure"
};

var result = new
{
    overallScore = finalScore,
    maxPossible = 5.0,
    rating = rating,
    breakdown = breakdown,
    recommendations = GetRecommendations(scores)
};

Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions 
{ 
    WriteIndented = true 
}));

static List<string> GetRecommendations(Dictionary<string, int> scores)
{
    var recs = new List<string>();
    
    foreach (var score in scores.Where(s => s.Value <= 2))
    {
        recs.Add(score.Key switch
        {
            "employment-basics" => "URGENT: Establish foundational employment policies (at-will, EEO, ADA compliance)",
            "compensation" => "URGENT: Document pay practices, overtime rules, and benefits eligibility",
            "workplace-conduct" => "Develop anti-harassment policy, code of conduct, and reporting procedures",
            "time-attendance" => "Formalize work hours, remote work policy, and FLSA-compliant timekeeping",
            "health-safety" => "URGENT: Implement OSHA-compliant safety policies and incident reporting",
            "data-privacy" => "Create employee data handling, monitoring disclosure, and BYOD policies",
            "separation" => "Document termination procedures, exit processes, and WARN Act compliance",
            "performance" => "Establish consistent review cycles, PIP procedures, and promotion criteria",
            "leave-management" => "Formalize FMLA procedures, PTO policies, and state-specific leave requirements",
            "diversity-inclusion" => "Develop DEI policy, accommodation procedures, and inclusive hiring practices",
            _ => $"Review and improve {score.Key} policies"
        });
    }
    
    if (!recs.Any())
        recs.Add("No critical gaps found — focus on regular policy reviews and updates");
    
    return recs;
}

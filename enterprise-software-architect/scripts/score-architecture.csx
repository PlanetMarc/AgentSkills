#!/usr/bin/env dotnet-script
// Architecture Scoring Script
// Evaluates an architecture proposal against quality attributes
// Usage: dotnet script score-architecture.csx -- --scalability 4 --reliability 5 --security 4 
//        --performance 3 --maintainability 4 --observability 3 --cost 4 --compliance 5 
//        --developer-experience 4 --operational-excellence 3

using System.Text.Json;

// Parse command-line arguments
var scores = new Dictionary<string, int>();
var weights = new Dictionary<string, double>
{
    ["scalability"] = 1.0,
    ["reliability"] = 1.2,
    ["security"] = 1.3,
    ["performance"] = 1.0,
    ["maintainability"] = 0.9,
    ["observability"] = 0.8,
    ["cost"] = 1.0,
    ["compliance"] = 1.1,
    ["developer-experience"] = 0.7,
    ["operational-excellence"] = 0.9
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
        attribute = attr.Key,
        rawScore = score,
        weight = attr.Value,
        weightedScore = Math.Round(weighted, 2)
    });
}

double finalScore = Math.Round(totalWeightedScore / totalWeight, 2);
string rating = finalScore switch
{
    >= 4.5 => "EXCELLENT — Production-ready architecture",
    >= 3.5 => "GOOD — Solid foundation with minor improvements needed",
    >= 2.5 => "ADEQUATE — Meets minimum requirements but has gaps",
    >= 1.5 => "NEEDS WORK — Significant architectural concerns",
    _ => "CRITICAL — Major redesign recommended"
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
            "scalability" => "Consider implementing auto-scaling and horizontal scaling patterns",
            "reliability" => "Add redundancy, health checks, and circuit breakers",
            "security" => "URGENT: Review authentication, encryption, and threat model",
            "performance" => "Profile bottlenecks and implement caching strategy",
            "maintainability" => "Improve modularity, add CI/CD automation",
            "observability" => "Implement structured logging and distributed tracing",
            "cost" => "Review resource sizing, consider reserved instances",
            "compliance" => "URGENT: Address regulatory requirements immediately",
            "developer-experience" => "Improve documentation and local dev environment",
            "operational-excellence" => "Add deployment automation and runbooks",
            _ => $"Review and improve {score.Key}"
        });
    }
    
    if (!recs.Any())
        recs.Add("No critical improvements needed — focus on continuous optimization");
    
    return recs;
}

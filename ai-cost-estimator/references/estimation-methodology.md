# AI Cost Estimation Methodology

Formulas and worked scenarios for producing low/expected/high monthly cost
ranges. Prefer running `scripts/estimate-ai-cost.csx` for the arithmetic —
this document explains the model behind it.

## Core Formulas

### Token-Based Consumption (PAYG)

```
Monthly interactions = users × active-ratio × interactions/user/day × 22 workdays

Monthly input tokens  = interactions × avg input tokens/interaction
Monthly output tokens = interactions × avg output tokens/interaction

Monthly inference cost =
    (input tokens  / 1,000,000 × input rate) +
    (output tokens / 1,000,000 × output rate)
```

### Grounded (RAG) Adjustment

```
Grounded input tokens/interaction = base input + (chunks retrieved × tokens/chunk)
   Typical: +1,500 to +6,000 input tokens per grounded query

One-time ingestion cost =
    (corpus tokens / 1,000,000 × embedding rate) + OCR cost (if scanned)

Recurring grounding cost =
    index hosting tier/month + (refresh fraction × ingestion cost/month)
```

### Message-Pack Model (Copilot Studio style)

```
Weighted messages/month =
    Σ over interaction types (count × message-unit weight)

Weights (planning): simple = 1.5, generative/grounded = 3, agentic step = 10

Packs needed = ceil(weighted messages / messages-per-pack)
Monthly cost = packs × pack price (+ projected overage)
```

### Per-Seat Model

```
Monthly cost = licensed users × seat price
Effective cost per interaction = seat price / (interactions/user/month)
→ Compare against PAYG-equivalent to find the break-even
```

### Range Construction

```
Expected = formula result with stated assumptions
Low      = Expected × (1 − range width)   e.g., ±25/50/100% by confidence
High     = Expected × (1 + range width)
```

Range width comes from the confidence score in
`references/cost-drivers-checklist.md`.

### One-Time Costs (report separately, never blend into monthly)

- Corpus ingestion/embedding, OCR
- Environment setup, index provisioning
- Implementation/professional services (separate conversation — flag it)

## Worked Scenarios

Use these as anchors when the customer can't quantify their own usage.

### Scenario A — Small Internal FAQ Bot

- 100 staff, 40% active, 3 questions/day, simple FAQ profile
- Mid-tier model, native SharePoint grounding (no dedicated index)
- ~2,640 interactions/mo; ~4M input + 0.7M output tokens/mo

| Component | Monthly (planning) |
|-----------|--------------------|
| Inference (PAYG mid-tier) | $5–$30 |
| Grounding (native) | $0 incremental |
| **Or Copilot Studio packs** | 1 pack ≈ $200 |
| **Expected range** | **$50–$250/mo** all-in |

Takeaway: at this scale, platform licensing (packs/seats) dominates, not tokens.

### Scenario B — Departmental RAG Assistant with Uploaded Documentation

- 500 staff, 50% active, 5 questions/day, mixed profile (60% FAQ, 30% multi-turn, 10% doc analysis)
- Mid-tier model + dedicated search index; 10 GB corpus, monthly refresh
- ~27,500 interactions/mo; ~140M input + 15M output tokens/mo (grounding-inflated)

| Component | Monthly (planning) |
|-----------|--------------------|
| Inference (PAYG mid-tier) | $150–$500 |
| Search index (standard tier) | $250 |
| Embedding refresh | $10–$50 |
| One-time ingestion | $100–$500 (one-time) |
| **Expected range** | **$400–$1,000/mo** + one-time |

### Scenario C — Enterprise High-Volume Agentic Solution

- 5,000 users, 60% active, 8 interactions/day, 25% agentic workflows
- Frontier model for agentic paths, small model for triage (routed)
- ~528,000 interactions/mo; multi-billion token scale

| Component | Monthly (planning) |
|-----------|--------------------|
| Inference (routed mix) | $8,000–$40,000 |
| Search/index (high tier, replicas) | $1,000–$3,000 |
| Automation/integration | $500–$2,000 |
| Monitoring/eval | $200–$1,000 |
| **Expected range** | **$10,000–$45,000/mo** |

Takeaway: at this scale evaluate PTU/reserved capacity, caching (50–90% of the
system prompt + grounding context is repeated), and aggressive model routing.

## Sensitivity Rules of Thumb

| Change | Effect on monthly cost |
|--------|------------------------|
| Frontier → mid-tier model | ÷ 5–20 |
| Add RAG grounding | × 1.5–4 on input tokens |
| Agentic vs. single-shot | × 3–15 per request |
| Prompt caching enabled | × 0.3–0.7 |
| Doubling users or frequency | × 2 (linear) |
| Output length capped at half | −30–40% (output rates dominate) |

## Presentation Rules

1. Always show the formula inputs alongside the result
2. Round to meaningful precision ($X00, not $X23.45)
3. Lead with the expected value, bound with low/high
4. Name the top 2 sensitivity drivers ("this estimate moves most with X and Y")
5. Close with the pilot recommendation: measure real usage for 30–60 days
   before any capacity commitment

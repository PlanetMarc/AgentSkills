<!--
Paste the sections below into the repo's root README.md:
1. Add the "### 4. AI Cost Estimator" block under "Skills in This Repository"
2. Add the directory tree block to the "Directory Structure" section
3. Add the scoring example to "Running the Scoring Scripts"
Then delete this file.
-->

### 4. AI Cost Estimator (`ai-cost-estimator/`)

Transforms an AI assistant into a **Senior AI Solutions Cost Advisor** that guides customer conversations about AI pricing — gathering the key cost drivers (model tier, usage volume, question complexity, grounding/RAG requirements, user base) through a structured discovery worksheet, recommending the right licensing model, and producing low/expected/high monthly cost estimates with explicit assumptions.

**What the agent gains:**
- A discovery-first decision framework (Clarify → Propose → Recommend → Validate) — never quotes a number before gathering cost drivers
- A 10-driver cost library (model tier, volume, complexity, grounding, multimodal, agentic workflows, caching, licensing fit, environments)
- Licensing model selection guide (per-seat, message packs, pay-as-you-go tokens, provisioned throughput, hybrid)
- Standardized estimate output with assumptions, one-time vs. recurring split, sensitivity analysis, and optimization opportunities
- Guardrails (e.g., never commit to a firm price, always present ranges, always flag consumption-billing risk, always recommend a pilot before capacity commitments)

**Bundled resources:**
- `references/pricing-models.md` — Licensing/pricing model comparison (per-seat, message packs, PAYG tokens, PTU) with decision matrix and vendor-neutral summary
- `references/cost-drivers-checklist.md` — 8-category weighted cost-driver checklist with confidence scoring that sets the estimate range width
- `references/estimation-methodology.md` — Core estimation formulas, three worked scenarios (small FAQ bot → enterprise agentic), and sensitivity rules of thumb
- `assets/discovery-worksheet.md` — Customer intake worksheet covering users, usage patterns, model needs, grounding, licensing context, and operations
- `assets/cost-estimate-template.md` — Customer-facing estimate document template with low/expected/high ranges and next steps
- `scripts/estimate-ai-cost.csx` — Executable C# script that computes reproducible monthly cost ranges from driver inputs and generates recommendations

<!-- Directory Structure addition -->
```
└── ai-cost-estimator/
    ├── SKILL.md                                       ← Core skill definition (YAML frontmatter + instructions)
    ├── scripts/
    │   └── estimate-ai-cost.csx                       ← Deterministic cost range calculator
    ├── references/
    │   ├── pricing-models.md                          ← Licensing model comparison + decision matrix
    │   ├── cost-drivers-checklist.md                  ← Weighted cost-driver checklist + confidence scoring
    │   └── estimation-methodology.md                  ← Formulas, worked scenarios, sensitivity rules
    └── assets/
        ├── discovery-worksheet.md                     ← Customer intake worksheet
        └── cost-estimate-template.md                  ← Customer-facing estimate template
```

<!-- Running the Scoring Scripts addition -->
```bash
# Estimate AI solution cost
dotnet script ai-cost-estimator/scripts/estimate-ai-cost.csx -- \
  --users 500 --active-ratio 0.5 --interactions-per-day 5 \
  --pct-faq 60 --pct-multiturn 30 --pct-docanalysis 10 --pct-agentic 0 \
  --model-tier mid --grounding true --corpus-gb 10 \
  --licensing payg --confidence 65
```

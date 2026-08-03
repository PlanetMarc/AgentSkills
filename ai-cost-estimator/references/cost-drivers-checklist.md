# AI Cost Drivers Checklist (Weighted)

Use this checklist during the Clarify stage. Score each driver 1–5 based on
how well it has been quantified with the customer, then use the weights to
judge estimate confidence. Drivers with high weight and low score are the
biggest sources of estimate risk.

**Scoring:** 1 = unknown/guessed · 3 = customer estimate · 5 = measured/validated data

## Driver Categories

### 1. Model Tier & Selection — Weight: 20%

- [ ] Target model tier identified (frontier / mid-tier / small)
- [ ] Task complexity justifies the tier (reasoning depth, accuracy needs)
- [ ] Multi-model routing considered (cheap model for triage, premium for hard cases)
- [ ] Fine-tuning or custom model requirements identified (usually not needed)

**Impact:** 10x–100x per-token cost difference between tiers. The single
biggest lever in most estimates.

### 2. Usage Volume — Weight: 20%

- [ ] Total user count (current and 12-month projection)
- [ ] Active user ratio (rarely 100% — typical internal adoption is 30–70%)
- [ ] Questions/interactions per active user per day
- [ ] Peak vs. average load pattern (spiky workloads affect PTU/pack sizing)
- [ ] Seasonality or event-driven surges

**Impact:** Linear multiplier on all consumption costs.

### 3. Question Complexity & Interaction Pattern — Weight: 15%

- [ ] Interaction mix estimated: % simple FAQ / % multi-turn / % document analysis / % agentic
- [ ] Average conversation length (turns per session)
- [ ] Average input tokens per turn (including system prompt + grounding context)
- [ ] Average output tokens per turn (concise answers vs. long generations)

**Typical token profiles per interaction:**

| Pattern | Input tokens | Output tokens |
|---------|-------------|---------------|
| Simple FAQ | 500–2,000 | 100–400 |
| Multi-turn conversation | 2,000–8,000 | 300–1,000 |
| Document analysis | 5,000–50,000 | 500–2,000 |
| Agentic multi-step | 10,000–100,000+ | 1,000–5,000 |

### 4. Grounding / RAG Requirements — Weight: 15%

- [ ] Will internal documentation be uploaded/grounded? (yes/no)
- [ ] Corpus size (GB, document count, page count)
- [ ] Refresh frequency (static / monthly / weekly / real-time)
- [ ] Grounding mechanism: native (SharePoint/Graph) vs. dedicated vector index
- [ ] Retrieval depth per query (chunks retrieved × chunk size = added input tokens)
- [ ] OCR/document-intelligence needs for scanned content

**Impact:** Adds one-time ingestion/embedding cost, recurring index hosting,
and 1,000–10,000 extra input tokens per grounded query.

### 5. Integration & Architecture Complexity — Weight: 10%

- [ ] Connectors and APIs required (standard vs. premium vs. custom)
- [ ] Automation flows (e.g., Power Automate) triggered per interaction
- [ ] MCP servers / custom tools invoked
- [ ] Channels (Teams, web, intranet, external site)

### 6. Multimodal Requirements — Weight: 5%

- [ ] Image input/analysis
- [ ] Audio transcription / voice interface
- [ ] Image or video generation

**Impact:** 2x–10x cost vs. text-only for affected interactions.

### 7. Environment, Governance & Operations — Weight: 10%

- [ ] Dev/test/prod environment strategy
- [ ] Monitoring, logging, and evaluation tooling
- [ ] Budgets, alerts, and rate limits configured (mandatory for PAYG)
- [ ] Compliance/data-residency constraints that force specific (pricier) SKUs
- [ ] Prompt/agent maintenance effort (who tunes it, how often)

### 8. Optimization Potential — Weight: 5%

- [ ] Prompt caching applicability (repeated system prompt / grounding context)
- [ ] Batch processing applicability (async workloads)
- [ ] Response length controls (max output tokens)
- [ ] Session/context truncation strategy

**Impact:** Combined optimizations commonly reduce consumption cost 30–70%.

## Confidence Scoring

Weighted confidence = Σ (category score × weight) / 5 × 100%

| Confidence | Interpretation | Estimate range width |
|------------|----------------|----------------------|
| 80–100% | Validated inputs | Present ±25% range |
| 60–79% | Reasonable estimates | Present ±50% range |
| 40–59% | Rough assumptions | Present ±100% range; recommend discovery |
| < 40% | Mostly unknown | Do not estimate — run the discovery worksheet first |

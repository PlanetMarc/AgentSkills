# AI Pricing & Licensing Models Reference

> **Note:** Vendor list prices change frequently. All dollar figures below are
> representative planning numbers for estimation only. Validate against current
> published pricing before issuing any proposal.

## 1. Per-Seat Licensing

**Examples:** Microsoft 365 Copilot, GitHub Copilot, ChatGPT Team/Enterprise seats

| Attribute | Detail |
|-----------|--------|
| Billing basis | Fixed $/user/month (typically $20–$40/user/mo) |
| Cost predictability | ✅ Excellent — flat and budgetable |
| Best for | Broad knowledge-worker productivity where most users engage regularly |
| Break-even logic | Justified when per-user consumption value exceeds seat price |
| Risk | ❌ Paying for inactive seats; license true-up complexity |

**When to recommend:** The customer wants general-purpose AI assistance across
a large portion of the workforce, embedded in tools they already use, with
predictable budgeting.

**When to avoid:** A small subset of users generates most usage, or the use
case is a single-purpose agent (per-seat overpays for narrow scenarios).

## 2. Message / Capacity Packs

**Examples:** Microsoft Copilot Studio message packs, Power Platform capacity add-ons

| Attribute | Detail |
|-----------|--------|
| Billing basis | Prepaid message capacity (e.g., ~25,000 messages/pack/month) plus pay-as-you-go overage |
| Message metering | Different actions consume different message counts (classic answer vs. generative answer vs. agent action/autonomous step) |
| Cost predictability | ✅ Good with known volume; ⚠️ overage risk on spikes |
| Best for | Departmental custom agents (intake bots, HR assistants, IT helpdesk) |
| Risk | ⚠️ Generative/agentic responses consume multiple message units — model the *weighted* message rate, not raw conversation count |

**Estimation guidance:**
- Simple Q&A turn ≈ 1–2 message units
- Generative (grounded) answer ≈ 2–4 message units
- Agentic/autonomous action step ≈ 5–25 message units
- Weighted messages/month = Σ (interaction type × frequency × unit weight)

**When to recommend:** Custom agents built in Copilot Studio for internal
teams; the customer has M365 and wants low-code build with tenant governance.

## 3. Pay-As-You-Go Token Consumption

**Examples:** Azure OpenAI / Azure AI Foundry, OpenAI API, Anthropic API, Google Vertex AI

| Attribute | Detail |
|-----------|--------|
| Billing basis | $/1M tokens, separate input and output rates; output typically 3–5x input rate |
| Cost predictability | ❌ Variable — scales directly with usage |
| Best for | Custom applications, variable/spiky workloads, development phases |
| Risk | ❌ Unbounded cost without budgets/alerts/rate limits — always recommend guardrails |

**Representative per-token tiers (planning numbers only):**

| Tier | Example Class | Input $/1M tokens | Output $/1M tokens |
|------|--------------|-------------------|--------------------|
| Frontier / premium | Top reasoning models | $2.50–$15 | $10–$75 |
| Mid-tier | Balanced general models | $0.25–$3 | $1–$15 |
| Small / economy | Fast lightweight models | $0.05–$0.50 | $0.20–$2 |

**Cost levers:**
- **Prompt caching:** up to 50–90% discount on repeated context
- **Batch API:** typically ~50% discount for async, non-interactive workloads
- **Model right-sizing:** the largest single lever — 10x–100x difference between tiers

## 4. Provisioned Throughput (PTU / Reserved Capacity)

**Examples:** Azure OpenAI Provisioned Throughput Units, reserved capacity commitments

| Attribute | Detail |
|-----------|--------|
| Billing basis | Fixed monthly/annual reservation for guaranteed throughput |
| Cost predictability | ✅ Excellent — fixed cost regardless of usage |
| Best for | High, steady, latency-sensitive production volume |
| Break-even logic | Typically justified when sustained utilization > ~60–70% of the PAYG-equivalent spend |
| Risk | ❌ Paying for idle capacity; commitment lock-in |

**When to recommend:** Production workloads with proven, steady volume — after
a PAYG pilot has validated real consumption patterns. Never recommend PTU
before usage data exists.

## 5. Supporting Service Costs (often forgotten)

These apply mainly to grounded/RAG solutions and custom builds:

| Service | Billing | Typical Range (planning) |
|---------|---------|--------------------------|
| Vector/search index (e.g., Azure AI Search) | Tier/month | $75–$1,000+/mo by tier |
| Embedding generation | $/1M tokens | $0.02–$0.13/1M tokens (one-time + refresh) |
| Document intelligence / OCR | $/1K pages | $1.50–$10/1K pages |
| Storage (blob/Dataverse) | $/GB/month | Cents/GB (blob) to $/GB (Dataverse) |
| Automation (e.g., Power Automate premium) | $/user or /flow/month | $15–$100+/mo |
| Monitoring / logging | Ingestion-based | Usually small, non-zero |

## 6. Vendor-Neutral Comparison Summary

| Consideration | Microsoft-Centric | OpenAI Direct | Anthropic | Google |
|---------------|-------------------|---------------|-----------|--------|
| Enterprise M365 integration | ✅ Native | ⚠️ Via API | ⚠️ Via API | ⚠️ Via API |
| Tenant data governance | ✅ In-tenant options | Enterprise controls | Enterprise controls | Enterprise controls |
| Pricing structures | Seat + pack + token + PTU | Token + seat | Token + seat | Token + seat |
| Low-code agent builder | Copilot Studio | GPT builder | — | Agent Builder |
| Typical fit | M365-standardized orgs | Custom apps | Custom apps / long context | GCP-standardized orgs |

## Decision Matrix

| Scenario | Recommended Model |
|----------|-------------------|
| Org-wide productivity assistant | Per-seat |
| Departmental intake/helpdesk agent | Message packs (Copilot Studio) |
| Custom customer-facing app, unknown volume | PAYG tokens + budgets/alerts |
| Proven high steady volume | PTU / reserved |
| Pilot / PoC phase | PAYG tokens or trial packs — always |

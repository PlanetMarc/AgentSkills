# AI Solution Cost Estimate

> **Disclaimer:** This is a planning estimate, not a quote. Figures are ranges
> based on stated assumptions and representative vendor pricing, which changes
> frequently. Final pricing requires a formal proposal.

| | |
|---|---|
| **Customer** | [Name] |
| **Prepared by** | [Advisor] |
| **Date** | [Date] |
| **Use case** | [One-line description] |
| **Confidence level** | [XX% per cost-drivers checklist → ±YY% range] |

## 1. Executive Summary

[2-3 sentences: the scenario, the recommended licensing approach, and the
expected monthly range. Example: "A grounded intake assistant for ~250 staff
in Microsoft Teams. Recommended approach is Copilot Studio message packs with
SharePoint grounding. Expected platform cost is $X–$Y/month plus a one-time
setup of $Z."]

## 2. Assumptions

| # | Assumption | Value | Source |
|---|-----------|-------|--------|
| 1 | Total users | | [C]/[E]/[M] |
| 2 | Active-user ratio | | |
| 3 | Interactions per active user/day | | |
| 4 | Interaction mix | | |
| 5 | Model tier | | |
| 6 | Grounding corpus size / refresh | | |
| 7 | Licensing model | | |

## 3. Monthly Cost Estimate

| Component | Low | Expected | High |
|-----------|-----|----------|------|
| Inference / messages | $ | $ | $ |
| Grounding (index, refresh) | $ | $ | $ |
| Licensing (seats/packs) | $ | $ | $ |
| Integration & automation | $ | $ | $ |
| Monitoring & operations | $ | $ | $ |
| **Total monthly** | **$** | **$** | **$** |

## 4. One-Time Costs

| Component | Estimate | Notes |
|-----------|----------|-------|
| Data ingestion / embedding | $ | |
| Environment setup | $ | |
| Implementation services | Separate proposal | Scoped independently |

## 5. Licensing Recommendation

**Recommended:** [Model]

```
✅ Advantage: [why it fits]
⚠️ Trade-off: [what they give up]
❌ Risk: [what to watch, e.g., overage, idle seats]
```

**Alternative considered:** [Model] — [one-line reason not recommended]

## 6. Sensitivity Analysis

This estimate moves most with:

1. **[Driver 1]** — [e.g., "If agentic workflows grow from 10% to 25% of
   interactions, expected cost rises ~X%"]
2. **[Driver 2]** — [impact statement]

## 7. Optimization Opportunities

- [ ] Model right-sizing / routing (cheap triage → premium escalation)
- [ ] Prompt caching on repeated system/grounding context
- [ ] Batch processing for async workloads
- [ ] Output-length limits
- [ ] [Other]

## 8. Recommended Next Steps

1. Validate the top assumptions marked [E] with real data
2. Run a [30/60]-day pilot with [N] users on pay-as-you-go billing with
   budgets and alerts configured
3. Re-estimate with measured usage before any capacity/seat commitment
4. [Schedule proposal / statement of work discussion]

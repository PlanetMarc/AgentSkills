# Transition Packet Quality Rubric

Use this rubric to **grade** the documents produced for a Transition Packet. Score
each of the 13 required sections (A–M) from 1 to 5 based on completeness, sourcing,
and compliance with the Governor's Memo. Each section carries a weight reflecting
its importance to a successful handoff.

The weighted scores feed `scripts/score-transition-plan.csx`, which produces an
overall rating and remediation recommendations.

---

## Scoring Scale

| Score | Meaning |
|-------|---------|
| 5 | Complete, fully sourced, validated, sensitivity-labeled, review-ready |
| 4 | Substantially complete; minor gaps or a few `[needs validation]` flags |
| 3 | Core content present but missing detail, citations, or recent review |
| 2 | Partial draft; major gaps, weak or missing sourcing |
| 1 | Missing or placeholder only — section not meaningfully started |

## What "Quality" Means for Every Section

Regardless of section, a high score requires:
- **Completeness** — all required sub-items from the memo are addressed.
- **Sourcing** — every factual claim cites a named artifact (no orphan claims).
- **Validation** — unverified content is flagged `[needs validation]`, not asserted.
- **Sensitivity** — restricted/confidential content is properly labeled.
- **Alignment** — numbering and structure match the memo exactly.

---

## Section Weights & Completeness Checklists

### A. Department Overview / Executive Summary (Weight: 1.5)
- [ ] Mission statement (one paragraph)
- [ ] Strategic priorities of past administration
- [ ] High-level agency health assessment
- [ ] Top 5 Day-1 must-knows
- [ ] Snapshot of major initiatives
- [ ] Budget posture summary
- [ ] Key cross-agency/federal/tribal partnerships

### B. Full Department Overview (Weight: 1.2)
- [ ] Statutory authority & enabling legislation
- [ ] Mission & core functions
- [ ] Org structure & leadership chart
- [ ] Major programs & service areas
- [ ] Statewide-priority alignment
- [ ] Leadership roster & essential contacts

### C. Achievements of the Past Eight Years (Weight: 0.9)
- [ ] Legislative accomplishments
- [ ] Program expansions & reforms
- [ ] Infrastructure/capital improvements
- [ ] Workforce/operational improvements
- [ ] Partnership achievements

### D. Active & Ongoing Projects (Weight: 1.3)
- [ ] Every unfinished initiative listed
- [ ] Description & strategic importance per project
- [ ] Status & percent complete
- [ ] Deadlines, dependencies, risks
- [ ] Key partners & recommended next steps

### E. Legislative (Weight: 1.1)
- [ ] Pending legislation
- [ ] Rerun bills not passed
- [ ] Bills requiring rulemaking/implementation
- [ ] Bills tied to federal compliance/legal mandates

### F. Priority Legislative Needs — Next Administration (Weight: 1.1)
- [ ] Required statutory changes
- [ ] Funding/authority gaps
- [ ] Expiring provisions needing renewal

### G. Legislative History & Context (Weight: 0.8)
- [ ] Past committee hearings
- [ ] Stakeholder support/opposition
- [ ] Fiscal notes & analyses
- [ ] Implementation challenges/conflicts

### H. Recommendations for Early Action — First 60 Days (Weight: 1.3)
- [ ] High-risk deadlines
- [ ] Urgent clean-up bills
- [ ] Bipartisan/time-sensitive opportunities

### I. Legislative & Policy Workflows (Weight: 0.8)
- [ ] Bill analysis processes
- [ ] Committee preparation workflows
- [ ] Statutory responsibilities
- [ ] Cross-agency coordination processes

### J. Core Operations & Processes (Weight: 1.2)
- [ ] Regulatory & compliance tasks
- [ ] Internal workflows
- [ ] Grant management
- [ ] Budget/fiscal operations
- [ ] IT systems & access requirements
- [ ] Key contacts

### K. Budget & Financial Overview (Weight: 1.5)
- [ ] Current FY snapshot, appropriations, revenue sources
- [ ] Multi-year financial trends
- [ ] Upcoming requirements & constraints
- [ ] Grants & federal funding (timelines, match, risks)
- [ ] High-priority contracts (renewals, procurement status)
- [ ] Fiscal risks & vulnerabilities
- [ ] Budget calendar (DFA/LFC + internal)
- [ ] Recommendations for incoming administration

### L. Communications & External Relations (Weight: 0.9)
- [ ] Stakeholder lists
- [ ] Crisis communication processes
- [ ] Recurring public-facing responsibilities

### M. Required Attachments (Weight: 1.0)
- [ ] Org charts
- [ ] Major contracts
- [ ] Grants list
- [ ] IT systems inventory
- [ ] MOUs/IGAs
- [ ] Guidance documents/SOPs
- [ ] Rerun/proposed legislation & cover sheets

---

## Cross-Cutting QA Gates (Pass/Fail)

These are not weighted scores but **hard gates**. Note any failure in the
Validation Gaps appendix:

1. **Numbering match** — section numbering matches the memo (A–M, K i–viii).
2. **Source citation** — each claim cites a source.
3. **Sensitivity labeling** — restricted content is properly labeled.
4. **Red-team review** — high-risk statements have been challenged.
5. **No outline-stage leakage** — no internal data was used before the artifact stage.

---

## Overall Score Interpretation

| Range | Rating | Action |
|-------|--------|--------|
| 4.5 – 5.0 | EXCELLENT | Review-ready; proceed to submission |
| 3.5 – 4.4 | GOOD | Address minor gaps before secretary review |
| 2.5 – 3.4 | ADEQUATE | Prioritize weak sections; close citation gaps |
| 1.5 – 2.4 | NEEDS WORK | Significant sections incomplete; reassign owners |
| 1.0 – 1.4 | CRITICAL | Packet not viable yet; restart artifact gathering |

---

## Scoring Script Parameter Map

| Section | Script flag |
|---------|-------------|
| A | `--department-overview` |
| B | `--full-overview` |
| C | `--achievements` |
| D | `--active-projects` |
| E | `--legislative` |
| F | `--priority-legislative` |
| G | `--legislative-history` |
| H | `--early-action` |
| I | `--policy-workflows` |
| J | `--core-operations` |
| K | `--budget` |
| L | `--communications` |
| M | `--attachments` |

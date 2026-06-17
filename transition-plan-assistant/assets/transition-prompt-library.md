# Transition Prompt Library

Reusable, copy-paste prompts that drive each stage of the transition workflow.
Hand these to agency Transition Leads. The five stages run in order; do not skip
ahead. The Governor's Transition Memo is the source of truth at every stage.

> **Goal:** Keep the process clean, simple, and repeatable across agencies.

## Workflow Overview

1. Zero-Data Outline
2. Artifact Discovery
3. Content Development
4. Formatting & Packaging
5. Validation & QA / Scoring

---

## Stage 1 — Zero-Data Outline Prompt

> You are assisting **[Agency Name]** to draft its Transition Plan.
> Using **only** the [051126 GO Transition Memo to Secretaries (May 11, 2026)], produce:
> 1. A clean outline with section numbering that matches the memo (A–M, K i–viii)
> 2. One-sentence intent under each section (no internal data)
> 3. A staged list of the artifacts each section will need (titles + owners + due dates)
> 4. A short checklist of risks/compliance reminders per section
>
> **Important:** Do not search or use internal agency data yet.
> Return the outline in Word heading styles (H1/H2/H3).

---

## Stage 2 — Find Artifacts Prompt

> Using the outline, search my organization's content to compile source materials
> for each section. Look across files, emails, meetings, and Teams messages for:
> - Prior transition/handoff materials
> - Program/portfolio summaries, risk logs, dashboards
> - Contracts, procurements, agreements
> - Budget, staffing, org charts, audits
>
> Create a **Working Sources** list: title, description, origin, owner, confidence,
> sensitivity. Flag gaps and suggest the most likely owners.

---

## Stage 3 — Develop Content Prompt

> Develop section content using **validated artifacts only**.
> Create: Executive Summary, Current-State Snapshot, Dependencies, Risks, Contracts,
> and all remaining sections (A–M).
> Use tables where helpful. **Cite sources.** Flag missing information as
> `[needs validation]`. Do not assert facts that are not in an uploaded artifact.

---

## Stage 4 — Format & Package Prompt

> Format the Transition Plan for final review:
> - Apply Word styles and a Table of Contents
> - Insert cross-references
> - Add a cover page, versioning, and distribution notes
> - Produce an accompanying 6–8 slide brief:
>   Exec Summary → Initiatives → Risks → Decisions

---

## Stage 5 — Validate & QA / Scoring Prompt

> Quality-check the entire document:
> 1. Section numbering matches the memo
> 2. Each claim cites a source
> 3. Sensitive content is properly labeled
> 4. Red-team high-risk statements
> 5. Produce a **Validation Gaps** appendix and a reviewer notification email
>
> Then **grade** the packet: score each section (A–M) from 1–5 using
> `references/transition-quality-rubric.md` and run
> `scripts/score-transition-plan.csx` to produce the weighted overall score,
> rating, and remediation recommendations. Present the scoring breakdown.

---

## Agency Transition Checklist

- [ ] Review the Governor's Transition Memo
- [ ] Identify Transition Lead and working team
- [ ] Run the Zero-Data Outline prompt
- [ ] Collect artifacts across files, emails, meetings, and Teams
- [ ] Develop all content sections using validated data
- [ ] Apply formatting, styles, and numbering
- [ ] Validate all claims with sources
- [ ] Label sensitive content
- [ ] Build the Executive Briefing Deck
- [ ] Grade the packet with the quality rubric + scoring script
- [ ] Prepare the final submission package (PDF recommended)

---

## AI Dos & Don'ts

**Do**
- Verify sources before including content
- Maintain data security and follow sensitivity/EDP indicators
- Keep prompts clear and structured

**Don't**
- Include unvalidated or sensitive information
- Assume accuracy without cross-checking
- Share restricted data without labels
- Use internal data during the outline stage

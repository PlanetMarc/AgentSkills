# AI Cost Discovery Worksheet

Walk the customer through this worksheet before producing any estimate.
Capture the source of each answer: **[C]** customer-stated, **[E]** advisor
estimate, **[M]** measured data.

## 1. Use Case & Users

| Question | Answer | Source |
|----------|--------|--------|
| What is the primary use case? (FAQ, helpdesk, intake, document analysis, agentic workflow) | | |
| Who are the users? (internal staff / external customers / both) | | |
| Total potential users | | |
| Expected active-user ratio (%) | | |
| Expected 12-month user growth | | |

## 2. Usage Pattern

| Question | Answer | Source |
|----------|--------|--------|
| Interactions per active user per day | | |
| Interaction mix — % simple FAQ | | |
| Interaction mix — % multi-turn conversation | | |
| Interaction mix — % document analysis | | |
| Interaction mix — % agentic/multi-step | | |
| Peak load pattern (steady / business hours / spiky / seasonal) | | |

## 3. Model & Quality Requirements

| Question | Answer | Source |
|----------|--------|--------|
| Required reasoning depth (basic lookup / moderate / advanced reasoning) | | |
| Acceptable latency (real-time chat / async okay) | | |
| Preferred model tier, if any (frontier / mid / small / route by task) | | |
| Multimodal needs (images / audio / video / none) | | |

## 4. Grounding & Data

| Question | Answer | Source |
|----------|--------|--------|
| Will internal documentation be uploaded/grounded? (yes/no) | | |
| Corpus size (GB and/or page count) | | |
| Content type (native digital / scanned needing OCR) | | |
| Refresh frequency (static / monthly / weekly / real-time) | | |
| Where does the data live today? (SharePoint / file shares / other systems) | | |
| Data sensitivity/compliance constraints | | |

## 5. Platform & Licensing Context

| Question | Answer | Source |
|----------|--------|--------|
| Current M365 licensing level | | |
| Existing Copilot / Copilot Studio / Power Platform licenses | | |
| Azure tenancy and existing AI services | | |
| Data residency requirements | | |
| Preferred vendor(s), if any | | |

## 6. Integration & Channels

| Question | Answer | Source |
|----------|--------|--------|
| Where will users access it? (Teams / intranet / website / app) | | |
| Systems to integrate (APIs, ticketing, CRM, databases) | | |
| Automation triggered by interactions (notifications, record creation) | | |

## 7. Operations & Budget

| Question | Answer | Source |
|----------|--------|--------|
| Environments needed (dev/test/prod) | | |
| Who maintains prompts/agent post-launch? | | |
| Budget range or ceiling, if shareable | | |
| Timeline (pilot date, production date) | | |

## Completion Check

- [ ] All Section 1–2 items answered (minimum for any estimate)
- [ ] Sections 3–4 answered (required for a ±50% range)
- [ ] Sections 5–7 answered (required for a licensing recommendation)
- [ ] Confidence scored per `references/cost-drivers-checklist.md`
- [ ] Ready to run `scripts/estimate-ai-cost.csx`

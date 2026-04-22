# Architecture Decision Record Template

Use this template for every significant architectural decision.

## ADR-[NUMBER]: [TITLE]

**Status:** [Proposed | Accepted | Deprecated | Superseded by ADR-XXX]
**Date:** [YYYY-MM-DD]
**Deciders:** [List of people involved in the decision]

### Context

Describe the architectural challenge or requirement that necessitates a decision.
Include relevant constraints, forces, and business drivers.

### Decision Drivers

- [Driver 1: e.g., "Must support 10,000 concurrent users"]
- [Driver 2: e.g., "Team has strong experience with .NET"]
- [Driver 3: e.g., "Budget constraint of $5,000/month for infrastructure"]

### Options Considered

#### Option 1: [Name]

**Description:** Brief description of this approach.

| Quality Attribute | Score (1-5) | Notes |
|------------------|-------------|-------|
| Scalability      |             |       |
| Maintainability  |             |       |
| Security         |             |       |
| Cost             |             |       |
| Time to Market   |             |       |
| Team Fit         |             |       |

**Total Score:** [sum]

✅ Advantages:
- [Advantage 1]
- [Advantage 2]

⚠️ Trade-offs:
- [Trade-off 1]

❌ Risks:
- [Risk 1]

#### Option 2: [Name]

*(Same structure as Option 1)*

#### Option 3: [Name]

*(Same structure as Option 1)*

### Decision

**Chosen Option:** [Option Name]

**Rationale:** Explain why this option was selected. Reference the scoring and
how it aligns with the decision drivers.

### Consequences

**Positive:**
- [Consequence 1]

**Negative:**
- [Consequence 1]

**Neutral:**
- [Consequence 1]

### Compliance Notes

- [ ] Data classification reviewed
- [ ] Security review completed
- [ ] Cost estimate approved
- [ ] Operational readiness confirmed

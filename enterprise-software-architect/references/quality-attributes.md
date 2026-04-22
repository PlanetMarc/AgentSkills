# Quality Attributes Checklist

Use this checklist to evaluate architectural options. Score each attribute 1-5.

## Scoring Scale

| Score | Meaning |
|-------|---------|
| 1 | Does not meet requirements |
| 2 | Partially meets with significant gaps |
| 3 | Meets minimum requirements |
| 4 | Exceeds requirements in most areas |
| 5 | Excellent — best-in-class for this attribute |

## Quality Attributes

### 1. Scalability
- Can the system handle 10x current load?
- Does it support horizontal scaling?
- Are there identified bottlenecks?
- Is auto-scaling supported?

### 2. Reliability & Availability
- What is the target SLA (99.9%, 99.95%, 99.99%)?
- Is there redundancy at every layer?
- What is the Recovery Time Objective (RTO)?
- What is the Recovery Point Objective (RPO)?
- Are health checks and circuit breakers in place?

### 3. Security
- Is authentication centralized (OAuth2/OIDC)?
- Is authorization role-based or attribute-based?
- Is data encrypted at rest and in transit?
- Are secrets managed externally (Key Vault)?
- Is there a WAF or DDoS protection?
- Has threat modeling been performed?

### 4. Performance
- What are the P50, P95, P99 latency targets?
- Is caching strategy defined?
- Are database queries optimized (indexing, read replicas)?
- Is CDN used for static assets?

### 5. Maintainability
- Is the codebase modular and loosely coupled?
- Are CI/CD pipelines automated?
- Is infrastructure defined as code (Bicep/Terraform)?
- Are coding standards enforced automatically?
- Is technical debt tracked and managed?

### 6. Observability
- Is structured logging implemented?
- Are distributed traces captured?
- Are custom metrics published?
- Are dashboards and alerts configured?
- Is there a runbook for common incidents?

### 7. Cost Efficiency
- What is the monthly infrastructure cost estimate?
- Are reserved instances or savings plans used?
- Is there auto-scaling to reduce off-peak costs?
- Are development/staging environments cost-optimized?

### 8. Compliance
- Which regulations apply (SOC2, HIPAA, PCI-DSS, GDPR)?
- Is data residency addressed?
- Are audit logs retained per policy?
- Is data classification documented?

### 9. Developer Experience
- How long to onboard a new developer?
- Is local development environment representative?
- Are integration tests automated?
- Is documentation up to date?

### 10. Operational Excellence
- Is deployment zero-downtime?
- Is rollback automated?
- Are feature flags supported?
- Is chaos engineering practiced?

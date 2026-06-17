# Agent Skills Collection

A curated collection of **Microsoft Agent Skills** — portable packages of instructions, scripts, templates, and reference materials that transform generic AI assistants into specialized domain experts.

## What Are Agent Skills?

Agent Skills are an [open specification](https://aka.ms/agent-skills-spec) from Microsoft that let you package domain expertise into a simple directory structure anchored by a `SKILL.md` file. When an AI agent loads a skill, it gains deep, consistent knowledge in that domain — without retraining or fine-tuning.

A single `SKILL.md` file can turn `"You are a helpful assistant"` into a specialist that follows your organization's standards, uses your templates, and scores its own output.

**Key benefits:**

- **Package Expertise** — Encode organizational knowledge, decision frameworks, and best practices into reusable files
- **Ensure Consistency** — Every team member gets the same expert guidance, every time
- **Extend Capabilities** — Add scoring scripts, reference checklists, and output templates the agent can invoke on demand
- **Interoperability** — Skills work across any agent framework that supports the specification (Microsoft Agent Framework, Copilot Studio, Warp, etc.)

## Skills in This Repository

### 1. Enterprise Software Architect (`enterprise-software-architect/`)

Transforms an AI assistant into a **Senior Enterprise Software Architect** capable of designing cloud-native solutions, evaluating architectural trade-offs, generating Architecture Decision Records (ADRs), producing C4 diagrams, and scoring architecture quality.

**What the agent gains:**
- A structured decision framework (Clarify → Propose → Recommend → Validate)
- Architecture patterns library (Microservices, Event-Driven, CQRS, Saga, etc.)
- Azure cloud service selection guide
- Standardized output format with executive summary, C4 diagrams, component inventory, cost estimates, and ADRs
- Guardrails (e.g., always ask about compliance, never recommend without trade-offs)

**Bundled resources:**
- `references/adr-template.md` — Architecture Decision Record template with scoring matrix
- `references/decision-template.md` — Decision documentation template
- `references/quality-attributes.md` — 10 quality attributes checklist (scalability, reliability, security, etc.) with weighted scoring
- `references/c4-conventions.md` — C4 model diagramming standards with Mermaid syntax and color conventions
- `assets/solution-architecture-template.md` — Full solution architecture document template
- `scripts/score-architecture.csx` — Executable C# script that calculates weighted architecture scores and generates recommendations

### 2. HR Policy Assistant (`hr-policy-assistant/`)

Transforms an AI assistant into a **Senior HR Policy Specialist** capable of drafting employee policies, evaluating regulatory compliance, generating policy documents, and scoring organizational policy maturity.

**What the agent gains:**
- A structured decision framework for policy creation and evaluation
- Policy categories library covering 8 key HR domains
- Regulatory reference guide (FLSA, FMLA, ADA, Title VII, OSHA, HIPAA, WARN Act, state laws)
- Standardized output format with scope, procedures, compliance notes, and acknowledgment sections
- Guardrails (e.g., never provide legal advice, always note jurisdiction, flag multi-state conflicts)

**Bundled resources:**
- `references/compliance-checklist.md` — 10-category compliance checklist with weighted scoring across 60+ policy items
- `references/policy-template.md` — Standardized HR policy document template with roles, procedures, and revision history
- `assets/hr-policy-document-template.md` — Full employee handbook / policy document template
- `scripts/score-policy-compliance.csx` — Executable C# script that calculates weighted compliance scores and generates remediation recommendations

### 3. Transition Plan Assistant (`transition-plan-assistant/`)

Transforms an AI assistant into a **Government Agency Transition Planning Specialist** that guides agencies through producing a standardized Transition Packet aligned to a Governor's Transition Memo — generating a zero-data outline, cataloging required artifacts, drafting section content, packaging the final plan, and **grading** the produced documents against a quality rubric.

**What the agent gains:**
- A staged workflow (Zero-Data Outline → Artifact Discovery → Content Development → Formatting & Packaging → Validation & QA/Scoring)
- The 13 required packet sections (A–M) derived from the Governor's Memo as the source of truth
- A reusable five-stage prompt library for agency Transition Leads
- Standardized output format with source citations, `[needs validation]` flags, sensitivity labeling, and a Validation Gaps appendix
- Guardrails (e.g., never use internal data during the outline stage, never invent statutory citations or budget figures)

**Bundled resources:**
- `references/transition-memo-outline.md` — Canonical A–M section outline with per-section intent and artifact upload prompts
- `references/artifact-catalog.md` — Per-section artifact checklist with likely owners and file-naming conventions
- `references/transition-quality-rubric.md` — 13-section weighted grading rubric with QA gates and score interpretation
- `assets/transition-packet-template.md` — Full Transition Packet output template with scoring and validation appendices
- `assets/transition-prompt-library.md` — Copy-paste prompts for all five workflow stages
- `scripts/score-transition-plan.csx` — Executable C# script that calculates weighted section scores and generates remediation recommendations

## Directory Structure

```
AgentSkills/
├── README.md                                          ← You are here
├── .gitignore
│
├── enterprise-software-architect/
│   ├── SKILL.md                                       ← Core skill definition (YAML frontmatter + instructions)
│   ├── scripts/
│   │   └── score-architecture.csx                     ← Architecture scoring script
│   ├── references/
│   │   ├── adr-template.md                            ← Architecture Decision Record template
│   │   ├── decision-template.md                       ← Decision documentation template
│   │   ├── quality-attributes.md                      ← Quality attribute scoring checklist
│   │   └── c4-conventions.md                          ← C4 diagramming conventions (Mermaid)
│   └── assets/
│       └── solution-architecture-template.md           ← Solution architecture document template
│
├── hr-policy-assistant/
│   ├── SKILL.md                                       ← Core skill definition (YAML frontmatter + instructions)
│   ├── scripts/
│   │   └── score-policy-compliance.csx                ← Policy compliance scoring script
│   ├── references/
│   │   ├── compliance-checklist.md                    ← HR compliance checklist (60+ items)
│   │   └── policy-template.md                         ← Standardized policy template
│   └── assets/
│       └── hr-policy-document-template.md             ← Employee handbook template
│
└── transition-plan-assistant/
    ├── SKILL.md                                       ← Core skill definition (YAML frontmatter + instructions)
    ├── scripts/
    │   └── score-transition-plan.csx                  ← Transition packet scoring script
    ├── references/
    │   ├── transition-memo-outline.md                 ← Canonical A–M section outline (source of truth)
    │   ├── artifact-catalog.md                        ← Per-section artifact checklist + owners
    │   └── transition-quality-rubric.md               ← 13-section weighted grading rubric
    └── assets/
        ├── transition-packet-template.md              ← Full Transition Packet output template
        └── transition-prompt-library.md               ← Five-stage prompt library
```

## How Agent Skills Work

### SKILL.md Anatomy

Each skill directory must contain a `SKILL.md` file with two parts:

1. **YAML Frontmatter** — Metadata for discovery and configuration:
   - `name` (required) — Unique identifier, max 64 characters
   - `description` (required) — What the skill does and when to use it, max 1024 characters
   - `license` — License information
   - `compatibility` — Runtime/environment requirements
   - `metadata` — Arbitrary key-value pairs (author, version, domain, etc.)
   - `allowed-tools` — Tools the skill may use (e.g., `load_skill`, `read_skill_resource`, `run_skill_script`)

2. **Markdown Body** — The actual instructions, decision frameworks, pattern libraries, and guardrails the agent follows.

### Progressive Disclosure

Skills use a 4-stage loading pattern to keep the agent's context window lean:

| Stage | What Happens | Token Cost |
|-------|-------------|------------|
| **1. Advertise** | Skill name + description injected into system prompt | ~100 tokens |
| **2. Load** | Full SKILL.md body loaded when a matching request arrives | < 5,000 tokens |
| **3. Read Resources** | Reference docs and templates fetched on demand | As needed |
| **4. Run Scripts** | Scoring/validation scripts executed with arguments | As needed |

The agent decides when to advance to each stage based on the user's request — no wasted context.

### Supporting Directories

| Directory | Purpose | When Loaded |
|-----------|---------|-------------|
| `scripts/` | Executable scripts (`.csx`, `.py`, etc.) the agent can run | Stage 4 — on demand |
| `references/` | Read-only reference documents the agent can consult | Stage 3 — on demand |
| `assets/` | Output templates and reusable document structures | Stage 3 — on demand |

## How to Use These Skills

### With the Microsoft Agent Framework (.NET)

```csharp
// File-based: point to this repository's directory
var skillsProvider = new AgentSkillsProvider(
    Path.Combine(AppContext.BaseDirectory, "skills"));

// Wire into your agent
AIAgent agent = new AzureOpenAIClient(
        new Uri(endpoint), new DefaultAzureCredential())
    .GetResponsesClient()
    .AsAIAgent(new ChatClientAgentOptions
    {
        Name = "MyAgent",
        ChatOptions = new()
        {
            Instructions = "You are a helpful assistant.",
        },
        AIContextProviders = [skillsProvider],
    },
    model: deploymentName);
```

### With Any Agent That Supports SKILL.md

1. Clone this repository into your agent's skills directory
2. Configure your agent framework to scan for `SKILL.md` files
3. The agent will automatically discover available skills and use them when relevant

### Running the Scoring Scripts

The scoring scripts are [dotnet-script](https://github.com/dotnet-script/dotnet-script) files (`.csx`). To run them manually:

```bash
# Install dotnet-script (one-time)
dotnet tool install -g dotnet-script

# Score an architecture
dotnet script enterprise-software-architect/scripts/score-architecture.csx -- \
  --scalability 4 --reliability 5 --security 4 --performance 3 \
  --maintainability 4 --observability 3 --cost 4 --compliance 5 \
  --developer-experience 4 --operational-excellence 3

# Score HR policy compliance
dotnet script hr-policy-assistant/scripts/score-policy-compliance.csx -- \
  --employment-basics 4 --compensation 5 --workplace-conduct 4 \
  --time-attendance 3 --health-safety 4 --data-privacy 3 \
  --separation 4 --performance 3 --leave-management 5 \
  --diversity-inclusion 4

# Grade a Transition Packet
dotnet script transition-plan-assistant/scripts/score-transition-plan.csx -- \
  --department-overview 4 --full-overview 3 --achievements 4 \
  --active-projects 3 --legislative 4 --priority-legislative 3 \
  --legislative-history 3 --early-action 4 --policy-workflows 3 \
  --core-operations 4 --budget 4 --communications 3 --attachments 3
```

All scripts output structured JSON with weighted scores, an overall rating, and actionable recommendations.


## Creating Your Own Skill

1. Create a new directory with a lowercase, hyphenated name
2. Add a `SKILL.md` with YAML frontmatter (`name` and `description` are required)
3. Write the markdown body with instructions, decision frameworks, and guardrails
4. Optionally add `scripts/`, `references/`, and `assets/` subdirectories
5. Test by loading the skill into your agent and verifying it follows the instructions

## External Resources

- [Microsoft Agent Skills Documentation](https://learn.microsoft.com/en-us/agent-framework/agents/skills?pivots=programming-language-csharp)
- [Agent Skills Open Specification](https://aka.ms/agent-skills-spec)
- [Agent Skills Website](https://agentskills.io)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/)
- [Agent Framework GitHub Repository](https://github.com/microsoft/agents)

## License

This collection is provided under the MIT License for educational and organizational use.

# C4 Model Diagramming Conventions

Use Mermaid syntax to generate C4 diagrams at the appropriate level.

## Diagram Levels

### Level 1: System Context
Shows the system under design and its relationships with users and external systems.

```mermaid
graph TB
    subgraph "System Context"
        User["👤 User<br/><i>Role description</i>"]
        System["🏢 System Name<br/><i>Brief description</i>"]
        External1["📦 External System 1<br/><i>Description</i>"]
        External2["📦 External System 2<br/><i>Description</i>"]
    end

    User -->|"Uses"| System
    System -->|"Sends data to"| External1
    System -->|"Authenticates via"| External2

    style System fill:#438DD5,stroke:#2E6295,color:#fff
    style User fill:#08427B,stroke:#052E56,color:#fff
    style External1 fill:#999999,stroke:#6B6B6B,color:#fff
    style External2 fill:#999999,stroke:#6B6B6B,color:#fff
```

### Level 2: Container Diagram
Shows the high-level technology choices and how containers communicate.

```mermaid
graph TB
    subgraph "Container Diagram"
        WebApp["🌐 Web Application<br/><i>React SPA</i>"]
        API["⚙️ API Service<br/><i>ASP.NET Core</i>"]
        Worker["🔄 Background Worker<br/><i>.NET Worker Service</i>"]
        DB["🗄️ Database<br/><i>Azure SQL</i>"]
        Cache["⚡ Cache<br/><i>Redis</i>"]
        Queue["📨 Message Queue<br/><i>Service Bus</i>"]
    end

    WebApp -->|"HTTPS/JSON"| API
    API -->|"TCP"| DB
    API -->|"TCP"| Cache
    API -->|"AMQP"| Queue
    Worker -->|"AMQP"| Queue
    Worker -->|"TCP"| DB

    style WebApp fill:#438DD5,stroke:#2E6295,color:#fff
    style API fill:#438DD5,stroke:#2E6295,color:#fff
    style Worker fill:#438DD5,stroke:#2E6295,color:#fff
    style DB fill:#08427B,stroke:#052E56,color:#fff
    style Cache fill:#08427B,stroke:#052E56,color:#fff
    style Queue fill:#08427B,stroke:#052E56,color:#fff
```

### Level 3: Component Diagram
Shows the internal components of a single container.

```mermaid
graph TB
    subgraph "API Service Components"
        Controller["📋 Controllers<br/><i>REST endpoints</i>"]
        Service["⚙️ Domain Services<br/><i>Business logic</i>"]
        Repository["🗃️ Repositories<br/><i>Data access</i>"]
        Middleware["🔒 Middleware<br/><i>Auth, logging, errors</i>"]
        Events["📡 Event Publisher<br/><i>Domain events</i>"]
    end

    Controller --> Service
    Service --> Repository
    Service --> Events
    Middleware --> Controller

    style Controller fill:#85BBF0,stroke:#5D82A8,color:#000
    style Service fill:#85BBF0,stroke:#5D82A8,color:#000
    style Repository fill:#85BBF0,stroke:#5D82A8,color:#000
    style Middleware fill:#85BBF0,stroke:#5D82A8,color:#000
    style Events fill:#85BBF0,stroke:#5D82A8,color:#000
```

## Color Conventions

| Element Type | Fill Color | Use |
|-------------|-----------|-----|
| Person | `#08427B` | Users and actors |
| Internal System/Container | `#438DD5` | Systems we build |
| External System | `#999999` | Third-party systems |
| Component | `#85BBF0` | Internal components |
| Database | `#08427B` | Data stores |

## Labeling Standards

- Every element must have a **name** and a **technology** annotation
- Every relationship must have a **verb** and optionally a **protocol**
- Use emoji prefixes for quick visual scanning:
  - 👤 Person/User
  - 🏢 System
  - 🌐 Web Application
  - ⚙️ Service/API
  - 🗄️ Database
  - ⚡ Cache
  - 📨 Message Queue
  - 🔄 Background Worker
  - 📦 External System
  - 🔒 Security Component
  - 📋 Controller/Endpoint
  - 🗃️ Repository
  - 📡 Event Publisher

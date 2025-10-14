# Identity Solutions Comparison

| Feature | Kundera | Keycloak | Auth0 | Okta | ASP.NET Core Identity | Duende IdentityServer |
|---------|---------|----------|-------|------|----------------------|----------------------|
| Architecture | Modular, FastEndpoints | Monolithic | SaaS | SaaS | Framework-integrated | Lightweight |
| Performance | Sub-millisecond auth (cache-assisted) | Good | SaaS-dependent | SaaS-dependent | Framework-dependent | Lightweight |
| Caching | Redis + In-Memory | External cache | SaaS-managed | SaaS-managed | Basic in-memory | No built-in cache |
| Database Flexibility | PostgreSQL, Redis, Custom | PostgreSQL, MySQL, etc. | SaaS-only | SaaS-only | SQL Server, SQLite | SQL Server, PostgreSQL |
| Message Brokers | RabbitMQ, Kafka, Custom | Limited | SaaS-only | SaaS-only | None | None |
| Client SDKs | ASP.NET Core, FastEndpoints | JavaScript, Java, Go | 20+ SDKs | 15+ SDKs | Framework-only | .NET, JavaScript |
| Customization | Full extensibility | Themes, extensions | Limited | Rules engine | Full control | Full control |
| Deployment | Docker, Kubernetes | Docker, Kubernetes | SaaS-only | SaaS-only | Self-hosted | Self-hosted |
| Cost | Free (self-hosted) | Free | Paid SaaS | Paid SaaS | Free | Free (Duende licensing applies) |
| Event Streaming | Built-in with CAP | Basic webhooks | Webhooks + Actions | Hooks + Workflows | None | None |
| Background Jobs | Quartz.NET | Limited | SaaS-managed | SaaS-managed | None | None |
| Monitoring | Elastic APM + Health | Basic metrics | Enterprise monitoring | Enterprise monitoring | Basic logging | Basic logging |
| Multi-tenancy | Built-in support | Realm-based | Organizations | Orgs + Custom | Manual implementation | Manual implementation |
| Scalability | Horizontal scaling | Clustering | SaaS scaling | SaaS scaling | Database scaling | Database scaling |

> Notes
> - Comparisons are high level and may change over time. Validate against vendor docs for production decisions.
> - Performance depends on cache hit rates and environment. Measure in your setup.

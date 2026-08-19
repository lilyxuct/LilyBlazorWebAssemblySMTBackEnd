# Copilot Instructions

## Project Guidelines
- User prefers keeping PostgreSQL provider/infrastructure instead of migrating to SQL Server for this project.
- Prefer not to run EF Core migrations in Program.cs startup; use a deployment-time migration approach instead.
- Skip integration tests in the dev deployment pipeline to simplify and unblock deployment.
- Do not ask user to test /health unless app.MapHealthChecks('/health') is implemented in Program.cs.
- If adding a DbInitializer, gate it to lower environments only and ensure it is idempotent so it effectively runs only once.
# Zezima Developer Guide

This guide documents the development workflow supported by the current repository. It is based on the checked-in project files and configuration; verify cloud resources and deployment settings with their owners before relying on them.

## 1. Prerequisites

For development directly on the host, install:

- Git.
- Node.js `22.18.x` or `24.12.0+` and npm. These versions satisfy `capstone2026.client/package.json`.
- The .NET 10 SDK.
- PostgreSQL 16, or Docker Engine with the Docker Compose plugin.
- An Azure identity and access to a Blob Storage service/container for attachment operations. The API currently registers Azure Blob Storage even in Development.

Gmail SMTP settings are only needed to send password-reset emails. An Azure CLI installation is one way to provide credentials for `DefaultAzureCredential`, but the application can use other credential sources supported by the Azure Identity SDK.

## 2. Repository map

| Path | Purpose |
|---|---|
| `Capstone2026.Server/` | ASP.NET Core Web API project targeting .NET 10. |
| `Capstone2026.Server/Controllers/` | Authentication, boards, projects, tasks, and users HTTP controllers. |
| `Capstone2026.Server/DTOs/` | Request payload types used by selected endpoints. |
| `Capstone2026.Server/Data/` | EF Core `AppDbContext` and PostgreSQL model configuration. |
| `Capstone2026.Server/Models/` | Identity and application entities. |
| `Capstone2026.Server/Services/` | Email, file storage, and sprint snapshot services. |
| `Capstone2026.Server/Migrations/` | EF Core migrations and `AppDbContextModelSnapshot`. |
| `Capstone2026.Server/Properties/` | API launch settings and publish configuration. |
| `capstone2026.client/` | Vue 3, TypeScript, Vite, Pinia, and Vuetify frontend. |
| `capstone2026.client/src/views/` | Route-level screens. |
| `capstone2026.client/src/components/` | Shared and feature UI components. |
| `capstone2026.client/src/stores/` | Pinia authentication, project, and task state. |
| `capstone2026.client/src/models/` | Frontend data interfaces. |
| `capstone2026.client/src/routers/` | Vue Router routes and navigation guard. |
| `docs/` | Architecture, database, deployment, and developer documentation. |
| `.github/workflows/` | GitHub Actions workflow configuration. |
| `compose.yaml` | Local server, client, PostgreSQL, and pgAdmin services. |
| `Capstone2026.slnx` | .NET solution containing the API and frontend project. |

The frontend has no separate API-client directory: stores and some views call the API with `fetch` or `axios`. The backend primarily places request handling and data access in controllers; `AppDbContext` provides persistence, with selected cross-cutting operations in `Services/`.

## 3. Clone and open the project

Run the clone command in the parent directory where you want the repository created:

```powershell
git clone https://github.com/DaltonCournoyer/zezima.git
cd zezima
```

Run the following from the repository root to open the folder in VS Code (with its `code` command available on `PATH`):

```powershell
code .
```

Alternatively, open `Capstone2026.slnx` in Visual Studio to work with the API and JavaScript project together.

## 4. Start the application with Docker Compose

Before starting Compose, configure the root `.env` file locally. Compose reads these names for the API's Azure Blob configuration and email service:

- `AZURE_STORAGE_SERVICE_URI`
- `AZURE_STORAGE_CONTAINER_NAME`
- `GMAIL_ADDRESS` and `GMAIL_APP_PASSWORD` (needed for password-reset email)

Do not commit `.env` or put production credentials in it. The API requires the Blob service URI and container name during startup; Blob credentials are needed when using storage. Compose also defines local database and pgAdmin defaults in `compose.yaml`; they are for isolated local development only and must not be reused elsewhere.

Run from the repository root:

```powershell
docker compose up --build
```

| Service | Local address/port | Notes |
|---|---|---|
| Frontend | `http://localhost:3000` | Vite development server. |
| API | `http://localhost:5000` | Container port 8080 mapped to host port 5000. |
| PostgreSQL | `localhost:5432` | PostgreSQL 16; data is persisted in the `pgdata` named volume. |
| pgAdmin | `http://localhost:5050` | Optional database UI. |

Compose starts PostgreSQL before the API but does not define a database health check. If the API starts before PostgreSQL is ready, wait for the database and restart the API service. The API does not apply migrations automatically; see [Database migrations](#8-database-migrations).

Stop the services from the repository root:

```powershell
docker compose down
```

This leaves the `pgdata` volume intact. The Compose file also declares `attachment_storage`, but no service mounts it; it does not persist the Azure-backed attachment bytes.

## 5. Run the frontend independently

Install dependencies and start Vite from `capstone2026.client/`:

```powershell
npm ci
$env:VITE_API_URL = "https://localhost:7250"
npm run dev
```

Vite listens on `http://localhost:5173`. `VITE_API_URL` sets the API origin used by frontend requests. The Vite proxy in `vite.config.ts` targets the Compose hostname `server:8080`, which is not a host-based API address; set `VITE_API_URL` when running the frontend outside Compose. The API allows the local Vite origin on port 5173.

The HTTPS API URL above assumes the API is running with its HTTPS launch profile; follow [Run the backend independently](#6-run-the-backend-independently). To trust the local ASP.NET HTTPS development certificate, run from the repository root:

```powershell
dotnet dev-certs https --trust
```

Vite also loads `capstone2026.client/.env.development` for development. It is tracked configuration; avoid putting credentials there. Use a shell environment variable as above or an appropriately ignored local override for machine-specific configuration.

## 6. Run the backend independently

Configure local settings first (see [Local development settings](#7-local-development-settings)), then restore and run the API from `Capstone2026.Server/`:

```powershell
dotnet restore
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --urls "https://localhost:7250;http://localhost:5166"
```

This runs the API without the launch profile's SPA proxy. The HTTPS address is useful with the frontend's cookie-based sign-in; the HTTP address is available for non-authentication API work. The configured application cookie is always `Secure`, so browser sign-in requires HTTPS. The development certificate must be trusted by the browser.

The API selects `ConnectionStrings:DefaultConnection` in Development. It throws during startup when that connection string or `Storage:Azure:ServiceUri` is missing. `AzureBlobFileStorage` also requires `Storage:Azure:ContainerName`. PostgreSQL must be reachable and the schema must already be migrated.

## 7. Local development settings

ASP.NET Core user-secrets are scoped to the server project and avoid storing local credentials in tracked files. From the repository root, set each value locally, replacing each placeholder with a valid value:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<local-postgresql-connection-string>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
dotnet user-secrets set "Storage:Azure:ServiceUri" "<azure-blob-service-uri>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
dotnet user-secrets set "Storage:Azure:ContainerName" "<azure-blob-container-name>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
```

For password-reset email, also set the Gmail credentials from the repository root:

```powershell
dotnet user-secrets set "Gmail:Address" "<gmail-address>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
dotnet user-secrets set "Gmail:AppPassword" "<gmail-app-password>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
```

`Gmail:FromName` and `FrontendUrl` are optional; the email service defaults the sender name, and the password-reset handler defaults its link origin to `http://localhost:3000`. For non-Development environments, the API instead reads `ConnectionStrings:PostgresConnection`. PostgreSQL Entra authentication is controlled by `PostgreSql:UseEntraAuthentication`; when enabled it uses `DefaultAzureCredential`.

The frontend uses `VITE_API_URL` as its API base URL. Set it in the shell that starts Vite, or use a local Vite environment override. Do not place secrets in `VITE_*` variables: Vite values are made available to browser code.

## 8. Database migrations

The database is PostgreSQL, accessed through EF Core and Npgsql. The current schema is defined by `AppDbContext`, migrations in `Capstone2026.Server/Migrations/`, and `AppDbContextModelSnapshot.cs`. Startup does not call `Database.Migrate()` or `EnsureCreated()`, so schema changes must be applied explicitly.

The repository root contains a local .NET tool manifest. Restore its tools from the repository root:

```powershell
dotnet tool restore
```

Before creating or applying a migration, configure the connection string for the target database and ensure the API's required Blob settings are available to EF's startup project. For a database in Compose, use a host-accessible connection string when running EF tools on the host.

Create a migration from the repository root:

```powershell
dotnet ef migrations add AddMeaningfulChange --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

Review the generated migration and model snapshot. Apply migrations from the repository root:

```powershell
dotnet ef database update --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

The checked-in tool manifest pins `dotnet-ef` 11.0.0, while the API references EF Core 10.0.12. Verify tool compatibility before generating or applying schema changes, particularly against shared or production databases. Back up or snapshot important data and use a controlled deployment identity for production migrations.

## 9. Frontend development conventions

- Add route-level pages in `src/views/`, reusable UI in `src/components/`, shared state in the Pinia stores, and frontend interfaces in `src/models/`.
- Register routes in `src/routers/index.ts`. Routes with `meta.requiresAuth` use the auth-store navigation guard; it is only a UX aid, not an authorization boundary.
- Use `@` as the alias for `src/`, as configured in `vite.config.ts`.
- Preserve the existing cookie-auth request behavior: authenticated `fetch` calls include `credentials: "include"`. Keep client request/response shapes aligned with the API.
- Most API requests are made directly from views or stores. There is no generated API client or central service layer.
- `npm run build` runs the Vue/TypeScript check and Vite production build. `npm run lint` exists, but its configured Oxlint and ESLint commands include `--fix` and may modify files. Review changes after running it.

## 10. Backend development conventions

- Put HTTP endpoints in controllers under `Controllers/`; API routes use the `api` prefix, commonly through `[Route("api/[controller]")]`.
- Put entity and relationship configuration in `Models/` and `Data/AppDbContext.cs`. Add EF migrations for schema changes; do not edit an already-applied migration to change deployed schema.
- Use `Services/` for functionality that is shared or benefits from an interface, as with `IFileStorage`, `IEmailService`, and `SprintSnapshotService`.
- Use the existing async EF Core pattern for database operations. New endpoints should validate request data and return an appropriate HTTP status; use request DTOs where appropriate rather than exposing persistence models as API contracts.
- The backend is controller- and `AppDbContext`-oriented; there is not a general repository or application-service layer to extend.
- `LocalFileStorage` exists but is not registered at startup. `AzureBlobFileStorage` is the active implementation.

## 11. API patterns

- Keep endpoints under `/api`; authentication endpoints are under `/api/auth`.
- Controllers commonly use `[ApiController]`, attribute routes, and `IActionResult` responses. Existing endpoints use standard responses such as `200`, `201`, `204`, `400`, `401`, `403`, and `404`.
- Authenticated API calls use the ASP.NET Core Identity cookie. The frontend uses `fetch` and, in some views, `axios`; requests that need the cookie must include credentials.
- Keep the client-facing JSON shape and TypeScript models synchronized when changing a response or request.
- Project, board, and task access is checked against project membership in controller actions. Follow those checks for new operations; a controller-level `[Authorize]` alone only proves that a user is signed in.
- OpenAPI is mapped only in Development. There is no checked-in generated API client or dedicated API reference.

## 12. Authentication and authorization

- Authentication is ASP.NET Core Identity with HTTP-only cookies, not JWT bearer tokens.
- The cookie uses `SameSite=None`, `Secure=Always`, and a 30-minute sliding expiration. Keep local browser flows on HTTPS and preserve credentialed CORS behavior.
- Protected API controllers use `[Authorize]`; the frontend router guard does not replace server-side authorization.
- Data access is generally scoped by `ProjectMember` membership. The `Role` field exists, but controllers do not currently enforce role-specific permissions.
- Identity requires passwords of at least eight characters and a digit. Lockout occurs after five failed attempts for 15 minutes; login requests also have a per-IP rate limit. Respect the existing rate-limit policies when changing auth or attachment endpoints.
- Password reset returns a generic response to avoid confirming whether an email belongs to an account. Do not expose reset tokens, passwords, or credentials in logs or responses.

## 13. Build and validate

Build the .NET solution from the repository root:

```powershell
dotnet build .\Capstone2026.slnx
```

Install frontend dependencies from `capstone2026.client/` when needed, then build and type-check:

```powershell
npm ci
npm run build
```

For a separate frontend type check, run from `capstone2026.client/`:

```powershell
npm run type-check
```

The frontend manifest does not define a `test` script, and the solution contains no test project. The frontend project file mentions Vitest as test-framework metadata, but that does not provide an npm test command. Do not assume automated tests exist; validate affected behavior manually until tests are added.

For container build and startup validation, run `docker compose up --build` from the repository root after setting the local Compose environment. Do not print or paste the expanded Compose configuration into logs or issue reports because environment values can contain credentials.

## 14. Make and submit changes

Start a feature branch and check the working tree from the repository root:

```powershell
git status --short
git switch -c feature/short-description
```

Run the relevant checks from the directories specified above. Review the final changes from the repository root:

```powershell
git diff --check
git diff
git status --short
```

Replace the sample path with each intended relative path. Stage and commit only the intended files, then push the branch from the repository root:

```powershell
git add path\to\intended-file
git commit -m "Describe the change"
git push -u origin feature/short-description
```

Open a pull request against the project’s target branch, describe user-visible and database changes, list validation performed, and call out any required configuration or migration steps. Never include secrets, local environment files, build output, or unrelated worktree changes.

## 15. Maintenance notes

- Keep `package-lock.json` in sync with frontend dependency changes; use `npm ci` for reproducible installs.
- The frontend Dockerfile uses Node 20, but `package.json` declares Node 22.18.x or 24.12.0+. Verify/update the image before relying on a containerized frontend build.
- Compose does not wait for PostgreSQL readiness and does not apply database migrations automatically.
- The API requires Azure Blob service URI and container settings at startup even when attachment features are not being exercised. Its active storage implementation uses `DefaultAzureCredential`.
- Compose's `attachment_storage` volume is declared but unused; attachment bytes are stored in Azure Blob Storage, while metadata is stored in PostgreSQL.
- Keep production settings and credentials outside source control. The root `.env` is ignored, but check `git status` before staging and never copy local credentials into tracked files.
- The EF tool major version (11) differs from the EF Core package major version (10); check compatibility before database work.
- The current workflow and deployment docs should be reviewed before changing hosting or release procedures; the checked-in CI workflow deploys the frontend, and backend/database deployment steps are not automated by it.

## Related documentation

- [Architecture](ARCHITECTURE.md)
- [Database](DATABASE.md)
- [Deployment](DEPLOYMENT.md)

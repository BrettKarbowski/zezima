# Zezima

Zezima is a project and sprint management application developed as a Fall 2026 capstone project. It provides a browser-based workspace for organizing projects, planning and tracking tasks, managing sprints, and reviewing sprint progress. The application is composed of a Vue single-page frontend and an ASP.NET Core API backed by PostgreSQL.

This document describes what is present in this repository. Where deployment or operational details are not defined here, they are identified as items to verify rather than assumed.

## 1. Project overview and features

Implemented application features include:

- Account registration, login, logout, current-user lookup, forgot-password, and password reset.
- Project creation and editing, project membership, and project archive/restore.
- A project backlog with task ordering and movement between the backlog and boards.
- Task creation and editing, status/type/priority/labels stored as task details, task archival, and comments (including parent-comment IDs).
- Task file attachments with upload, download, and deletion endpoints.
- Sprint boards with a name, dates, and goal; only one active sprint is allowed per project. Ending a sprint records final metrics, archives completed tasks on the sprint, and moves unfinished tasks back to the project's default board.
- Project and sprint reporting, including task distribution, historical snapshots, scope changes, and completion metrics.

## 2. Technology stack

| Area | Technology | Version evidenced in the repository |
|---|---|---|
| Frontend | Vue, Vue Router, Pinia, Vuetify | Vue `^3.5.40`; Vue Router `^5.3.1`; Pinia `^4.0.3`; Vuetify `^4.2.2` |
| Frontend build | Vite, TypeScript | Vite `^8.1.5`; TypeScript `~6.0.0` |
| Frontend runtime | Node.js | Package engine: `^22.18.0` or `>=24.12.0` |
| Backend | ASP.NET Core / .NET | Target framework `net10.0`; Docker SDK/runtime images use .NET 10 |
| Data access | Entity Framework Core, Npgsql | EF Core `10.0.12`; Npgsql EF provider `10.0.3` |
| Authentication | ASP.NET Core Identity | Identity EF package `10.0.12` |
| Database | PostgreSQL | Docker Compose uses `postgres:16-alpine` |
| File storage | Azure Blob Storage SDK | `Azure.Storage.Blobs` `12.30.1` |
| Email | Gmail SMTP | Implemented using .NET `SmtpClient`; SMTP host/port are set in code |
| Local development | Docker Compose | Compose services: `server`, `client`, `postgres_db`, and `pgadmin` |

Dependency versions are those declared in the project manifests; package lock files and image tags should be consulted when reproducing an exact build.

## 3. Application architecture

```text
Browser
  └── Vue 3 + Vite SPA (capstone2026.client)
        └── HTTP API calls with cookie credentials
              └── ASP.NET Core controllers (Capstone2026.Server)
                    ├── ASP.NET Core Identity
                    ├── Entity Framework Core / Npgsql
                    │     └── PostgreSQL
                    ├── Azure Blob Storage for attachment bytes
                    └── Gmail SMTP for password-reset email
```

The API uses cookie-based Identity authentication, not bearer-token authentication. Project, board, task, and user endpoints are implemented by API controllers. `AppDbContext` uses PostgreSQL and stores task details, revision history, attachment metadata, and comments in JSONB columns. Attachment content is stored separately behind the `IFileStorage` interface.

## 4. Repository structure

| Path | Contents |
|---|---|
| `Capstone2026.Server/` | ASP.NET Core API, controllers, models, DTOs, services, configuration, and EF Core migrations |
| `Capstone2026.Server/Controllers/` | Authentication, project, board, task, and user API endpoints |
| `Capstone2026.Server/Data/` | EF Core `AppDbContext` and PostgreSQL model configuration |
| `Capstone2026.Server/Migrations/` | Initial schema and subsequent database migrations |
| `Capstone2026.Server/Services/` | File storage, email delivery, and sprint snapshot services |
| `capstone2026.client/` | Vue/Vite frontend application |
| `capstone2026.client/src/views/` | Project, backlog, board, task, authentication, archive, and reporting pages |
| `capstone2026.client/src/components/` | Shared UI, task, and sprint components |
| `capstone2026.client/src/stores/` | Pinia authentication, project, and task state |
| `.github/workflows/` | Azure Static Web Apps GitHub Actions workflow |
| `compose.yaml` | Local development services and port mappings |
| `Capstone2026.slnx` | .NET solution containing the server and frontend project |
| `README.Docker.md` | Existing generic Docker guidance; see [documentation notes](#17-additional-documentation) |

## 5. System prerequisites

For development outside containers, install:

- Git.
- Node.js matching the frontend engine requirement (`22.18.x` or `24.12.0+`) and npm.
- .NET 10 SDK.
- PostgreSQL 16, or Docker Engine with the Docker Compose plugin.
- Azure credentials and an Azure Blob Storage account/container for attachment operations. The current API registers Azure storage as its active implementation even in Development.
- Gmail SMTP credentials if password-reset email delivery is required.

The frontend Dockerfile currently uses `node:20-alpine`, which does not match the Node.js engine declared by `package.json`. Update/verify that image before relying on the containerized frontend build.

## 6. Installation and local setup

1. Clone the repository and change into its root directory.
2. Install frontend dependencies:

   ```sh
   cd capstone2026.client
   npm ci
   cd ..
   ```

3. Configure the API's Development database connection using `ConnectionStrings__DefaultConnection` (or .NET user-secrets). The setting must point to a PostgreSQL database accessible to the API.
4. Configure Azure storage using the keys in [Environment configuration](#11-environment-configuration). The API fails during startup if the Azure Blob service URI is missing; a valid container name and Azure credentials are also needed for storage operations.
5. Apply the EF Core migrations as described in [PostgreSQL and migrations](#10-postgresql-database-and-migrations).
6. Start the API and frontend using the instructions in [Backend development](#9-backend-development) and [Frontend development](#8-frontend-development).

No sample environment file is tracked. Local `.env` files exist in this checkout but are not tracked; their values are intentionally not reproduced here.

## 7. Docker Compose

From the repository root, Docker Compose builds and starts the declared services:

```sh
docker compose up --build
```

| Compose service | Host port | Purpose |
|---|---:|---|
| `server` | `5000` | ASP.NET Core API, mapped to container port `8080` |
| `client` | `3000` | Vite development server, mapped to container port `5173` |
| `postgres_db` | `5432` | PostgreSQL 16 |
| `pgadmin` | `5050` | pgAdmin web interface |

Open the frontend at `http://localhost:3000` and pgAdmin at `http://localhost:5050`. Compose defines a named `pgdata` volume for PostgreSQL persistence. It also declares an `attachment_storage` volume, but no service mounts that volume.

Before using Compose, provide the root `.env` variables named below. The API's current startup path requires Azure Blob Storage configuration. The Gmail settings are needed for password-reset email delivery. Compose also contains development database and pgAdmin defaults in its YAML; do not reuse those defaults outside isolated local development, and replace them locally if needed. No credentials are repeated in this guide.

`depends_on` is configured, but the database service has no health check; startup ordering does not guarantee PostgreSQL is ready when the API connects. The Dockerized client also uses Node 20 despite the package's newer engine requirement (see [Troubleshooting](#16-troubleshooting)).

Stop the services with:

```sh
docker compose down
```

This leaves the named database volume in place.

## 8. Frontend development

From `capstone2026.client/`:

```sh
npm ci
npm run dev
```

Vite listens on port `5173` by default; Compose publishes it on host port `3000`. The frontend reads `VITE_API_URL` as the API base URL. If it is empty, the client uses relative `/api` paths. The Vite proxy in `vite.config.ts` targets the Compose service name `server`, so native (non-Compose) frontend development must ensure the API base URL/proxy resolves to the locally running API.

Build and type-check the frontend:

```sh
npm run build
```

`npm run lint` is available, but its configured Oxlint and ESLint commands include `--fix` and may modify files. `npm run preview` serves a previously built frontend.

## 9. Backend development

The server targets .NET 10. From `Capstone2026.Server/`, configure the Development connection string and Azure Blob settings, then run:

```sh
dotnet restore
dotnet run --launch-profile http
```

The `http` launch profile binds the API to port `5166`. The project also has an `https` profile (HTTPS port `7250`, HTTP port `5166`) and uses the ASP.NET SPA proxy during development. For browser authentication, use a frontend/API setup compatible with the API's secure cookie and CORS configuration.

Build the complete solution from the repository root:

```sh
dotnet build Capstone2026.slnx
```

The API maps OpenAPI only in Development. No Swagger UI or API reference guide is present in the repository.

## 10. PostgreSQL database and migrations

`AppDbContext` uses PostgreSQL through Npgsql. Compose provides a local PostgreSQL 16 service named `postgres_db` on host port `5432`; its data directory is persisted in the `pgdata` named volume. For a database installed directly on the host, configure the API's Development connection string to use that PostgreSQL instance instead.

The API selects its database connection by environment:

- Development: `ConnectionStrings__DefaultConnection`.
- Any non-Development environment: `ConnectionStrings__PostgresConnection`.

Apply migrations from `Capstone2026.Server/` after configuring the appropriate connection:

```sh
dotnet tool restore
dotnet ef database update
```

The tracked migrations progress from `InitialCreate` through `AddSprintReportMetrics`; the model snapshot is `Migrations/AppDbContextModelSnapshot.cs`. The API does not call `Database.Migrate()` on startup, so applying migrations is an explicit deployment/setup step.

The repository's local tool manifest pins `dotnet-ef` `11.0.0`, while the server references EF Core `10.0.12`. Verify tool compatibility with the installed .NET SDK and EF packages before using it for a production schema update.

## 11. Environment configuration

ASP.NET Core supports environment variables using double underscores to represent configuration sections. Configure these values in an untracked local environment or secret store; do not commit credentials.

| Configuration key | Required/used for |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection when `ASPNETCORE_ENVIRONMENT=Development` |
| `ConnectionStrings__PostgresConnection` | PostgreSQL connection outside Development |
| `PostgreSql__UseEntraAuthentication` | Enables Azure Entra authentication for PostgreSQL using `DefaultAzureCredential` when set to `true` |
| `Storage__Azure__ServiceUri` | Required Azure Blob service URI; the API throws during startup when absent |
| `Storage__Azure__ContainerName` | Azure Blob container name required by the active storage service |
| `Gmail__Address` | Gmail SMTP account used to send password-reset messages |
| `Gmail__AppPassword` | Gmail SMTP app password; required for password-reset email delivery |
| `Gmail__FromName` | Optional sender display name; code supplies a default when omitted |
| `FrontendUrl` | Optional frontend origin used for CORS and password-reset links |
| `VITE_API_URL` | Frontend API base URL; defined in the client environment files |
| `ASPNETCORE_ENVIRONMENT` | Selects Development versus non-Development API configuration |

The root `.env` keys currently consumed by Compose are `AZURE_STORAGE_SERVICE_URI`, `AZURE_STORAGE_CONTAINER_NAME`, `GMAIL_ADDRESS`, and `GMAIL_APP_PASSWORD`; Compose maps them to the API settings above. The tracked `appsettings.json` files contain logging, `PostgreSql:UseEntraAuthentication`, and host settings, but no connection strings. There is no tracked `.env.example`.

`Storage__Local__RootPath` is read by the `LocalFileStorage` implementation, but `Program.cs` currently registers `AzureBlobFileStorage` unconditionally. Local storage is therefore not selectable through configuration alone in the current application startup.

## 12. Authentication and security

- ASP.NET Core Identity persists user accounts through EF Core. Registration signs the new account in immediately; email confirmation is disabled.
- Password policy requires at least eight characters and a digit. Uppercase, lowercase, and non-alphanumeric characters are not required by the configured policy.
- Identity lockout is enabled after five failed attempts for 15 minutes. The login endpoint also has an IP-based limit of five requests per minute.
- Authentication uses an HTTP-only cookie configured as `SameSite=None`, `Secure=Always`, with a 30-minute sliding expiration. The API returns `401`/`403` for API authentication failures rather than redirecting to a login page.
- Authenticated API requests are subject to a global limit of 300 requests per minute, partitioned by user or IP. Attachment uploads have a separate limit of 10 per minute, also partitioned by user or IP.
- Project, board, task, and user controllers require authentication. Project data access checks project membership; the `ProjectMember` record has a role field, but separate role-based permissions are not documented in the implementation.
- Password-reset tokens expire after one hour. Reset emails use Gmail SMTP. The forgot-password response is designed not to reveal whether an email address belongs to an account.
- CORS allows the configured local frontend origins and the deployed Static Web Apps origin, with optional `FrontendUrl` added from configuration.

Production cookie, CORS, email, database, and storage settings must be aligned with the actual deployment origins and HTTPS configuration.

## 13. File attachment storage

Task attachment metadata (ID, original filename, content type, size, storage key, uploader, and upload time) is stored with the task in PostgreSQL JSONB. The file bytes are accessed through `IFileStorage`.

The active implementation is `AzureBlobFileStorage`, which uses the configured Azure Blob service URI and container name and authenticates with `DefaultAzureCredential`. It uploads without overwriting existing blobs. Ensure the API's runtime identity has the necessary Azure Blob data access and that the container exists; the repository does not document account provisioning or role assignment.

`LocalFileStorage` implements filesystem storage under `Storage:Local:RootPath` (or an application-relative `storage` directory), but is not registered by the current `Program.cs`. The Compose `attachment_storage` volume is declared but not mounted, so it does not persist attachments for the current API configuration.

## 14. Build and testing

| Check | Command |
|---|---|
| Restore/build .NET solution | `dotnet build Capstone2026.slnx` |
| Build and type-check frontend | `cd capstone2026.client` then `npm run build` |
| Lint frontend | `cd capstone2026.client` then `npm run lint` (auto-fix enabled) |
| Run frontend in development | `cd capstone2026.client` then `npm run dev` |

No application test projects or tracked test files were found, and `package.json` does not define a test script. Automated test coverage and test execution procedures therefore cannot be confirmed from this repository.

## 15. Azure production deployment

The repository contains one GitHub Actions workflow for Azure Static Web Apps. It runs on pushes to `main` and pull requests targeting `main`; the workflow builds/deploys `capstone2026.client` with `dist` as its output and closes the preview deployment when a pull request closes. It references a GitHub Actions secret for the Static Web Apps deployment token.

The workflow's `api_location` is empty: it deploys the frontend only and does not deploy `Capstone2026.Server`. The repository does not provide a complete automated deployment pipeline for the API, PostgreSQL, or Blob Storage. The backend must be hosted and configured separately, and the frontend's `VITE_API_URL`, backend CORS `FrontendUrl`, secure cookies, and API hosting origin need to agree.

For a backend deployment, the code expects `ConnectionStrings__PostgresConnection` outside Development. PostgreSQL Entra authentication can be enabled through `PostgreSql__UseEntraAuthentication`; Azure Blob Storage uses `DefaultAzureCredential`. The repository does not verify the production hosting service, database provisioning, managed identity assignments, secret-store setup, DNS/TLS configuration, or an end-to-end release procedure. There is a Visual Studio publish profile in the server project, but its contents were not inspected because publish profiles can contain deployment-sensitive information.

## 16. Troubleshooting

| Symptom | Checks |
|---|---|
| API stops during startup saying the database connection is missing | Set the connection-string key for the active environment (`DefaultConnection` in Development, `PostgresConnection` otherwise). |
| API stops because Azure Blob ServiceUri is not configured | Set `Storage__Azure__ServiceUri`; also configure the container name and Azure credentials for blob operations. Azure storage is registered even in Development. |
| Database connection fails immediately after `docker compose up` | PostgreSQL has no configured health check; confirm `postgres_db` is ready and reachable before starting/restarting the API. |
| Frontend cannot reach the API outside Compose | Set `VITE_API_URL` to the local API base URL, or adjust the development proxy. The current Vite proxy targets the Compose-only hostname `server`. |
| Login works inconsistently over local HTTP | The API cookie is `Secure=Always` and `SameSite=None`; verify HTTPS, browser cookie behavior, frontend/API origins, and CORS configuration. |
| Password reset email is not delivered | Configure `Gmail__Address` and `Gmail__AppPassword`; check Gmail SMTP account/app-password setup and API logs. The endpoint intentionally returns a generic response. |
| Frontend container reports Node engine warnings or build errors | The frontend package requires Node `22.18.x` or `24.12.0+`, while its Dockerfile uses Node 20. Update/verify the Docker base image before treating container builds as supported. |
| EF migration tooling fails to load or apply migrations | Check the .NET SDK and note the repository pins `dotnet-ef` 11.0.0 while EF Core packages are 10.0.12. Confirm a compatible tool version before updating a database. |

## 17. Additional documentation

- [Docker notes](README.Docker.md) — generic Docker build/run guidance. It does not describe this repository's multi-service Compose configuration in detail.
- [Frontend README](capstone2026.client/README.md) — Vue/Vite template guidance; some setup commands remain useful, but the document is not a full Zezima application guide.
- [Compose configuration](compose.yaml) — authoritative local service names, ports, environment mappings, and volumes.
- [Server project file](Capstone2026.Server/Capstone2026.Server.csproj) — backend framework and package references.
- [Frontend package manifest](capstone2026.client/package.json) — scripts, dependencies, and Node.js engine requirement.
- [Azure Static Web Apps workflow](.github/workflows/azure-static-web-apps-victorious-field-0c4c0c810.yml) — frontend deployment triggers and build paths.

No dedicated API reference, operations runbook, architecture decision records, or database backup guide is present.

## 18. Maintenance responsibilities

The repository does not identify a support team, service owner, on-call contact, or service-level objective. A client hand-off should assign owners for:

- Azure Static Web Apps and API hosting, CI/CD secrets, DNS, and TLS certificates.
- PostgreSQL availability, backups, restore testing, migration approval, and access control.
- Azure Blob Storage availability, access assignments, retention, and recovery.
- Gmail SMTP credentials and password-reset delivery monitoring.
- Dependency and runtime upgrades for .NET, Node.js, npm packages, PostgreSQL, and container images.
- Security reviews, account access, incident response, and application monitoring/log retention.

Backups, retention periods, alerting, production readiness checks, and recovery objectives are not defined in the repository and must be established by the operating organization.

## 19. Project and release information

- Product name: **Zezima**.
- Project description in the original root README: Fall 2026 capstone project.
- Frontend package version: `0.0.0` (the package manifest's placeholder version).
- No Git release tags or changelog were present when this README was prepared.
- The latest tracked EF migration is `20261130074055_AddSprintReportMetrics`.
- No formal release cadence or versioning policy is documented.

## 20. Items to complete or verify for hand-off

1. Confirm production hosting for the backend API and document its deployment procedure.
2. Provide an approved, secret-free environment template and an external secrets-management process; do not commit actual values.
3. Reconcile the Node 20 frontend Docker image with the package's supported Node engine.
4. Verify the supported `dotnet-ef` tool version against EF Core 10 and update migration instructions as needed.
5. Confirm whether local attachment storage should be activated and whether the Compose volume should be mounted, or document Azure Blob as the only supported mode.
6. Establish database and blob backup/restore procedures, retention, monitoring, and operational owners.
7. Add and document automated backend/frontend tests and a release/versioning process if required by the client.

These items are not represented as completed functionality or verified deployment steps in this README.

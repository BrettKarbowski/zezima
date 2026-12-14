# Zezima Troubleshooting

This guide is based on the checked-in configuration and implementation in this repository. It separates confirmed behavior from possible causes. Do not assume that a deployment or external Azure resource matches the repository settings without verification.

When collecting diagnostics, do not paste connection strings, app passwords, Azure publish-profile credentials, deployment tokens, password-reset tokens, or expanded `.env` output into issue reports or chat.

## Where to run commands

Unless a section says otherwise, run commands from these directories:

- **Repository root:** `C:\Users\name\source\repos\Capstone2026`
- **Frontend:** `C:\Users\name\source\repos\Capstone2026\capstone2026.client`
- **Backend:** `C:\Users\name\source\repos\Capstone2026\Capstone2026.Server`

PowerShell examples use Windows paths and do not print secret values.

## 1. Docker Compose startup problems

### Symptoms

- `docker compose up --build` fails to build or start a service.
- The frontend opens at `http://localhost:3000` but cannot reach the API.
- The API container exits or restarts.
- PostgreSQL or pgAdmin is not reachable.
- The browser reports a connection error or a blank page.

### Likely causes

- Docker Desktop or the Compose plugin is not running or installed.
- A required host port is already in use.
- Required root `.env` values are missing.
- The server is started before PostgreSQL is ready.
- The frontend Docker image is not compatible with the versions declared by `package.json`.
- The server image or build context is missing a project required by `Capstone2026.Server.csproj`.
- A container image, NuGet package, npm package, or network resource cannot be downloaded.

The repository's frontend Dockerfile uses `node:20-alpine`, while `package.json` requires Node `^22.18.0` or `>=24.12.0`. Compose does not define a PostgreSQL health check, so `depends_on` only orders container startup and does not guarantee that PostgreSQL is ready.

### Diagnose

From the repository root:

```powershell
docker compose ps
docker compose ps -a
docker compose logs --tail=200
docker compose logs --tail=200 server
docker compose logs --tail=200 client
docker compose logs --tail=200 postgres_db
docker compose config --services
```

Check whether the host ports are already occupied:

```powershell
Get-NetTCPConnection -State Listen -LocalPort 3000,5000,5432,5050 |
  Select-Object LocalAddress, LocalPort, OwningProcess
```

Do not use `docker compose config` if the output is being shared: it can expand environment values containing credentials.

Verify only the presence of required root `.env` names, without printing values:

```powershell
Get-ChildItem Env:AZURE_STORAGE_SERVICE_URI,Env:AZURE_STORAGE_CONTAINER_NAME,
  Env:GMAIL_ADDRESS,Env:GMAIL_APP_PASSWORD -ErrorAction SilentlyContinue |
  ForEach-Object { "$($_.Name)=set" }
```

This command does not verify that a value is valid.

### Recommended solutions

1. Start Docker Desktop, wait until it is ready, and retry.
2. Stop the process using a conflicting host port, or change the host-side port in `compose.yaml`.
3. Create the root `.env` with the configuration names listed in section 12. Never reuse local credentials in production.
4. Build and start one service at a time to isolate the failure:

   ```powershell
   docker compose up --build postgres_db
   docker compose up --build server
   docker compose up --build client
   ```

5. If the API reports it started before PostgreSQL was ready, wait until PostgreSQL is accepting connections, then restart only the server:

   ```powershell
   docker compose restart server
   docker compose logs --tail=100 server
   ```

6. If the frontend build reports unsupported Node dependencies or engine failures, verify the Dockerfile's Node image against `package.json` before relying on the container build.
7. If server restore/build fails on `capstone2026.client.esproj`, inspect both the Docker build context and project reference. The Compose server build currently uses the repository root context, but the Dockerfile should provide every project file referenced during restore and publish.
8. After rebuilding, check each endpoint:

   ```powershell
   curl.exe -I http://localhost:3000
   curl.exe -I http://localhost:5000
   curl.exe -I http://localhost:5050
   ```

An HTTP response only establishes that a listener is reachable; it does not prove database or authentication behavior.

To remove containers without deleting the PostgreSQL data volume:

```powershell
docker compose down
```

Do not use destructive volume deletion unless the loss of the local database is acceptable.

## 2. Frontend installation and npm errors

### Symptoms

- `npm ci` or `npm install` fails.
- npm reports an engine mismatch or unsupported Node/npm version.
- Native modules cannot load on Windows or in the container.
- Packages appear missing after switching branches or restoring the repository.
- `node_modules` is stale or from a different platform.

### Likely causes

- Node is not at a version allowed by `package.json`.
- `package-lock.json` is missing, out of sync, or a stale dependency has been committed.
- npm is interrupted or the cache is corrupt.
- Windows PowerShell execution policy blocks npm-generated `.ps1` scripts.
- Dependencies were previously installed for another Node/OS architecture.

The checked-in lockfile is [package-lock.json](../capstone2026.client/package-lock.json). The Docker frontend image uses Node 20, but the package manifest declares Node `22.18.x` or `24.12.0+`.

### Diagnose

Run from `capstone2026.client/`:

```powershell
node --version
npm --version
npm config get registry
npm ci --dry-run
npm ls --depth=0
Get-ChildItem package-lock.json,node_modules -Force
```

If a `.ps1` shim is blocked, verify whether `.cmd` scripts work:

```powershell
npx vite --version
Get-ExecutionPolicy -List
```

### Recommended solutions

1. Install Node `22.18.x` or `24.12.0+` and reopen the terminal.
2. Remove stale dependencies and reinstall exactly from the lockfile:

   ```powershell
   Remove-Item -Recurse -Force node_modules
   npm ci
   ```

   Run this only for the frontend directory; do not remove it from the repository root.
3. If a manifest has changed intentionally, update the lockfile:

   ```powershell
   npm install
   ```

   Review the resulting [package-lock.json](../capstone2026.client/package-lock.json) change.
4. For an npm cache problem, use a conservative cache verification:

   ```powershell
   npm cache verify
   npm ci
   ```

5. If PowerShell blocks npm shims, invoke the `.cmd` entry or correct local execution policy rather than using bypass flags broadly.
6. Rebuild the frontend container after changing `node_modules` or the Dockerfile:

   ```powershell
   docker compose build --no-cache client
   docker compose up client
   ```

Commands are run from the repository root for the final two steps.

## 3. Frontend build and TypeScript errors

### Symptoms

- `npm run build` fails in `vue-tsc --build`.
- Vite reports unresolved imports or an invalid alias.
- TypeScript reports missing properties, mismatched API models, or invalid `.vue` imports.
- The build succeeds locally but fails in Static Web Apps or a container.

### Likely causes

- Node/npm or package versions differ from the lockfile.
- A frontend interface no longer matches the API JSON shape.
- An import or `@` alias is incorrect.
- TypeScript-generated build metadata is stale.
- The wrong Vite environment file is active.
- The frontend Docker image does not meet the package engine requirement.

### Diagnose

Run separately from `capstone2026.client/`:

```powershell
npm run type-check
npm run build-only
npm run build
npm ls vue-tsc typescript vite
node --version
```

Inspect the environment files, without adding credentials:

```powershell
Get-Content .env.development
Get-Content .env.production
```

The frontend uses `@` as an alias for `src/`, as configured in [vite.config.ts](../capstone2026.client/vite.config.ts).

### Recommended solutions

1. Fix the reported source or model mismatch and rerun `npm run type-check`.
2. If stale incremental metadata is the cause, remove only frontend build metadata and retry:

   ```powershell
   Remove-Item -Recurse -Force node_modules/.tmp -ErrorAction SilentlyContinue
   npm run type-check
   ```

3. Reinstall dependencies with `npm ci` if package resolution differs.
4. Keep frontend models in `src/models/` aligned with controller response objects.
5. Use `VITE_API_URL` explicitly for a host-native frontend or Azure deployment.
6. `npm run lint` is available but runs Oxlint and ESLint with `--fix`; run it only when the working tree can be reviewed and changes are acceptable.

## 4. Backend build and startup problems

### Symptoms

- `dotnet build` or `dotnet restore` fails.
- `dotnet run` cannot start or listens on an unexpected port.
- The API exits with a startup exception.
- OpenAPI is unavailable.
- The Docker server container exits immediately.

### Likely causes

- The wrong .NET SDK is active; the project targets `net10.0`.
- A required database connection or Blob service URI is missing.
- Azure credential setup is incomplete.
- A launch profile has not been selected or the SPA proxy is unavailable.
- The server Dockerfile build context does not include all project dependencies.
- The server Dockerfile's Linux shell command or architecture settings prevent the publish stage from completing.

The project does not register a health endpoint in `Program.cs`. OpenAPI is mapped only in Development.

### Diagnose

From the repository root:

```powershell
dotnet --info
dotnet build .\Capstone2026.slnx
```

For a host run, from `Capstone2026.Server/`:

```powershell
dotnet restore
dotnet run --launch-profile http
```

Inspect only configured key names, not values:

```powershell
dotnet user-secrets list --project .\Capstone2026.Server\Capstone2026.Server.csproj
```

The launch profiles expose HTTP `5166` and HTTPS `7250` (`https` also exposes `5166`). The Docker Compose server maps container `8080` to host `5000`.

### Recommended solutions

1. Install the .NET 10 SDK and reopen the terminal.
2. Configure the environment key required for the active environment:
   - Development: `ConnectionStrings:DefaultConnection`
   - Non-Development: `ConnectionStrings:PostgresConnection`
   - Always: `Storage:Azure:ServiceUri`
   - For container registration: `Storage:Azure:ContainerName`
3. Run without the SPA proxy for a backend-only diagnostic:

   ```powershell
   cd C:\Users\name\source\repos\Capstone2026\Capstone2026.Server
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet run --no-launch-profile --urls "https://localhost:7250;http://localhost:5166"
   ```

4. Trust the local HTTPS certificate if browser sign-in or an HTTPS client rejects it:

   ```powershell
   dotnet dev-certs https --trust
   ```

5. Treat startup exceptions for a missing database or Blob setting as configuration failures, not as an ASP.NET build issue.
6. For Docker, build the server alone and read the failing stage:

   ```powershell
   docker compose build --no-cache server
   docker compose up server
   ```

   Run these from the repository root.

## 5. Database connection failures

### Symptoms

- The API throws that a database connection string is not configured.
- Requests to projects, tasks, or authentication return a server error.
- Compose's API cannot connect to `postgres_db`.
- Direct PostgreSQL tools cannot reach the host or container.

### Likely causes

- The wrong connection key is set for the active environment.
- The API and PostgreSQL use different networks or hostnames.
- PostgreSQL is not ready or is using a different port/database.
- Credentials, firewall rules, TLS, or Entra authentication settings are wrong.
- The database exists but its schema has not been migrated.

The API uses `DefaultConnection` in Development and `PostgresConnection` outside Development. Compose provides a `postgres_db` hostname for containers and maps PostgreSQL to host port `5432`.

### Diagnose

From the repository root, inspect configured key names only:

```powershell
dotnet user-secrets list --project .\Capstone2026.Server\Capstone2026.Server.csproj
docker compose ps postgres_db
docker compose logs --tail=200 postgres_db
docker compose exec postgres_db pg_isready -U myuser -d zezimadb
```

Do not use `docker compose logs` with `compose.yaml` values containing credentials in screenshots or issue reports.

For the host API, ensure PostgreSQL is listening on the configured host and port:

```powershell
Test-NetConnection localhost -Port 5432
```

For Azure PostgreSQL, verify the resource owner's server name, network rules, TLS requirements, database name, managed identity, and role grants. `PostgreSql:UseEntraAuthentication=true` uses `DefaultAzureCredential`; repository files do not establish Azure resource names or role assignments.

### Recommended solutions

1. In Development set `ConnectionStrings__DefaultConnection` or the colon form in user secrets. The host/container distinction matters:
   - Container API: use `postgres_db` and port `5432`.
   - Host API: use `localhost` and port `5432` for the Compose-mapped database.
2. Outside Development set `ConnectionStrings__PostgresConnection`.
3. Wait for PostgreSQL and restart the API service if Compose started it too early.
4. Apply migrations as described in section 6.
5. For Entra authentication, confirm `DefaultAzureCredential` can see an approved identity and that the database principal has the required role.
6. Do not copy Compose development credentials into Azure or any shared environment.

## 6. Entity Framework Core migration problems

### Symptoms

- `dotnet ef` is not found or exits with a version mismatch.
- Migration creation does not detect model changes or fails during startup.
- `database update` cannot find a migration or cannot connect.
- A deployed API behaves as though a table or column is missing.
- Migration history differs between environments.

### Likely causes

- The EF tool is not restored or is incompatible with the project.
- The EF startup project cannot obtain the database or Blob configuration.
- The wrong environment/configuration key is being used.
- PostgreSQL is not reachable or migrations are being applied to the wrong database.
- Migration code or the model snapshot was edited after deployment.
- No migration has been applied because startup does not migrate the database.

The repository has migrations through `AddSprintReportMetrics`, stores its model snapshot in `AppDbContextModelSnapshot.cs`, and explicitly does not call `Database.Migrate()` or `EnsureCreated()` during startup. Its tool manifest declares `dotnet-ef` 11.0.0 while EF Core packages are 10.0.12, so verify compatibility.

### Diagnose

Run from `Capstone2026.Server/` or the repository root:

```powershell
dotnet ef --version
dotnet ef migrations list --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
dotnet ef dbcontext info --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

Restore the tool manifest from the repository root:

```powershell
dotnet tool restore
```

If tool discovery differs by working directory, also verify the manifest used by the repository:

```powershell
dotnet tool run dotnet-ef --version
```

Run only after setting the target database and required startup configuration.

### Recommended solutions

1. Restore the tool and confirm a compatible EF tool/SDK combination.
2. Configure the Development or production connection key before migration commands.
3. Apply a migration from the repository root:

   ```powershell
   dotnet ef database update --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
   ```

4. To target a specific migration:

   ```powershell
   dotnet ef database update <MigrationName> --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
   ```

5. Create a migration from the repository root:

   ```powershell
   dotnet ef migrations add <MigrationName> --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
   ```

6. Review the generated migration and snapshot. Back up or snapshot the database before a shared or production update.
7. Do not edit an already-applied migration to hide a deployed schema mismatch. Add a new corrective migration instead, after owner approval.
8. Add migrations to the backend deployment sequence; the checked-in GitHub workflow only deploys the frontend.

## 7. Authentication and login problems

### Symptoms

- Registration or login returns `401`.
- `/api/auth/me` returns `401`.
- The login UI reports invalid credentials or inability to connect.
- Protected pages redirect to `/login`.
- The account is temporarily unavailable after repeated attempts.
- Password reset links expire or do not work.

### Likely causes

- Username or password is incorrect.
- ASP.NET Identity has locked the account.
- The login endpoint/IP has reached its rate limit.
- The browser did not send or accept the Identity cookie.
- Frontend and API origins do not match CORS/cookie requirements.
- Password/reset token expiration or password policy rejection.
- SMTP delivery is misconfigured.

Confirmed behavior:

- Passwords require at least eight characters and a digit.
- Lockout occurs after five failed attempts for 15 minutes.
- Login is limited to five requests per minute per IP.
- Password reset tokens last one hour.
- The application uses an HTTP-only Identity cookie with `SameSite=None`, `Secure=Always`, and a 30-minute sliding expiration.
- Protected API actions return `401`/`403` instead of redirects.

### Diagnose

Test from the directory containing a suitable environment or tool:

```powershell
curl.exe -v -X POST "http://localhost:5166/api/auth/login" ^
  -H "Content-Type: application/json" ^
  -d "{\"username\":\"<username>\",\"password\":\"<password>\"}"
```

Do not put real credentials in scripts or issue reports. Replace the URL for Compose or the deployed API.

Check browser developer tools:

- Network: inspect the login response and `Set-Cookie`/error details.
- Application/Cookies: confirm whether the origin receiving the cookie is HTTPS.
- Console: confirm `VITE_API_URL` and cross-origin request errors.

The frontend uses `credentials: "include"` and some axios calls use `withCredentials: true`.

### Recommended solutions

1. Reset or verify the account credentials; avoid repeated login attempts during lockout/rate limiting.
2. If a `429` response occurs, wait for the one-minute login window or 15-minute account lockout as appropriate.
3. For registration or reset password errors, ensure at least eight characters and at least one digit.
4. Use HTTPS for browser sign-in because the cookie is always `Secure`.
5. Keep API calls credentialed and aligned with the CORS origin policy.
6. For password reset mail, configure `Gmail:Address`, `Gmail:AppPassword`, and optionally `Gmail:FromName` and `FrontendUrl`.
7. Request a fresh reset link when the link is older than one hour or has already been used.
8. Review server logs, but do not log or paste reset tokens or passwords.

## 8. CORS and cookie issues

### Symptoms

- The browser blocks a response as a CORS failure.
- Login succeeds in one origin but `/api/auth/me` reports `401`.
- Cookies are absent from the browser or subsequent API requests.
- Cross-origin axios or fetch requests fail only in production.

### Likely causes

- `VITE_API_URL` points to the wrong frontend/API origin.
- The frontend origin is not allowed by the API CORS policy.
- The frontend uses an HTTP origin while the cookie is always Secure.
- `credentials: "include"` or axios `withCredentials: true` is missing.
- Browser third-party-cookie or privacy settings block a cross-site Identity cookie.
- An API host switch or custom domain was added without updating CORS/configuration.

The API currently allows `http://localhost:3000`, `http://localhost:5173`, `http://localhost:4173`, and the checked-in Static Web Apps origin. It also adds `FrontendUrl` if configured. CORS allows credentials.

### Diagnose

In browser developer tools:

1. Record the exact frontend origin and API origin.
2. Inspect the login response for CORS and cookie headers.
3. Inspect `api/auth/me` request cookies and response status.
4. Confirm the request includes credentials.
5. Test in a normal window and account for third-party-cookie blocking.

For host-native startup:

```powershell
cd C:\Users\name\source\repos\Capstone2026\capstone2026.client
npm run dev
```

### Recommended solutions

1. Set `VITE_API_URL` to the exact API origin, with no trailing slash:

   ```powershell
   $env:VITE_API_URL = "https://localhost:7250"
   npm run dev
   ```

2. Use HTTPS for local and production authentication flows.
3. For Compose, keep the frontend at `http://localhost:3000` and let Vite proxy `/api` to `server:8080`, or set an appropriate API origin only if the deployment topology requires it.
4. Add an exact approved frontend origin through `FrontendUrl` and restart the API. Do not add wildcard origins to an allow-credentials policy.
5. Preserve credentialed fetch/axios calls.
6. If browser privacy settings block third-party cookies, use a same-site/custom-domain design or a browser environment that permits the application's existing `SameSite=None; Secure` cookie policy.

## 9. API errors and common HTTP status codes

### Symptoms

- A page or action stops with an HTTP status displayed in the browser/network tools.
- API calls return JSON errors that differ from the UI.
- The UI shows stale or missing project/task data.

### Likely causes

- Authentication, authorization, validation, route, or resource state is invalid.
- The global or endpoint-specific rate limiter was reached.
- The database or Blob storage operation failed.
- The frontend is calling the wrong origin or route.

### Diagnose

Use browser Network inspection and capture the:

- Request URL and method.
- Status code.
- Response body.
- Request's credential mode.

Verify routes against the controllers under [Controllers](../Capstone2026.Server/Controllers/) and run the API locally with OpenAPI enabled in Development.

The .NET launch profile normally exposes local HTTP `5166` and HTTPS `7250`.

### Common status codes

| Status | What it can mean in this application | Recommended check |
|---|---|---|
| `400 Bad Request` | Invalid payload, missing project/backlog/default board, password policy failure, or invalid reset request. | Inspect the response JSON and controller validation. Verify required project/task state. |
| `401 Unauthorized` | No valid Identity cookie or no authenticated user. | Login again, check `/api/auth/me`, CORS, and credentials. |
| `403 Forbidden` | The user is authenticated but is not a member/authorized project member for the requested data. | Verify project membership and the task/backlog/project relationship. |
| `404 Not Found` | Route/resource not found, or an attachment metadata/blob does not exist. | Verify IDs, route spelling, migrations, and Blob storage key existence. |
| `429 Too Many Requests` | Login, global API, or attachment upload rate limit exceeded. | Wait for the relevant fixed window; login is five per minute, uploads are ten per minute, and the global limit is 300 per minute. |
| `500 Internal Server Error` | Unhandled database, startup, storage, or application exception. | Review API logs and remove secrets from any pasted log. Confirm database and Blob configuration. |

The backend is controller-based and does not contain a dedicated health endpoint. Use a known read endpoint or API smoke test appropriate to the environment.

## 10. Azure deployment and publishing problems

### Symptoms

- Static Web Apps workflow fails or does not run.
- Frontend preview or production deployment is missing.
- The backend fails to start on App Service.
- App Service starts but database or Blob operations fail.
- The frontend opens but API calls fail.

### Likely causes

- GitHub Actions secret or branch trigger is incorrect.
- Frontend build fails in Ubuntu due to Node or dependency mismatch.
- Static Web Apps deployment is successful but `VITE_API_URL` is wrong.
- App Service app settings or publish credentials are missing.
- Backend is published with the wrong runtime/artifact or migrations have not run.
- CORS, database network/TLS, or managed identity settings differ from Azure.

The checked-in workflow builds only [the frontend](../capstone2026.client/) and deploys to Azure Static Web Apps. It does not build or deploy the backend or apply migrations.

### Diagnose

From the repository root:

```powershell
git status --short
git branch --show-current
dotnet build .\Capstone2026.slnx
```

From `capstone2026.client/`:

```powershell
npm ci
npm run build
```

In GitHub Actions, inspect the failing workflow step and verify:

- `AZURE_STATIC_WEB_APPS_API_TOKEN_VICTORIOUS_FIELD_0C4C0C810` exists as the repository secret.
- The workflow runs against `main` or an open PR targeting `main`.
- `app_location` is `./capstone2026.client` and `output_location` is `dist`.

In Azure, verify the App Service resource and application settings with an authorized account. Do not download or print secret values.

### Recommended solutions

1. Fix the frontend build locally before rerunning the workflow.
2. Confirm the production `VITE_API_URL` equals the checked-in App Service HTTPS origin.
3. Confirm the Static Web Apps origin is allowed by the API CORS policy.
4. Use the checked-in Web Deploy publish profile only with an authorized Azure account or reconfigure deployment credentials through Azure.
5. Before App Service publishing, confirm the application settings required in section 12.
6. Apply database migrations as a separate controlled step.
7. Confirm App Service runtime stack/platform, startup command/artifact format, managed identity, database network access, and Blob role assignments.
8. Review App Service logs and GitHub Actions logs. Redact credentials before sharing.

The repository verifies a frontend Static Web Apps URL and a backend App Service URL, but not every Azure resource setting. Confirm live settings separately.

## 11. File upload and attachment problems

### Symptoms

- Upload fails or is rejected.
- Download returns `404`.
- Delete succeeds from the UI but the blob remains, or the reverse occurs.
- A database record exists but the file cannot be opened.
- Upload takes too long or stops near a size limit.

### Likely causes

- The file is empty or larger than the confirmed 25 MB application limit.
- The request exceeds the controller's 26 MB request-size limit.
- Uploads exceed ten per minute for the authenticated user/IP.
- The user lacks task/project membership.
- Azure Blob container URI, name, or runtime identity is invalid.
- Blob authorization/network rules are not configured.
- Database metadata update failed after the blob was saved.
- Delete/cleanup occurred in an inconsistent order.

The upload endpoint uses `IFormFile`, stores binary bytes in Azure Blob Storage, and stores camel-cased metadata in PostgreSQL JSONB. Upload does not overwrite an existing blob.

### Diagnose

Run from `capstone2026.client/` only if the UI request is being reproduced:

```powershell
npm run dev
```

Check browser Network details for the upload:

- Request must be `multipart/form-data`.
- Field name is `file`.
- The response should contain attachment metadata.
- `429` indicates upload or global rate limiting.
- `400` indicates empty or oversized file; the application limit is 25 MB.
- `401`/`403` indicates authentication or project/task authorization.

Review API startup/log configuration and Azure resource configuration. Do not print credential values.

### Recommended solutions

1. Verify the file is non-empty and no larger than 25 MB.
2. Wait if the upload endpoint is returning `429`.
3. Sign in and verify the user belongs to the task's project.
4. Confirm `Storage:Azure:ServiceUri` and `Storage:Azure:ContainerName` are set.
5. Confirm the Blob container exists and the runtime identity has the required Blob data role.
6. Confirm App Service/network/firewall settings allow access to Blob Storage.
7. Investigate metadata and blob key consistency. The implementation tries to delete a newly uploaded blob if its database metadata update fails.
8. Confirm Compose does not rely on the declared `attachment_storage` volume: no Compose service mounts it, and active file storage is Azure Blob.

## 12. Environment variable and configuration problems

### Symptoms

- Startup reports missing database or Blob configuration.
- Development API uses the wrong database.
- Production API uses Development settings or vice versa.
- Frontend calls `http://localhost:3000`, `5166`, `7250`, or the wrong Azure URL.
- Password reset links use an unexpected origin.
- Secrets appear in build logs or source-control diffs.

### Likely causes

- ASP.NET Core uses the wrong environment.
- Colon configuration names were supplied as environment variables without double underscores.
- Vite environment variables were edited in the wrong file or shell.
- A shell variable was set locally but not in the process/container/App Service.
- `FrontendUrl` was omitted or contains a mismatched origin.
- Credentials were accidentally added to tracked files.

ASP.NET Core uses:

- `ASPNETCORE_ENVIRONMENT=Development` to select `ConnectionStrings:DefaultConnection`.
- `ASPNETCORE_ENVIRONMENT` other than Development to select `ConnectionStrings:PostgresConnection`.
- `Storage:Azure:ServiceUri` and `Storage:Azure:ContainerName` for Blob storage.
- `Gmail:*` for password-reset email.
- `FrontendUrl` for CORS and password-reset links.

In environment variables, use double underscores for section separators.

### Diagnose

From the repository root:

```powershell
$env:ASPNETCORE_ENVIRONMENT
dotnet user-secrets list --project .\Capstone2026.Server\Capstone2026.Server.csproj
Get-Content .\.env -ErrorAction SilentlyContinue |
  ForEach-Object { if ($_ -match '^\s*([^#][^=]*)=') { "$($Matches[1].Trim())=<set>" } }
```

The final command shows names only, not values.

From `capstone2026.client/`:

```powershell
Get-Content .env.development
Get-Content .env.production
```

Avoid publishing or committing these outputs if they contain local values.

### Recommended solutions

1. Set untracked local values with user secrets:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<local-postgresql-connection-string>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
   dotnet user-secrets set "Storage:Azure:ServiceUri" "<azure-blob-service-uri>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
   dotnet user-secrets set "Storage:Azure:ContainerName" "<azure-blob-container-name>" --project .\Capstone2026.Server\Capstone2026.Server.csproj
   ```

   Replace placeholders with values outside source control.

2. Set Compose-equivalent environment names in the root `.env`:

   - `AZURE_STORAGE_SERVICE_URI`
   - `AZURE_STORAGE_CONTAINER_NAME`
   - `GMAIL_ADDRESS`
   - `GMAIL_APP_PASSWORD`

   Compose maps these names to ASP.NET Core keys.

3. Set an explicit shell API URL for host-native frontend development:

   ```powershell
   cd C:\Users\name\source\repos\Capstone2026\capstone2026.client
   $env:VITE_API_URL = "https://localhost:7250"
   npm run dev
   ```

4. Do not place secrets in `VITE_*` variables: Vite exposes them to browser code.
5. In App Service, configure the complete non-Development key set in application settings using managed identities or secret references where appropriate.
6. Rotate credentials if a real password, app password, connection string, publish credential, or deployment token is found in a tracked file or issue report.
7. Review the working tree before committing:

   ```powershell
   git status --short
   git diff --stat
   git diff
   ```

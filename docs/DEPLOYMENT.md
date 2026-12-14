# Zezima Deployment

## Status labels

- **Verified:** directly established by a checked-in workflow, configuration file, source file, or publish profile.
- **Needs confirmation:** not established by the repository; requires project-owner or Azure-portal verification before use.

## 1. Production hosting architecture

**Verified**

- The frontend is deployed to Azure Static Web Apps.
  - Static Web Apps resource URL: `https://victorious-field-0c4c0c810.2.azurestaticapps.net`
- The ASP.NET Core backend is configured for deployment to Azure App Service.
  - App Service resource name: `app-fa26-zezima`
  - App Service URL: `https://app-fa26-zezima-fycne3anf8cnhkaf.centralus-01.azurewebsites.net`
  - App Service resource group: `rg-capstone-fa26-zezima`
- The publish profile uses Microsoft Deployment (MSDeploy) with `Microsoft.Web/sites` resource type and a Release build.
- File attachments are implemented with Azure Blob Storage.
- PostgreSQL is the application database in both Docker Compose and production code.

**Needs confirmation**

- The repository does not contain infrastructure provisioning files or confirm the Azure PostgreSQL server/provider, database name, backup policy, network rules, TLS settings, managed identity configuration, or final App Service plan settings.
- The repository does not show a production database resource or define PostgreSQL as an Azure resource in infrastructure files.
- The repository does not confirm whether the App Service app settings match the values declared in the environment files or publish profile.

The intended browser flow is: Static Web Apps frontend -> HTTPS App Service API -> PostgreSQL and Azure Blob Storage.

## 2. Frontend deployment process

**Verified**

The frontend is a Vue/Vite application under `capstone2026.client/`.

The checked-in GitHub Actions workflow builds and deploys it with these workflow values:

- Application source location: `./capstone2026.client`
- API location: none
- Output location: `dist`
- Production API URL: `https://app-fa26-zezima-fycne3anf8cnhkaf.centralus-01.azurewebsites.net`

The frontend build is defined by `package.json`:

- `npm run build`
- This runs the TypeScript/Vue type check and Vite production build.
- Node engine declaration: Node `22.18.x` or `24.12.x` and later.

Azure Static Web Apps handles routing with `public/staticwebapp.config.json`, which rewrites unknown routes to `/index.html` while excluding static asset extensions and `/assets/*`.

**Needs confirmation**

- Confirm the Azure Static Web Apps custom domain, if one exists.
- Confirm the production deployment token stored in the GitHub repository secret.
- Confirm that the production frontend environment contains `VITE_API_URL` with the actual App Service origin.

## 3. Backend deployment process

**Verified**

The backend is an ASP.NET Core `.NET 10` application under `Capstone2026.Server/`.

The checked-in publish profile:

- Uses the `AzureWebSite` publish provider.
- Uses MSDeploy/WMSVC.
- Targets App Service `app-fa26-zezima`.
- Uses the Release build configuration.
- Enables `SkipExtraFilesOnServer`.
- Launches the configured site after publishing.

The Visual Studio publish profile can be used from Visual Studio or an equivalent MSBuild/MSDeploy process, subject to the user's Azure deployment credentials. The repository does not contain credentials or deployment secrets.

The backend Docker image is defined by `Capstone2026.Server/Dockerfile` and publishes the server project as a self-contained false, framework-dependent application using the .NET 10 ASP.NET runtime. A Docker Compose deployment is not the same as the verified Azure App Service deployment.

**Needs confirmation**

- Confirm whether the App Service runs the framework-dependent publish output or a container.
- Confirm App Service runtime stack, platform, application type, startup command, deployment slot, and managed identity.
- Confirm the App Service deployment credentials or GitHub/Azure deployment identity; no repository workflow deploys the backend.
- Confirm whether database migrations are applied as a separate controlled step before or after backend deployment.

## 4. Database hosting and configuration

**Verified**

- The database is PostgreSQL.
- EF Core and Npgsql are used with ASP.NET Core Identity.
- Outside Development, the API reads `ConnectionStrings:PostgresConnection`.
- In Development, the API reads `ConnectionStrings:DefaultConnection`.
- Optional PostgreSQL Entra authentication is controlled by `PostgreSql:UseEntraAuthentication`; it uses `DefaultAzureCredential`.
- Database migrations are not run by application startup.
- The API does not use `Database.Migrate()` or `EnsureCreated()`.
- Migrations are stored under `Capstone2026.Server/Migrations/`.

For local Compose, PostgreSQL is `postgres:16-alpine`, exposed on host port `5432`, and persisted in the `pgdata` named volume.

**Needs confirmation**

- No production PostgreSQL host, Azure PostgreSQL resource type, server name, database name, server version, backup policy, firewall/network configuration, or TLS configuration is established in the repository.
- The resource owner must confirm the PostgreSQL service, credentials or Entra identity, and migration access.
- If the production database uses Entra authentication, confirm managed identity assignment and PostgreSQL role grants.

Migration commands verified as documented in the repository:

```powershell
dotnet tool restore
dotnet ef migrations add <MigrationName> --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
dotnet ef database update --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

Review migration compatibility before production use: the tool manifest pins `dotnet-ef 11.0.0`, while EF Core packages are `10.0.12`.

## 5. Attachment/file storage configuration

**Verified**

- The active implementation is `AzureBlobFileStorage`.
- Attachment metadata is stored in PostgreSQL JSONB on task records.
- Attachment bytes are uploaded to, downloaded from, and deleted from Azure Blob Storage.
- The storage client uses `DefaultAzureCredential`.
- The configured Blob service URI is `https://zezimastorage.blob.core.windows.net/`.
- The configured container name is `zezimablob1`.
- Uploads do not overwrite existing blobs.

`LocalFileStorage` exists, but `Program.cs` currently registers `AzureBlobFileStorage` unconditionally, so local storage is not a runtime alternative.

**Needs confirmation**

- Confirm the blob account exists and is the intended production resource.
- Confirm the container exists.
- Confirm App Service managed identity or runtime credentials have the required Blob data role.
- Confirm public-access or private-access behavior and network rules.
- Confirm backup, retention, lifecycle, and restore procedures.

The Docker Compose file declares an `attachment_storage` volume, but it is not mounted by a service, so Compose does not persist attachment bytes in that volume.

## 6. Required application settings and environment variables

The following names are configuration keys only; values and secrets must remain outside source control.

### ASP.NET Core backend

- `ASPNETCORE_ENVIRONMENT`
- `ConnectionStrings:DefaultConnection`
- `ConnectionStrings:PostgresConnection`
- `PostgreSql:UseEntraAuthentication`
- `Storage:Azure:ServiceUri`
- `Storage:Azure:ContainerName`
- `Gmail:Address`
- `Gmail:AppPassword`
- `Gmail:FromName`
- `FrontendUrl`

When supplied as environment variables, ASP.NET Core double-underscore equivalents are:

- `ASPNETCORE_ENVIRONMENT`
- `ConnectionStrings__DefaultConnection`
- `ConnectionStrings__PostgresConnection`
- `PostgreSql__UseEntraAuthentication`
- `Storage__Azure__ServiceUri`
- `Storage__Azure__ContainerName`
- `Gmail__Address`
- `Gmail__AppPassword`
- `Gmail__FromName`

### Frontend

- `VITE_API_URL`

### GitHub Actions secret

- `AZURE_STATIC_WEB_APPS_API_TOKEN_VICTORIOUS_FIELD_0C4C0C810`

`GITHUB_TOKEN` is supplied by GitHub Actions for pull request integration.

**Needs confirmation**

- Confirm the actual App Service application settings and secret-store bindings.
- Confirm that no secret values in tracked Compose or environment files are reused in production.
- Confirm a secretless or managed-identity design for PostgreSQL and Blob Storage where applicable.

## 7. GitHub Actions deployment workflow

**Verified**

The workflow is `.github/workflows/azure-static-web-apps-victorious-field-0c4c0c810.yml`.

Triggers:

- Push to `main`
- Pull request opened, synchronized, or reopened against `main`
- Pull request closed against `main`

The main build/deploy job:

- Runs on `ubuntu-latest`
- Checks out the repository
- Uses `Azure/static-web-apps-deploy@v1`
- Runs the `upload` action
- Uses `capstone2026.client` as the application location
- Uses `dist` as the output location
- Leaves `api_location` empty

The pull-request-close job runs `Azure/static-web-apps-deploy@v1` with the `close` action.

The workflow deploys only the frontend. It does not build or deploy the ASP.NET Core backend, migrate PostgreSQL, provision Azure resources, or configure App Service, database, or Blob Storage.

## 8. How to publish updates

### Frontend

**Verified**

1. Commit and push changes to `main`.
2. GitHub Actions triggers the Azure Static Web Apps workflow.
3. The workflow builds `capstone2026.client` and uploads `dist`.
4. Pull requests targeting `main` receive preview behavior through the workflow while open and the preview is closed when the pull request closes.

Do not bypass the workflow by copying built files unless Azure owners confirm that a manual process is required.

### Backend

**Verified publishing option**

The repository includes an Azure App Service Web Deploy publish profile. In Visual Studio or another MSBuild/MSDeploy deployment flow, select the `app-fa26-zezima - Web Deploy` profile and publish the `Capstone2026.Server` project using Release configuration.

**Needs confirmation**

- Confirm that backend changes are also deployed through an approved process, because no GitHub Actions backend deployment workflow is present.
- Confirm migration timing and deployment sequencing.
- Confirm App Service application settings before and after publishing.
- Confirm the backend artifact/package format required by the live App Service.

### Docker Compose

**Verified local process**

From the repository root:

```powershell
docker compose up --build
```

Compose exposes the frontend on host port `3000`, the backend on host port `5000`, PostgreSQL on host port `5432`, and pgAdmin on host port `5050`. Compose is a local development topology, not a verified Azure deployment process.

## 9. How to verify a successful deployment

### Frontend

**Verified URL**

- Open `https://victorious-field-0c4c0c810.2.azurestaticapps.net`.
- Confirm client navigation and refreshes do not return a missing-page response.
- Confirm API requests reach the App Service URL.
- Confirm authentication, project loading, task loading, and attachment operations.

### Backend

**Verified URL**

- Open `https://app-fa26-zezima-fycne3anf8cnhkaf.centralus-01.azurewebsites.net`.
- Confirm the App Service starts and logs no startup exception.
- Confirm HTTPS is active.

**Needs confirmation**

- Confirm whether a health endpoint exists. No dedicated health endpoint is registered in `Program.cs`.
- Confirm the appropriate API smoke-test endpoint or controller route.
- Confirm App Service log and diagnostics collection.

### Database and storage

- Confirm the backend can connect and complete an authenticated database operation.
- Confirm migrations are at the expected EF migration level.
- Confirm a test attachment can upload, download, and delete successfully.
- Confirm App Service logs show no blob authorization or missing-container errors.

## 10. Common deployment problems and recovery steps

| Problem | Recovery |
|---|---|
| Static Web Apps workflow fails | Review the GitHub Actions run; verify repository/build settings and the deployment secret. Re-run the workflow after correcting configuration. |
| Frontend builds but API calls fail | Confirm `VITE_API_URL` is the App Service HTTPS URL, CORS includes the Static Web Apps origin, and the App Service is running. |
| App Service cannot start because the database setting is missing | Set the environment key for the active environment and restart the App Service. Do not place a connection string in source control. |
| Database connection fails | Verify host reachability, firewall/network rules, TLS requirements, credentials or managed identity grants, and the active environment key. |
| EF migration failure | Restore the EF tool, review migration compatibility, back up or snapshot the database as appropriate, and apply migrations with an authorized database identity. Revert or replace only the affected migration after owner approval. |
| App Service cannot start because Blob ServiceUri is missing | Configure the required Azure Blob service URI setting and restart. |
| Blob upload/download/delete is denied | Verify container existence and Blob data role assignments for the runtime identity. Confirm network and firewall access. |
| Password-reset email is not sent | Configure the Gmail settings and verify the Gmail app-password setup. Review App Service logs; the API intentionally returns a generic response. |
| Login/authentication behaves inconsistently | The application cookie uses `Secure=Always` and `SameSite=None`. Verify frontend/API origins, HTTPS, CORS, and browser cookie behavior. |
| Docker Compose database is not ready | PostgreSQL has no Compose health check. Wait for PostgreSQL, then restart the API service. |
| Frontend container build fails with Node engine warnings | The Dockerfile uses Node 20, while the package declares Node `22.18.x` or `24.12.x+`. Confirm and update the frontend base image before using that container as a production artifact. |
| Deployment profile credentials are unavailable | Re-download or reconfigure the App Service publish profile through Azure with an authorized account. Do not add credentials to source control. |

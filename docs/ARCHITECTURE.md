# Zezima Architecture

## Scope and evidence

This document describes the architecture implemented in this repository. It focuses on source-controlled behavior and configuration; hosted Azure resources can be identified by names or URLs in configuration only where the repository provides those values.

This document does not reproduce credentials or connection strings. Configuration keys and resource names are described without secret values.

## 1. System overview

Zezima is a browser-based project and sprint management application. The implemented application areas include:

- User registration, login, logout, password reset, and current-user lookup.
- Project creation, listing, updating, archiving, and restoring.
- Project membership.
- Backlogs and task ordering.
- Default boards and active sprint boards.
- Task creation, updating, archiving, board movement, comments, revision history, and attachments.
- Sprint metrics and historical sprint snapshots.

The repository contains two application components:

1. A Vue 3 single-page application in `capstone2026.client/`.
2. An ASP.NET Core API in `Capstone2026.Server/`.

PostgreSQL is the system of record. Azure Blob Storage holds task attachment bytes, while attachment metadata is stored in PostgreSQL JSONB. Gmail SMTP is used to deliver password-reset email.

```mermaid
flowchart LR
    U[Browser] --> F[Vue 3 SPA]
    F -->|HTTP /api with Identity cookie| A[ASP.NET Core API]
    A -->|EF Core / Npgsql| P[(PostgreSQL)]
    A -->|IFileStorage| B[(Azure Blob Storage)]
    A -->|SMTP| G[Gmail SMTP]
```

## 2. Technology stack

### Frontend

- Vue 3.5.
- Vite 8.
- TypeScript 6.
- Vue Router 5 for route and navigation guards.
- Pinia 4 for application state.
- Vuetify 4 for UI components and styling.
- Browser `fetch` for API calls. `axios` is also a frontend dependency and is used in at least the archived-tasks view.
- `sortablejs` and `vuedraggable` for ordering interactions.
- Node.js 22.18 or 24.12+ is declared by `package.json`.

### Backend

- ASP.NET Core with .NET 10.
- Controllers and API routing.
- ASP.NET Core Identity with integer user IDs.
- Entity Framework Core 10.
- Npgsql provider for PostgreSQL.
- OpenAPI middleware; OpenAPI mapping is enabled only in Development.
- ASP.NET Core rate limiting.
- Azure Identity and Azure Blob Storage SDKs.

### Infrastructure and development

- PostgreSQL 16 in Docker Compose.
- pgAdmin in Docker Compose.
- Docker Compose for local server, client, database, and administration services.
- Azure Static Web Apps GitHub Actions workflow for frontend deployment.
- Azure App Service publish configuration is present for the server.
- Azure Blob Storage is used for attachments.

## 3. High-level application architecture

The frontend and backend are separate projects that communicate over HTTP. The frontend is a static SPA in production and a Vite development server in local development. The backend exposes REST-style controller endpoints under `/api`.

```mermaid
flowchart TB
    subgraph Frontend["capstone2026.client"]
        R[Vue Router]
        V[Views]
        C[Components]
        S[Pinia Stores]
        M[TypeScript Models]
        R --> V
        V --> C
        V --> S
        C --> S
        S --> M
    end

    subgraph Backend["Capstone2026.Server"]
        CT[Controllers]
        ID[ASP.NET Core Identity]
        SV[Application Services]
        DB[AppDbContext]
        CT --> ID
        CT --> SV
        CT --> DB
    end

    S -->|VITE_API_URL or relative /api| CT
    DB --> PG[(PostgreSQL)]
    SV --> BL[(Azure Blob Storage)]
    SV --> ES[Gmail SMTP]
```

The backend is organized around controllers rather than a separate application or domain-service layer. `AppDbContext` is injected into controllers and handles persistence. `SprintSnapshotService` is a focused service for sprint metrics. `IFileStorage` isolates attachment bytes from controllers. `IEmailService` isolates password-reset email delivery.

## 4. Frontend architecture

### Entry point and application shell

- `src/main.ts` creates the Vue application, installs Pinia, Vue Router, and Vuetify, and mounts `App.vue`.
- `src/App.vue` renders the global header, router outlet, footer, and initiates a current-user request at startup.
- `src/assets/` contains global and feature-specific CSS.
- `vite.config.ts` defines the `@` alias and a `/api` proxy that targets the Docker Compose server hostname `server:8080`.

### Views

`src/views/` contains route-level pages:

- `Home.vue`
- `Login.vue`
- `Register.vue`
- `ForgotPassword.vue`
- `ResetPassword.vue`
- `Projects.vue`
- `ArchivedProjects.vue`
- `Board.vue`
- `Backlog.vue`
- `TaskDetails.vue`
- `ArchivedTasks.vue`
- `ProjectReports.vue`
- `SprintReport.vue`

### Components

`src/components/` contains shared and feature components, including:

- Application header and footer.
- Project navigation.
- Resource access error presentation.
- Sprint start and end dialogs.
- Task cards, task boards, task creation, and comments.

### Router

`src/routers/index.ts` uses HTML5 history and defines project, task, authentication, archive, and reporting routes.

Routes marked `requiresAuth` are guarded by `router.beforeEach`. The guard calls `fetchCurrentUser()` in the auth Pinia store. If no authenticated user is returned, the browser is redirected to login and the originally requested path is retained as a redirect query parameter.

The router is a navigation/UX guard, not a security boundary. The backend independently requires authentication and project membership.

### Pinia stores

- `src/stores/authStore.ts` manages login, registration, logout, current-user lookup, forgot-password, and reset-password requests.
- `src/stores/projectStore.ts` manages project collections and project CRUD/archive/restore operations.
- `src/stores/taskStore.ts` manages task collections and task operations, including comments.

Board, sprint, backlog ordering, report, and attachment operations are also called directly from views with `fetch` or `axios`; there is no monolithic API client or separate service directory for all HTTP calls.

### Models

`src/models/` contains TypeScript interfaces for the auth user, project, project board, sprint configuration, task, attachment, and comment payloads.

The frontend stores and views use the backend JSON shapes directly. There is no generated API client.

## 5. Backend architecture

### Important folders

- `Controllers/` contains HTTP endpoints.
- `Models/` contains EF Core and Identity entities.
- `DTOs/` contains selected request payload types.
- `Data/AppDbContext.cs` is the EF Core database context.
- `Services/` contains file storage, email, and sprint snapshot implementations.
- `Migrations/` contains EF Core migrations and the model snapshot.
- `Properties/` contains launch and publish configuration.
- `Program.cs` configures dependency injection and the HTTP pipeline.

### Controllers

- `AuthController` provides register, login, logout, current-user, forgot-password, and reset-password endpoints.
- `ProjectsController` provides project CRUD, archive/restore, membership reads, and backlog-order updates.
- `BoardsController` provides board/sprint creation, active-sprint end processing, board lists, and sprint snapshots.
- `TasksController` provides task CRUD-like operations, board movement, comments, archives, and attachments.
- `UsersController` provides a user listing for authenticated users.

### Services

- `AzureBlobFileStorage` is the active attachment implementation.
- `LocalFileStorage` exists but is not registered in `Program.cs`.
- `GmailEmailService` sends password-reset email through Gmail SMTP.
- `SprintSnapshotService` calculates and records sprint metrics.

## 6. How frontend requests reach the backend

Every frontend store derives an API base URL from `VITE_API_URL` and removes a trailing slash. Environment files provide:

- Development: `http://localhost:3000`
- Production: the deployed Azure App Service URL currently recorded in the repository

An empty `VITE_API_URL` would produce relative `/api` paths. In local Docker Compose, the Vite proxy can route `/api` requests to `server:8080`, while direct API URLs may also be used through `VITE_API_URL`.

```mermaid
sequenceDiagram
    participant UI as Vue View/Store
    participant HTTP as Browser Fetch/Axios
    participant API as ASP.NET Controller
    participant ID as Identity/EF
    participant DB as PostgreSQL

    UI->>HTTP: API request with credentials: include
    HTTP->>API: HTTP /api route
    API->>ID: Authenticate cookie and resolve user
    ID->>DB: Identity or application query
    DB-->>ID: Entity or data result
    ID-->>API: Result
    API-->>HTTP: 200/201/204 or 401/403/404/400
    HTTP-->>UI: JSON or error
```

Frontend API calls include `credentials: "include"` for cookie authentication. CORS is configured with the allowed local origins and a tracked Azure Static Web Apps origin. `FrontendUrl`, when configured, is added as an allowed origin.

The ASP.NET Core request pipeline is:

1. Routing.
2. CORS.
3. Authentication.
4. Rate limiting.
5. Authorization.
6. Controller dispatch.

In Development, OpenAPI is also mapped.

## 7. Authentication and authorization

### Authentication implementation

ASP.NET Core Identity uses `User : IdentityUser<int>` and `IdentityRole<int>`. `AppDbContext` inherits `IdentityDbContext`.

The Identity user table is mapped to a custom table named `User`, with:

- `IdentityUser.Id` mapped to `UserId`.
- `IdentityUser.UserName` mapped to `Username`.

The application uses secure Identity application cookies, not bearer tokens or JWTs.

Cookie settings include:

- HTTP-only cookies.
- `SameSite=None`.
- `Secure=Always`.
- 30-minute sliding expiration.
- 5 failed attempts before a 15-minute lockout.

On login redirects and access-denied redirects, the application cookie events return `401` and `403` instead of redirecting the browser.

Password policy requires at least eight characters and a digit. Uppercase, lowercase, and non-alphanumeric characters are not required.

### Authentication flow

```mermaid
sequenceDiagram
    participant B as Browser
    participant F as Vue Auth Store
    participant A as AuthController
    participant I as ASP.NET Identity

    B->>F: Submit credentials
    F->>A: POST /api/auth/login, credentials included
    A->>I: Find user and password sign-in
    I-->>A: Success or lockout/failure
    A-->>F: Identity cookie plus user JSON or error
    F-->>B: Update auth state

    B->>F: Navigate to protected route
    F->>A: GET /api/auth/me
    A-->>F: Current user or 401
```

Registration signs in the newly created user immediately. Email confirmation is disabled.

Password reset uses a one-hour Identity reset token. The forgot-password endpoint intentionally returns the same success response whether or not an account exists. Gmail SMTP sends an HTML reset link containing the user's email and reset token.

### Authorization

The projects, boards, tasks, and users controllers are decorated with `[Authorize]`, and logout/current-user endpoints also require authorization.

Project authorization is membership-based through `ProjectMember`:

- `ProjectMember` has a composite key of `UserId` and `ProjectId`.
- Creating a project assigns the creator the `Owner` role.
- Project list, read, update, archive, and restore operations require a matching membership record.
- Board operations require project membership.
- Task operations resolve the task's project through its backlog and require membership.
- Attachment operations require access to the owning task's project.

The `ProjectMember.Role` field exists and is returned for project members, but the controllers do not implement role-specific branching or authorization policies. `Owner` is used for the creator and `Member` is the model default, but further role enforcement cannot be confirmed from the source.

Users endpoint access requires authentication, but it does not restrict which authenticated user may list accounts.

### Rate limiting

- Login is limited to five requests per IP per minute.
- Attachment upload is limited to ten requests per user or IP per minute.
- A global fixed-window limiter allows 300 requests per partition per minute, partitioned by authenticated user ID or IP address.

## 8. Database architecture

### Database context

`AppDbContext` inherits the ASP.NET Identity context and exposes:

- `Projects`
- `ProjectMembers`
- `Backlogs`
- `Boards`
- `Tasks`
- `SprintSnapshots`
- Identity user, role, claim, login, and token sets inherited from the base context

The PostgreSQL provider is Npgsql. JSON data is mapped to PostgreSQL `jsonb`.

### Core relationships

```mermaid
erDiagram
    USER ||--o{ PROJECT_MEMBER : joins
    PROJECT ||--o{ PROJECT_MEMBER : has
    PROJECT ||--|| BACKLOG : owns
    PROJECT ||--o{ BOARD : has
    BACKLOG ||--o{ TASK : contains
    BOARD o{--o| TASK : displays
    USER ||--o{ TASK : creates
    BOARD ||--o{ SPRINT_SNAPSHOT : has

    USER {
        int UserId PK
        string Username
        string Email
    }
    PROJECT_MEMBER {
        int UserId PK,FK
        int ProjectId PK,FK
        string Role
    }
    PROJECT {
        int ProjectId PK
        string Name
        text Description
        bool IsArchived
        timestamp CreatedAt
    }
    BACKLOG {
        int BacklogId PK
        int ProjectId FK
    }
    BOARD {
        int BoardId PK
        int ProjectId FK
        string Name
        string Status
        date StartDate
        date EndDate
        text SprintGoal
        bool IsArchived
    }
    TASK {
        int TaskId PK
        int BacklogId FK
        int BoardId FK
        int CreatedById FK
        string Title
        text Description
        jsonb TaskDetails
        jsonb RevisionHistory
        jsonb Attachments
        jsonb Comments
        int BacklogOrder
        bool IsArchived
    }
    SPRINT_SNAPSHOT {
        int SprintSnapshotId PK
        int BoardId FK
        timestamp SnapshotDate
        int metrics
    }
```

Important delete behavior:

- Deleting a project cascades to its backlog, boards, and project memberships.
- Deleting a board sets task `BoardId` to null.
- Deleting a backlog cascades to its tasks.
- Deleting a user restricts deletion of tasks it created.

`ProjectMember` deletion is cascaded for both user and project.

### JSONB columns

The `Task` entity uses JSONB for:

- `TaskDetails`: status, task type, priority, and labels are flexible examples of stored fields.
- `RevisionHistory`: JSON array entries recording task updates.
- `Attachments`: JSON array containing attachment metadata.
- `Comments`: JSON array containing comment records.

Comments and revisions are stored on the task rather than in normalized comment/revision tables.

### Migrations

The repository contains EF Core migrations from initial creation through sprint-report metrics. Applying them is an explicit operation: `Program.cs` does not call `Database.Migrate()` during startup.

The migrations include evolution from issue terminology to task terminology, backlog/board changes, task backlog ordering, removal of task assignments, and sprint metric fields.

The production and development connection selection is:

- Development: `ConnectionStrings:DefaultConnection`.
- Non-Development: `ConnectionStrings:PostgresConnection`.

Optional PostgreSQL Entra authentication can be enabled with `PostgreSql:UseEntraAuthentication`; it uses `DefaultAzureCredential`.

No migration CI/CD step is implemented in the repository.

## 9. Attachment storage architecture

Task attachment metadata is persisted inside the task's JSONB `Attachments` property:

- Attachment ID.
- Original filename.
- Content type.
- File size.
- Storage key.
- Uploading user ID.
- Upload timestamp.

Attachment bytes are kept outside PostgreSQL behind `IFileStorage`.

```mermaid
sequenceDiagram
    participant B as Browser
    participant T as TasksController
    participant DB as PostgreSQL
    participant S as IFileStorage
    participant BL as Azure Blob Container

    B->>T: Multipart POST attachment
    T->>T: Validate size and project membership
    T->>S: SaveAsync stream, generated key
    S->>BL: Upload blob without overwrite
    BL-->>S: Success
    S-->>T: Success
    T->>DB: Add JSONB metadata and update task
    DB-->>T: Success
    T-->>B: 201 with metadata and download URL
```

Upload limits are:

- Maximum HTTP request size: 26 MB.
- Maximum file size: 25 MB.

The server sanitizes and limits the extension, creates a unique storage key beneath `tasks/{taskId}/`, and returns a download URL under `/api/tasks/{taskId}/attachments/{attachmentId}`.

On upload database failure, the controller attempts to delete the just-created blob. On download, the controller streams bytes through the storage implementation and supports range processing. On delete, the controller removes metadata from PostgreSQL before deleting the blob; blob deletion failure can leave orphaned storage, while database failure could leave the file referenced inconsistently.

`AzureBlobFileStorage` uses a configured service URI and container name with `DefaultAzureCredential`. It does not overwrite an existing blob.

`LocalFileStorage` implements safe local filesystem storage, but it is not the registered implementation and is not selectable through the current startup configuration alone.

Docker Compose declares an `attachment_storage` named volume, but no service mounts it. It therefore does not provide the current attachment persistence mechanism.

## 10. External services and Azure resources

### Identifiable Azure resources

The source identifies these hosted resources or deployment targets:

- Azure Static Web Apps for the frontend, with a hosted origin recorded in CORS and environment configuration.
- Azure App Service for the backend, with a Visual Studio Web Deploy publish profile and a Central US site URL recorded in the repository.
- Azure Blob Storage, referenced through a service URI and container name supplied by configuration.
- Azure PostgreSQL Entra authentication support is implemented through `DefaultAzureCredential`, although the code does not provide a resource name or provisioning configuration.

The repository does not include Azure infrastructure-as-code for creating or configuring these resources.

The Azure Static Web Apps workflow:

- Runs for pushes and pull requests targeting `main`.
- Builds `capstone2026.client`.
- Uses `dist` as the output directory.
- Uses an empty `api_location`.
- Closes preview deployments when pull requests close.

This workflow deploys the frontend only. There is no tracked workflow in the repository that deploys the ASP.NET Core API, applies PostgreSQL migrations, or creates/configures Azure database and blob resources.

The backend publish profile identifies an Azure App Service resource group and site, but secrets and credentials are not stored in this document.

### Other external services

- Gmail SMTP on port 587 with SSL is used for password-reset email.
- PostgreSQL is externalized through connection configuration.

The repository does not verify managed identities, role assignments, database provisioning, backup policy, DNS, or TLS certificate configuration for production.

## 11. Docker Compose configuration

The Compose file defines:

- `server`: builds the ASP.NET Core Dockerfile and publishes container port 8080 on host port 5000.
- `client`: builds the Vue Dockerfile and publishes Vite port 5173 on host port 3000.
- `postgres_db`: PostgreSQL 16 with a persistent `pgdata` volume.
- `pgadmin`: pgAdmin on host port 5050.

Compose passes database, Azure Blob, and Gmail settings to the server through environment variables.

```mermaid
flowchart LR
    H3000[Host :3000] --> C[Vue client :5173]
    C -->|VITE API URL or /api proxy| S[ASP.NET API :8080]
    H5000[Host :5000] --> S
    S --> PG[(postgres_db :5432)]
    P[Host :5050] --> PA[pgAdmin :80]
    PA --> PG
    PG --- V[(pgdata)]
```

Important implementation details:

- PostgreSQL is named `postgres_db` on the Compose network.
- The server depends on PostgreSQL, but PostgreSQL has no Compose health check.
- The client depends on the server, but readiness is not health-checked.
- The frontend Dockerfile uses Node 20, while `package.json` declares Node 22.18 or 24.12+.
- The Compose file contains local development database and administration defaults. These should be isolated to development and replaced for shared or production use.

## 12. Important design decisions and component interactions

### Cookie-based identity

Authentication state is stored in an HTTP-only ASP.NET Identity cookie. This requires HTTPS-compatible cookie settings and correctly aligned CORS origins when frontend and API are separate origins. It avoids a frontend-held bearer token.

### Membership-based authorization

The application isolates project data using `ProjectMember` rather than role claims. Most project, board, and task authorization is implemented through membership queries in controllers.

### Projects own a single backlog and optional boards

Project creation creates:

- A backlog.
- A default board.
- An owner membership row.

Tasks always belong to a backlog and may belong to a board. Moving a task can move it to the default board or an active sprint board. Completed sprint tasks are archived and remain associated with the finished sprint.

### JSONB for changeable task data

Task details, revisions, comments, and attachment metadata are stored as JSONB on the task. This keeps flexible task metadata and small task-owned collections in one entity, rather than defining separate tables or ORM entities for each.

### Sprint snapshot reporting

The snapshot service records task counts and status counts for an active sprint. Board fields hold current sprint metrics and scope-change counters, while `SprintSnapshot` rows provide historical metric records.

Task status changes and board movements trigger snapshot recalculation. Ending a sprint:

1. Records a final snapshot.
2. Archives completed tasks.
3. Moves unfinished tasks to the project default board.
4. Marks the sprint completed.
5. Records the report time.

### File metadata and bytes are split

PostgreSQL stores attachment metadata and ownership. Blob storage stores attachment bytes. Downloads pass through the API, which authorizes membership before opening a blob stream.

### No automated application tests found

No application test project or test file was found in the repository. Frontend `package.json` also contains no test script. This document therefore does not assert test coverage or a test command that is not provided by the source.

## 13. Items that could not be verified

- Azure infrastructure provisioning details.
- Azure managed identity setup and role assignments.
- Azure PostgreSQL resource details and backup configuration.
- Production database migration automation.
- API deployment automation.
- DNS and TLS certificate configuration.
- Blob container lifecycle, retention, and disaster recovery.
- Role-based behavior beyond the stored `ProjectMember.Role` field.
- CI/CD test jobs or application test suites.
- Whether the local Docker Compose configuration currently builds successfully.

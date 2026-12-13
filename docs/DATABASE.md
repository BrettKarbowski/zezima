# Zezima Database

## Technology

- **Database:** PostgreSQL, exposed through Entity Framework Core and Npgsql.
- **EF Core/provider versions:** the project references `Microsoft.EntityFrameworkCore` and `Microsoft.EntityFrameworkCore.Relational` packages at `10.0.12`, and `Npgsql.EntityFrameworkCore.PostgreSQL` at `10.0.3`.
- **Application framework:** `net10.0`.
- **Local PostgreSQL image:** `postgres:16-alpine`, as declared in Docker Compose.
- **Identity:** ASP.NET Core Identity using integer keys, provided by `Microsoft.AspNetCore.Identity.EntityFrameworkCore`.

The exact PostgreSQL server version for a non-Docker or production database cannot be established from the repository. The Docker Compose image establishes PostgreSQL 16 only for local Compose deployments. The repository also pins `dotnet-ef` to 11.0.0 in `dotnet-tools.json`; the EF Core packages are 10.0.12, so tool compatibility should be verified before creating or applying migrations.

## Database overview

The system of record is a PostgreSQL database managed through `AppDbContext`. The application model has projects, project membership, project backlogs, boards/sprints, tasks, and sprint metrics snapshots. Authentication and authorization tables are supplied by ASP.NET Core Identity.

Task attachment file bytes are not stored in PostgreSQL. The database stores attachment metadata in a JSONB column; the configured file-storage implementation is responsible for the bytes.

`AttachmentMetadata` is a plain C# model used for JSON serialization and deserialization. It is **not** a mapped database entity and therefore does not create a table.

## Application tables

| Table | Purpose | Primary key |
|---|---|---|
| `User` | Identity users. EF renames Identity's `Id` property to `UserId` and `UserName` to `Username`. | `UserId` |
| `Projects` | Projects with name, optional description, creation timestamp, and archive state. | `ProjectId` |
| `ProjectMembers` | Join entity between users and projects, also carrying a member role. | Composite (`UserId`, `ProjectId`) |
| `Backlogs` | One backlog per project. | `BacklogId` |
| `Boards` | Project boards/sprints, including sprint dates, status, goal, archive state, and calculated report metrics. | `BoardId` |
| `Tasks` | Backlog/sprint tasks with title, description, creator, archive state, ordering, timestamps, and JSONB data. | `TaskId` |
| `SprintSnapshots` | Point-in-time task-count metrics for a board/sprint. | `SprintSnapshotId` |

The inherited ASP.NET Identity tables are also present:

- `AspNetRoles`
- `AspNetRoleClaims`
- `AspNetUserClaims`
- `AspNetUserLogins`
- `AspNetUserRoles`
- `AspNetUserTokens`

The EF model does not define an independent comments table or task-revision table. These are embedded JSON arrays in `Tasks`.

## Entity relationships

```mermaid
erDiagram
    USER ||--o{ PROJECT_MEMBER : joins
    PROJECT ||--o{ PROJECT_MEMBER : has
    PROJECT ||--|| BACKLOG : owns
    PROJECT ||--o{ BOARD : has
    BACKLOG ||--o{ TASK : contains
    BOARD o|--o{ TASK : displays
    USER ||--o{ TASK : creates
    BOARD ||--o{ SPRINT_SNAPSHOT : has

    USER {
        int UserId PK
        varchar Username
        varchar Email
    }
    PROJECT_MEMBER {
        int UserId PK,FK
        int ProjectId PK,FK
        varchar Role
    }
    PROJECT {
        int ProjectId PK
        varchar Name
        text Description
        timestamp CreatedAt
        bool IsArchived
    }
    BACKLOG {
        int BacklogId PK
        int ProjectId FK
    }
    BOARD {
        int BoardId PK
        int ProjectId FK
        varchar Name
        varchar Status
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
        varchar Title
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

### Relationships and delete behavior

- **User to ProjectMember:** one-to-many; deleting a user cascades its project memberships.
- **Project to ProjectMember:** one-to-many; deleting a project cascades its project memberships.
- **User/Project many-to-many:** implemented by `ProjectMembers`, whose composite primary key prevents one user membership per project more than once.
- **Project to Backlog:** one-to-one. `Backlogs.ProjectId` is both a foreign key and a unique index.
- **Project to Board:** one-to-many. Deleting a project cascades to boards.
- **Backlog to Task:** one-to-many. Deleting a backlog cascades to tasks.
- **Board to Task:** one-to-many where a task may belong to no board. Deleting a board sets `Tasks.BoardId` to `NULL`.
- **User to Task:** one-to-many for the task creator. Deleting a user is restricted when it is referenced as `Tasks.CreatedById`.
- **Board to SprintSnapshot:** one-to-many. Deleting a board cascades to snapshots.
- **Role and user many-to-many:** ASP.NET Identity implements this through `AspNetUserRoles`.

## Important columns and constraints

### `Projects`

- `ProjectId`: generated integer primary key.
- `Name`: required, maximum 200 characters.
- `Description`: nullable `text`.
- `CreatedAt`: PostgreSQL `timestamp with time zone`, default `CURRENT_TIMESTAMP`.
- `IsArchived`: required boolean, default `false`.

### `ProjectMembers`

- Composite key (`UserId`, `ProjectId`).
- `Role`: required, maximum 50 characters.
- Both foreign keys use cascading delete.

### `Backlogs`

- `BacklogId`: generated integer primary key.
- `ProjectId`: required foreign key to `Projects.ProjectId`; unique index.

### `Boards`

- `BoardId`: generated integer primary key.
- `Name`: required, maximum 200 characters.
- `Status`: nullable, maximum 50 characters.
- `StartDate` and `EndDate`: PostgreSQL `date`.
- `SprintGoal`: nullable `text`.
- `IsArchived`: required boolean, default `false`.
- The sprint-report metric columns are integer counts plus a `numeric` `CompletionRate` and nullable `timestamp with time zone` `ReportGeneratedAt`.
- `ProjectId` has a non-unique foreign-key index and cascading delete.

### `Tasks`

- `TaskId`: generated integer primary key.
- `Title`: required, maximum 200 characters.
- `Description`: required `text`.
- `BacklogId`: required foreign key; cascade delete.
- `BoardId`: nullable foreign key; setting a board to delete cascades by setting this field to `NULL`.
- `CreatedById`: required foreign key; delete restricted.
- `CreatedAt` and `LastUpdatedAt`: PostgreSQL `timestamp with time zone`, default `CURRENT_TIMESTAMP`.
- `IsArchived`: required boolean, default `false`.
- `BacklogOrder`: integer with migration default `0`.
- Foreign-key indexes exist for `BacklogId`, `BoardId`, and `CreatedById`.

### `SprintSnapshots`

- `SprintSnapshotId`: generated integer primary key.
- `BoardId`: required foreign key to `Boards.BoardId`, cascade delete.
- `SnapshotDate`: required `timestamp with time zone`.
- Count fields are non-null integers for the snapshot totals and status buckets.
- `IX_SprintSnapshots_BoardId` is created.

## JSONB fields

All task JSONB properties are nullable.

### `Tasks.TaskDetails`

Stored as PostgreSQL `jsonb`. It is flexible rather than constrained by a database JSON schema. The creation endpoint initializes:

```json
{
  "status": "toDo",
  "taskType": "task"
}
```

Application code and comments also refer to fields such as `status`, `taskType`, `priority`, and `labels`. The repository does not enforce a fixed list or JSON shape for this column. Status reads are based on the `status` string property.

### `Tasks.RevisionHistory`

Stored as a JSON array when present. Update code appends entries shaped like:

```json
{
  "modifiedById": 0,
  "modifiedAt": "2026-01-01T00:00:00Z",
  "action": "updated",
  "fields": ["title", "description", "boardId", "taskDetails"]
}
```

The shown numeric and timestamp values are illustrative. The database does not validate an entry schema.

### `Tasks.Comments`

Stored as a JSON array when present. Comment creation appends entries with:

- `commentId`: UUID string
- `userId`: integer user ID
- `username`: string
- `content`: string
- `parentCommentId`: optional parent comment ID
- `createdAt`: timestamp
- `updatedAt`: nullable timestamp

Comments are task-owned and the previous normalized `Comments` table has been removed from the current model.

### `Tasks.Attachments`

Stored as a JSON array of attachment metadata. With the configured JSON defaults, entries use camelCase properties:

- `id`: UUID
- `fileName`: original file name
- `contentType`: MIME type
- `size`: byte count
- `storageKey`: storage-location key
- `uploadedById`: integer user ID
- `uploadedAt`: upload timestamp

The database stores metadata only; binary file content is outside PostgreSQL.

## Important indexes and Identity constraints

Confirmed application indexes include:

- `ProjectMembers`: composite primary key (`UserId`, `ProjectId`) and `IX_ProjectMembers_ProjectId`.
- `Backlogs`: unique `IX_Backlogs_ProjectId`.
- `Boards`: `IX_Boards_ProjectId`.
- `Tasks`: `IX_Tasks_BacklogId`, `IX_Tasks_BoardId`, and `IX_Tasks_CreatedById`.
- `SprintSnapshots`: `IX_SprintSnapshots_BoardId`.

ASP.NET Identity also creates its standard role/claim/login/token indexes and foreign keys. Important named constraints visible in the EF model include:

- Unique `UserNameIndex` on the identity user's normalized username.
- `EmailIndex` on normalized email.
- Unique `RoleNameIndex` on normalized role name.
- Composite primary keys for `AspNetUserRoles` and `AspNetUserLogins`.
- Composite primary key for `AspNetUserTokens`.

The repository does not add application-defined database check constraints or JSON-schema constraints.

## Migrations

Migrations are standard EF Core migrations under `Capstone2026.Server/Migrations/`, with `AppDbContextModelSnapshot.cs` containing the current model snapshot.

Tracked migrations, in chronological order:

1. `20260921051507_InitialCreate`
2. `20260922214713_AddBacklogsOptionalBoardsAndArchiving`
3. `20260926060449_RenameIssuesToTasksAndAddTitle`
4. `20260927235557_RenameBacklogToBacklogs`
5. `20261017203628_AddSprintGoalToBoard`
6. `20261017214537_UseDateForSprintDates`
7. `20261105150736_AddTaskBacklogOrder`
8. `20261108212353_RemoveTaskAssignments`
9. `20261130074055_AddSprintReportMetrics`

Migration history includes removal of a normalized comments table and task-assignment table, evolution from `Issues` to `Tasks`, and the move to a project-owned backlog model. These are historical changes; they are not separate current application tables.

The API does **not** call `Database.Migrate()` or `EnsureCreated()` during startup. Database schema changes must be applied explicitly.

### Create a migration

From the repository root:

```powershell
dotnet tool restore
dotnet ef migrations add <MigrationName> --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

Use a descriptive migration name. Review the generated migration and snapshot before committing it.

### Apply migrations

Configure the connection string for the active environment, then run:

```powershell
dotnet ef database update --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

To target a specific migration:

```powershell
dotnet ef database update <MigrationName> --project .\Capstone2026.Server\Capstone2026.Server.csproj --startup-project .\Capstone2026.Server\Capstone2026.Server.csproj
```

Migration application is not automated by the checked-in GitHub workflow. For production, apply migrations as a controlled deployment step with an authenticated database administrator or deployment identity.

## Local development setup

The repository provides Docker Compose services for the API, Vue client, PostgreSQL, and pgAdmin.

From the repository root:

```powershell
docker compose up --build
```

The Compose PostgreSQL service:

- Uses the PostgreSQL 16 Alpine image.
- Uses a named `pgdata` volume for persistent database files.
- Is reachable to the API on the Compose network under the database service name.
- Maps PostgreSQL to host port `5432`.
- Is not configured with a Compose health check.

The server service uses the Development connection key. Compose supplies it as an environment variable. The Docker Compose file and public repository documentation contain local-only database defaults; credentials should not be reused outside isolated development and are not reproduced here.

For a host-based development API with a separate PostgreSQL installation:

1. Set `ConnectionStrings:DefaultConnection` through user secrets or environment variables.
2. Select Development by setting `ASPNETCORE_ENVIRONMENT=Development`.
3. Ensure the configured PostgreSQL database exists and is reachable.
4. Restore the .NET EF tool and apply the migrations with `dotnet ef database update`.

The API itself does not wait for PostgreSQL or retry startup. If Compose is started while PostgreSQL is still initializing, restart the API after the database is ready.

## Production database overview

In a non-Development environment, the API selects `ConnectionStrings:PostgresConnection`. The production database is therefore externalized and must be provisioned separately from the repository. No production PostgreSQL host, provider, database name, backup policy, or server version is established by the checked-in code.

The API can use Npgsql with optional PostgreSQL Entra authentication:

- `PostgreSql:UseEntraAuthentication=true` enables Entra authentication.
- `DefaultAzureCredential` supplies the credential.
- The repository does not show a database resource ID, managed-identity role assignment, or Azure PostgreSQL provisioning template.

The repository's checked-in GitHub workflow deploys the frontend only. It does not:

- Create or update the Azure PostgreSQL database.
- Apply EF Core migrations.
- Configure database credentials or managed identities.
- Configure backups or restore testing.
- Configure network, DNS, firewall, or TLS rules.

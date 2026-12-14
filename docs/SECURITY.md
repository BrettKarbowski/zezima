# Zezima Security

This document describes the security controls that are implemented in the checked-in Zezima code. It does not assert that the production deployment is configured securely: hosting, Azure resources, database provisioning, DNS, TLS certificates, managed identities, and secret stores require separate verification.

## 1. Security overview

Zezima uses ASP.NET Core Identity for account registration, sign-in, sign-out, and password reset. Authentication is implemented with the ASP.NET Core application cookie. Project and task authorization is enforced in application controllers by querying project membership in PostgreSQL.

The implemented security-sensitive surfaces are:

- Identity-based username/password authentication.
- Project membership checks for project, board, task, comment, backlog, and attachment operations.
- HttpOnly, secure, cross-site application cookies.
- Explicit CORS allow-listing for the Vue frontend.
- Global, login, and attachment-upload rate limits.
- Identity account lockout after repeated failed sign-ins.
- One-hour data-protection password-reset tokens delivered through Gmail SMTP.
- Azure Blob Storage for attachment bytes and PostgreSQL JSONB for attachment metadata.
- Server-side upload size limits, server-generated storage keys, and project membership checks.
- GitHub Actions deployment of the frontend through Azure Static Web Apps.

## 2. Authentication implementation

### ASP.NET Core Identity

The backend registers `Identity<User, IdentityRole<int>>` with the EF Core stores and default Identity token providers. Identity configuration includes:

- Account confirmation is not required.
- Email addresses must be unique.
- Passwords require at least eight characters and a digit.
- Uppercase, lowercase, and non-alphanumeric characters are not required.

Password hashing is provided by ASP.NET Core Identity; the application does not implement or store a custom password hash. Identity password hashes are stored in the database through the Identity schema.

The relevant implementation is in `Capstone2026.Server/Program.cs`.

### Registration

`POST /api/auth/register` creates a user with the supplied username and email, validates the password through `UserManager.CreateAsync`, and signs the user in after successful creation. On failure, the endpoint returns Identity validation errors. Registration does not require email confirmation.

### Login

`POST /api/auth/login` finds the user by username and calls `SignInManager.PasswordSignInAsync` with:

- Non-persistent cookie sign-in.
- Lockout enabled on failure.

Successful login returns basic user identity fields. Invalid credentials return a generic username/password response. A locked account returns HTTP 429 with a fixed 15-minute retry message.

### Current user and logout

`GET /api/auth/me` and `POST /api/auth/logout` require `[Authorize]`. The current-user endpoint resolves the Identity user and returns basic account fields. Logout invokes `SignOutAsync`.

The logout endpoint is cookie-based and does not use a separately stored bearer token or refresh token.

## 3. Authorization and project access control

Controllers for projects, boards, tasks, and users use `[Authorize]`. Authentication middleware is installed, and unauthorized redirects are converted to HTTP 401 responses.

Project access is not based only on `[Authorize]`. The application also checks rows in `ProjectMembers`:

- Creating a project assigns the authenticated creator the `Owner` project-member role.
- Project reads, updates, archive, restore, backlog ordering, and project task operations require a matching `ProjectId` and `UserId`.
- Board reads and mutations require project membership.
- Sprint and snapshot operations require project membership and additionally verify that a board belongs to the requested project.
- Task reads and mutations resolve the task's project through its backlog and verify project membership.
- Comments, attachment upload, attachment download, and attachment deletion use the task's project membership check.

The project-member `Role` value is stored, but the checked-in controller code generally treats all project members alike. It does not implement role-based authorization policies or verify that only the `Owner` role may perform privileged project operations. This is a limitation, not a claim that role checks exist.

User-list access is limited to authenticated users; `[Authorize]` is the only control currently applied to `GET /api/users`.

The membership implementation is in `ProjectsController`, `BoardsController`, `TasksController`, and `UsersController` under `Capstone2026.Server/Controllers`.

## 4. Password and account protection

Implemented controls include:

- Identity password hashing.
- Minimum eight-character password length.
- Minimum one-digit password requirement.
- Unique email addresses.
- Account lockout for five failed sign-ins over a 15-minute lockout period.
- Lockout enabled for new users.
- One-hour reset-token lifetime.
- Generic password-reset request responses that do not reveal whether an email address is registered.
- Reset-token validation through `UserManager.ResetPasswordAsync`.
- Password-rule errors can be returned to the caller, while token-validation details are intentionally not returned.

The forgot-password endpoint generates an Identity reset token, constructs a frontend reset URL, and sends it by email. Reset-token and email values are not normally written to application logs or responses. The reset email is HTML-encoded before inclusion in the HTML message.

No account self-registration confirmation is implemented. No password history, breached-password check, two-factor authentication, or password age policy is implemented.

## 5. Rate limiting and account lockout

The API installs a global fixed-window limiter and named policies:

- **Global:** 300 requests per minute, partitioned by authenticated user ID or remote IP.
- **Login:** 5 requests per minute, partitioned by remote IP.
- **Attachment upload:** 10 requests per minute, partitioned by authenticated user ID or remote IP.

All limiters use a zero queue length and return HTTP 429 when a permit is unavailable. The global limiter applies to all requests. Login is additionally decorated with the login policy, and attachment uploads are decorated with the upload policy.

Identity also enables lockout after five failed password attempts, with a 15-minute default lockout window.

No separate rate limits are implemented for forgot-password or reset-password endpoints. The limits are in-process fixed-window limiters; this repository does not verify distributed limiter behavior across multiple API instances.

## 6. Cookie and session security

The application cookie is configured with:

- `HttpOnly`.
- `SecurePolicy.Always`.
- `SameSite=None`.
- 30-minute expiration.
- Sliding expiration.

Authentication is cookie-based and frontend authentication calls use `credentials: "include"`.

Cookie redirects are changed to API status responses:

- Unauthenticated requests return HTTP 401.
- Authorization failures return HTTP 403.

The cookie configuration relies on HTTPS in deployed environments because it is always marked secure. This repository does not verify that production hosting terminates TLS correctly or that its reverse proxy forwards HTTPS correctly.

No antiforgery/CSRF token middleware or `[ValidateAntiForgeryToken]` controls are implemented in the checked-in API. The current protection therefore depends on the cookie/SameSite/CORS configuration and the origins allowed by CORS.

## 7. CORS and frontend/backend communication

The Vue frontend communicates with the API using `VITE_API_URL` when configured, or same-origin API paths when it is not. Frontend authentication uses credentialed fetch requests.

The backend CORS policy:

- Allows the checked-in local frontend origins used for development.
- Allows the checked-in deployed Azure Static Web Apps frontend origin.
- Adds `FrontendUrl` if it is configured and is not already included.
- Allows any header and method.
- Allows credentials.

The CORS policy is named `VueClient` and is applied before authentication and authorization.

This is origin allow-listing, not a claim that every origin or deployment is secure. The allowed origins and `FrontendUrl` should be reviewed for the actual deployed frontend. Vite's development proxy targets the Compose API service when the frontend uses same-origin paths in development.

No HSTS middleware, HTTPS redirection middleware, forwarded-header configuration, or global exception handler is implemented in `Program.cs`. These are not verified.

## 8. File upload and attachment security

Attachment uploads require authentication and task project membership.

Implemented controls include:

- HTTP request size limit of 26 MB.
- Application-level maximum size of 25 MB.
- Empty-file rejection.
- Server-generated GUID-based blob storage keys.
- Server-side `Path.GetFileName` handling for the original filename.
- Server-generated or safely defaulted attachment content type metadata.
- Extension handling that removes an extension when it is longer than 20 characters or contains disallowed characters.
- `overwrite: false` for Azure Blob uploads.
- Blob deletion and orphan cleanup when database metadata creation fails.
- Range-enabled downloads.
- Download and delete access checks for the task's project membership.

Attachment bytes are stored in Azure Blob Storage under the configured container. Metadata, including the original filename, content type, size, storage key, uploader, and upload time, is stored as JSONB in PostgreSQL.

The Azure Blob implementation uses `DefaultAzureCredential` and therefore relies on the hosting environment or developer credential chain to authenticate to Azure. It does not check or configure blob-container public access in application code.

Known upload limitations:

- The uploaded bytes are not inspected for malware or validated against an allow-list of MIME types or file signatures.
- The client-supplied content type is retained when present; it is not used as proof of file type.
- Filename length and path handling are not the same as complete filename or archive validation.
- The API does not restrict executable or script content at the byte level.
- Azure Blob container access policy and public/private configuration are not verified by this repository.
- The delete operation updates database metadata before deleting the blob; a blob-storage failure can leave orphaned or inconsistent state.

## 9. Secret and configuration management

The server reads configuration for:

- Database connection strings.
- PostgreSQL Entra authentication enablement.
- Azure Blob service URI and container name.
- Gmail SMTP address and app password.
- Frontend URL.

Development uses `ConnectionStrings:DefaultConnection`; non-development environments use `ConnectionStrings:PostgresConnection`.

The ASP.NET Core project declares a user-secrets ID and can use local user secrets. It also reads environment variables and standard configuration sources. Azure database and Blob authentication can use `DefaultAzureCredential` when enabled or selected by the Azure SDK.

Gmail SMTP uses TLS on port 587. Sender credentials and reset URL construction are handled through the configuration system. The sender name and the local reset-link fallback origin have defaults, but sensitive values are not checked into `appsettings.json`.

The repository ignores environment files and is not a record of deployment secret values. Compose uses environment-variable substitution for Azure and Gmail settings.

Known configuration limitations:

- Compose contains development-only database and administration credentials and ports; it must not be reused as production configuration.
- The `.env` file, if present locally, may contain environment values and is ignored by Git, but it is not a substitute for a production secret store.
- The ASP.NET Core publish profile location is present, but the repository does not verify publish-profile secret handling or deployment credentials.
- No secret rotation policy or secret scanning configuration is verified.

## 10. Production security considerations

The implementation has some production-oriented switches and controls:

- Non-development environments select `PostgresConnection`.
- PostgreSQL Entra authentication is optional and uses `DefaultAzureCredential`.
- Azure Blob Storage uses `DefaultAzureCredential`.
- Secure, HttpOnly cookies are always enabled.
- Password-reset tokens expire after one hour.
- SMTP uses SSL.

The following production controls are not implemented or verified by the checked-in code:

- Production database, backup, encryption-at-rest, and network isolation.
- Production managed identity assignment and Azure RBAC.
- Blob container access policy and public-access blocking.
- TLS certificate issuance and reverse-proxy forwarding.
- HSTS and HTTPS redirection.
- Forwarded remote-IP configuration for accurate rate-limiter partitioning.
- Distributed rate limiting.
- Centralized logging, audit trails, intrusion monitoring, or alerting.
- Secret rotation and secret expiration.
- Database migration execution in an automated deployment pipeline.
- Production `.NET` error handling or exception redaction policy.

The GitHub Actions workflow deploys the `capstone2026.client` frontend to Azure Static Web Apps. Its `api_location` is empty, so the workflow does not deploy the ASP.NET Core API, PostgreSQL, or Blob Storage. Backend hosting and configuration are outside the checked-in workflow.

The workflow uses an Azure Static Web Apps deployment secret and the standard GitHub Actions token supplied for repository integrations. Secret values are not defined in the workflow. Repository administrators must control access to workflow secrets and confirm that least-privilege repository and environment settings are in use.

## 11. Known limitations and recommended future improvements

### Verified limitations

- No email confirmation; registration can create a usable account immediately.
- No role/permission enforcement beyond project membership; stored project-member roles are not enforced.
- No MFA or recovery-code implementation.
- No password history or breached-password policy.
- Password policy is relatively basic and does not require mixed case or symbols.
- Forgot-password and reset-password endpoints do not have separate named rate-limit policies.
- No CSRF/antiforgery middleware for the cookie-authenticated API.
- No HSTS, HTTPS redirection, or forwarded-header configuration in application code.
- No global exception handler or explicit production error-handling policy.
- No upload MIME/signature or malware scanning.
- Blob public-access configuration is not enforced or verified.
- Database and blob storage delete operations can leave inconsistent state or orphaned files.
- Global and named rate limits are process-local and unverified for scaled deployments.
- The workflow does not deploy or verify the backend or infrastructure.
- No automated security tests or dependency-vulnerability workflow is checked in.

### Recommended improvements

1. Add email confirmation and, if appropriate for the product, MFA.
2. Define and enforce project roles with explicit authorization policies.
3. Strengthen password requirements and consider breached-password checks.
4. Add separate stricter rate limits for forgot-password and reset-password endpoints.
5. Add antiforgery controls or verify a documented CSRF mitigation if the API remains cookie-authenticated.
6. Configure HSTS and HTTPS redirection for production, plus forwarded-header handling appropriate to the reverse proxy.
7. Add a production exception-handling policy that avoids leaking internal details.
8. Validate attachment MIME types and file signatures, scan for malware, and enforce a file-extension allow-list if the expected attachment types are known.
9. Configure private Azure Blob access and signed or server-mediated downloads where appropriate.
10. Improve transactional or compensating cleanup for attachment metadata and blob objects.
11. Use distributed rate limiting for horizontally scaled production deployments.
12. Externalize all production secrets to a managed secret store and document rotation.
13. Add backend and infrastructure deployment verification, including TLS, database connectivity, identity/RBAC, and blob access.
14. Add security-focused tests covering authentication, lockout, project membership, cross-project task access, cookie behavior, CORS, uploads, reset tokens, and rate limits.
15. Add dependency and workflow secret scanning with appropriate CI gates.

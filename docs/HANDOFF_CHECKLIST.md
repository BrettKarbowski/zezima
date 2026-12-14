# Zezima Client Handoff Checklist

## Project and Release Information

| Field | Information |
|---|---|
| Project name | |
| Development team | |
| Client representative | |
| Release version | |
| Release date | |
| Repository URL | |
| Release tag URL | |
| Deployed application URL | |

## 1. Application Delivery

- [ ] Confirm that the deliverables covered by this handoff match the approved project scope.
- [ ] Provide the complete release package or confirm its source in the release repository.
- [ ] Verify that the application builds successfully from the documented source.
- [ ] Verify that the released application starts and operates successfully in the production environment.
- [ ] Provide release notes describing included features, fixes, configuration changes, and known limitations.
- [ ] Confirm that the deployment configuration matches the intended environment.
- [ ] Confirm that the handoff inventory includes all executable components, configuration assets, and source dependencies.
- [ ] Record any exclusions or items outside the delivered scope.

## 2. Frontend and Backend Deployment

- [ ] Verify that the frontend deployment is accessible at the production URL.
- [ ] Verify that the backend API is deployed and reachable by the frontend.
- [ ] Confirm HTTPS, DNS, routing, and public or private network requirements.
- [ ] Confirm environment variables and runtime configuration are set in the deployment environment.
- [ ] Verify frontend and backend environment separation where applicable.
- [ ] Verify application startup, restart, health-check, and rollback procedures.
- [ ] Confirm deployment logs are available to authorized operational personnel.
- [ ] Verify that the frontend and backend use compatible release versions.
- [ ] Confirm that production dependencies are available and pinned or otherwise controlled.

## 3. Database and Attachment Storage

- [ ] Confirm that the production database is provisioned and reachable by the application.
- [ ] Verify schema migrations and seed data for the released version.
- [ ] Confirm database credentials and connection settings are stored securely.
- [ ] Verify database backup configuration, schedule, and retention period.
- [ ] Confirm that a documented database restore procedure has been tested.
- [ ] Verify attachment storage configuration and production capacity.
- [ ] Confirm attachment permissions, access controls, and retention requirements.
- [ ] Verify that attachments are included in the applicable backup or disaster-recovery procedure.
- [ ] Confirm that sensitive or personal data is handled according to the approved data requirements.

## 4. Installation and Operation Instructions

- [ ] Provide local development setup instructions.
- [ ] Provide production deployment and configuration instructions.
- [ ] Provide application startup, shutdown, restart, and upgrade instructions.
- [ ] Provide monitoring, health-check, and log-location instructions.
- [ ] Provide backup and restoration instructions.
- [ ] Provide troubleshooting procedures for known operational issues.
- [ ] Identify required infrastructure, software, ports, and service dependencies.
- [ ] Identify operational contacts and escalation procedures.
- [ ] Provide a list of routine maintenance activities and recommended schedules.

## 5. README and Supporting Documentation

- [ ] Review the project README for current setup and usage instructions.
- [ ] Confirm that architecture documentation reflects the delivered release.
- [ ] Confirm that database documentation reflects the deployed schema and configuration.
- [ ] Confirm that deployment documentation reflects the production process.
- [ ] Confirm that security documentation reflects credential and access-control practices.
- [ ] Confirm that the developer guide reflects current setup and contribution procedures.
- [ ] Confirm that the user guide reflects available application functions.
- [ ] Confirm that troubleshooting documentation reflects known issues and supported recovery steps.
- [ ] Confirm that documentation location and ownership are communicated to the client.

## 6. Security and Credential Handling

- [ ] Verify that no credentials, secrets, private keys, or production tokens are committed to the repository.
- [ ] Confirm that production credentials are owned or controlled through approved client-managed systems.
- [ ] Verify least-privilege access for application, database, storage, and deployment accounts.
- [ ] Confirm that credential rotation and recovery procedures are documented.
- [ ] Verify that secrets are removed from logs, sample configuration, and documentation.
- [ ] Confirm secure handling of environment variables and deployment configuration.
- [ ] Verify authentication, authorization, session, and administrative access controls.
- [ ] Confirm applicable HTTPS and transport-security settings.
- [ ] Confirm dependency and vulnerability review requirements for the release.
- [ ] Identify any open security findings and document their risk and remediation plan.

## 7. Repository and Release Tag

- [ ] Confirm that the repository URL and access permissions are correct.
- [ ] Confirm that the delivered source is from the intended branch or commit.
- [ ] Confirm that the release tag is created from the approved release commit.
- [ ] Verify that the release tag URL is correct and accessible to authorized parties.
- [ ] Confirm that branch protection and required review settings remain appropriate.
- [ ] Provide release artifacts or identify their secure location.
- [ ] Confirm that release notes and version identifiers are consistent across the repository.
- [ ] Identify repository administrators and transfer or confirm ownership where applicable.

## 8. Application Demonstration and Knowledge Transfer

- [ ] Schedule a demonstration for the client representative and relevant users.
- [ ] Demonstrate core application workflows and critical success scenarios.
- [ ] Demonstrate administrative, configuration, and operational functions where applicable.
- [ ] Demonstrate where logs, backups, monitoring, and recovery procedures are managed.
- [ ] Provide user-role and permissions guidance.
- [ ] Conduct an interactive knowledge-transfer session for the development team and client team.
- [ ] Record the training date, participants, and materials provided.
- [ ] Confirm that client questions and follow-up items have been recorded.
- [ ] Provide or confirm access to ongoing product or technical support channels.

## 9. Known Issues and Future Recommendations

- [ ] Provide a documented list of known issues and limitations.
- [ ] Assign each known issue an owner, priority, and expected review or resolution status.
- [ ] Identify unresolved defects that may affect use and explain any available workaround.
- [ ] Document recommended maintenance and monitoring improvements.
- [ ] Document recommended security, scalability, performance, or usability improvements.
- [ ] Document dependency or platform upgrade recommendations.
- [ ] Establish whether the client authorizes future work, deferred work, or a separate maintenance engagement.
- [ ] Confirm that no future maintenance obligation is assumed merely through delivery of this checklist.

**Maintenance obligation distinction:** Completion and delivery of the items in this checklist confirm that the released deliverables and documented information were provided. It does not itself authorize future maintenance work, establish a support commitment, or require the development team to correct newly discovered defects unless a separate written agreement or accepted change request states otherwise.

## 10. Client Acceptance and Sign-Off

- [ ] Provide the client representative with the application, documentation, and release records.
- [ ] Confirm successful completion or record the disposition of the application demonstration.
- [ ] Record any accepted conditions, limitations, or outstanding items.
- [ ] Obtain written client confirmation of delivery.
- [ ] Obtain separate written authorization for any post-handover maintenance, support, or warranty obligations.
- [ ] Confirm that client signature below represents acceptance of the delivered release and does not expand the contractual scope.

### Sign-Off

By signing below, each party confirms the information recorded on this handoff form. Signatures establish delivery confirmation only, unless a separate signed agreement expressly identifies additional acceptance criteria or ongoing maintenance obligations.

| Role | Name / Signature | Date |
|---|---|---|
| Client representative | | |
| Development team representative | | |

### Client Acceptance Statement

Client acceptance confirms receipt and review of the delivered release and associated handoff materials for the scope described in this document.

- [ ] Accepted
- [ ] Accepted with documented conditions
- [ ] Delivery declined or follow-up required

**Any conditions or follow-up items:**  

| Description | Responsible party | Target date |
|---|---|---|
| | | |
| | | |

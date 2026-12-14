# Zezima User Guide

## 1. Introduction

Zezima is a browser-based workspace for organizing projects and their work. Each project has a backlog for tasks that are not currently in a sprint, a board for tracking active sprint work, and reports for reviewing project and sprint progress.

## 2. Accessing Zezima

Open the Zezima web address provided by your organization or project administrator. A public address is not configured in this guide; contact your administrator if you do not know the correct address.

The Home page is available without signing in. You must sign in to view projects and use project features. On a phone or narrow screen, use the menu button in the header to open navigation.

## 3. Registering and logging in

### Create an account

1. Select **Register** in the header.
2. Enter a username, email address, password, and matching password confirmation.
3. Select **Register**. You will be signed in and taken to Projects if registration succeeds.

Passwords must be at least eight characters long and include a number. The application does not require uppercase letters or special characters.

### Log in

1. Select **Login** in the header.
2. Enter your **username** and password. Sign-in uses your username, not your email address.
3. Select **Log In**. On success, Zezima opens Projects.

Select **Logout** in the header when you want to end your session.

## 4. Recovering a password

1. On the Login page, select **Forgot password?**
2. Enter the email address associated with your account and select **Send Reset Link**.
3. If an account exists for that address, follow the link in the email.
4. Enter and confirm a new password, then select **Reset Password**.
5. Return to Login and sign in with your username and new password.

The reset link expires after one hour. A reset password must be at least eight characters long and contain a number. The confirmation message is the same whether or not an account exists for the submitted email.

## 5. Navigating Zezima

The site header links to **Home** and, when signed in, **Projects**. It also shows your username and a **Logout** button.

Open a project from Projects to enter its workspace. The project navigation provides:

- **Board** — the selected board, normally the active sprint or, when there is no active sprint, the project's default board.
- **Backlog** — tasks on the default board and tasks assigned to an active sprint.
- **Reports** — project-wide metrics and sprint history.

The active sprint's name and dates appear in the project header when available. To return to the project list, select **Projects** in the site header.

## 6. Creating and managing projects

1. Open **Projects**.
2. Enter a name in **Add a project...** and select **Add project**.
3. Select the project row or **Open** to open its board.

Zezima creates a default board and backlog with each new project. To change project information, select the edit icon on its row, update the name and/or description, and select **Save Changes**. The project description can be left blank.

To archive a project, select its archive icon and confirm. The project is removed from the active Projects list but is not deleted.

### Project membership and access

The account that creates a project is recorded as its owner. Project pages and data are restricted to project members. The current interface does not provide a way to invite users, add members, or manage membership. If another account needs access, contact your Zezima administrator.

## 7. Boards and sprints

Each project starts with a **default board**, which holds backlog tasks. Starting a sprint creates an active sprint board. A project can have only one active sprint at a time; the application does not provide a separate workflow for creating arbitrary additional boards.

To start a sprint, open **Backlog** and select **Start Sprint**:

1. Enter a sprint name.
2. Choose a start date. The form initially uses today's date.
3. Choose an end date. By default, the form selects one week after the start date. Use the week selector for one, two, or three weeks, or select **Select a specific date instead** to enter a date directly.
4. Optionally enter a sprint goal.
5. Select **Start Sprint**.

The end date must be on or after the start date. The new sprint opens on the Board page. Sprint tasks appear there after you add them from the backlog.

### End a sprint

On the active sprint's Board page, select **End Sprint** and review the task counts in the confirmation dialog. Select **Confirm End Sprint** to finish:

- Tasks marked **Done** remain with the completed sprint for reference and are archived.
- Unfinished tasks move back to the project's default board.
- A sprint report is generated, and the project can start another sprint.

Cancel the dialog if you are not ready to end the sprint.

## 8. Working with the backlog

Open **Backlog** to see two sections when a sprint is active: **Active Sprint** and **Backlog**. Without an active sprint, only the backlog section is shown.

- Use **Add a task** at the bottom of the Backlog section to create a task. Enter a title and select **Add**. New tasks are created in the backlog; the title can be edited and other details added on the task page.
- Select a task row to open its details.
- Drag a task between the Backlog and Active Sprint sections, or use **Add** / **Remove** on the row, to change whether it is assigned to the active sprint.
- Drag tasks within a section to change their order.

The task's status is shown in the backlog. Change task status from its details page or by dragging it between columns on the sprint board.

## 9. Creating and editing tasks

### Create a task

1. In a project's **Backlog**, select **Add a task**.
2. Enter a task title and select **Add**.
3. Select the new task row to open its details and add a description, type, priority, labels, comments, or attachments.

New tasks start with the **To Do** status and **Task** type. If no priority has been set, the details page displays **Low**.

### Edit a task

1. Open the task from the backlog, archived-task list, or a report where the task is linked.
2. Select **Edit** if the task is in read-only view.
3. Update the title or description, select a status, priority, and type, or add/remove labels.
4. Select **Save** to keep your changes, or **Cancel** to discard unsaved edits.

Labels are free-form: type a label and press Enter. Labels are saved without duplicates that differ only by letter case.

### Comments

On the task details page, enter text under **Comments** and select **Add Comment**. Select **Reply** on a comment to respond to it; select **Cancel** beside the reply prompt to stop replying. Replies are displayed nested below their parent comment.

### Attachments

To add attachments, select **Edit**, choose files in **Add attachments**, and save the task. Each file can be up to 25 MB. Existing attachments can be downloaded from the task page. In edit mode, mark an attachment for removal and save; use **Undo** before saving if you change your mind. You can also remove a selected new file before saving.

## 10. Task types, priorities, and statuses

Task details provide these choices:

| Field | Available values | Purpose |
|---|---|---|
| Type | Task, Bug, Feature | Categorizes the work. |
| Priority | Low, Medium, High | Indicates the relative urgency or importance. |
| Status | To Do, In Progress, In Review, Done | Shows the task's current progress. |

On an active sprint board, the four columns correspond to the statuses above. Drag a task card to another column to update its status. On the task details page, use the Status selector instead.

## 11. Project reports and sprint history

Select **Reports** in a project to view the **Project Overview**. It includes:

- Project task counts and completion across all tasks, including backlog tasks.
- A status distribution for project tasks.
- A separate status breakdown for tasks on the default board (the backlog).
- Sprint history with dates, status, completion, and a **View Report** action.

Select **Refresh** to reload the overview. A sprint with no generated completion data may show **Pending**.

Open a sprint's **View Report** to see its sprint summary, planned/completed/remaining tasks, completion rate, burndown chart and recorded snapshots, final status distribution, scope changes (tasks added or removed), and completed tasks retained in the sprint history. Select **Back to Reports** to return to the overview. A task linked from the completed-task list opens that task's details.

## 12. Archiving and restoring

### Projects

Archived projects are hidden from the active Projects list. Use the archive-eye icon on Projects to open **Archived Projects**. Select **Restore Project** to return a project to the active list.

### Tasks

When a sprint ends, tasks marked **Done** are archived and retained with that sprint. The project's Archived Tasks page lists archived tasks, their status, labels, and last update; select a task row to open its details. The current project navigation does not include a link to this page. Its address is `/projects/<project-id>/archive`; replace `<project-id>` with the numeric project ID shown in the project's address bar.

The application does not provide a task-restore control. **Delete** on a task's details page permanently deletes the task; it is different from archiving and has no in-app restore option.

## 13. Common questions and problems

**I cannot open a project.**  
You must be signed in and be a member of that project. If the project is missing or access is denied, check that you are using the right account and contact your Zezima administrator about membership.

**I forgot my password or the reset link does not work.**  
Request a new link from **Forgot password?** and use it within one hour. Check the email address and its inbox/junk folder. If no email arrives, contact your administrator.

**Login says my credentials are invalid or the account is temporarily locked.**  
Check your username and password. Repeated failed sign-in attempts can temporarily lock an account; wait 15 minutes before trying again.

**A task is not on the sprint board.**  
Tasks remain on the default board until assigned to an active sprint. From **Backlog**, use **Add** or drag the task into **Active Sprint**.

**The sprint cannot be started.**  
Check that the sprint name and both dates are set, and that the end date is not before the start date. Only one active sprint is allowed per project; end the current sprint before starting another.

**A file will not upload.**  
Make sure a file is selected and is no larger than 25 MB. If it still fails, try again later or contact your administrator.

**I cannot restore a deleted task.**  
Task deletion is permanent in the application. Only projects have a restore workflow; completed tasks are archived when a sprint ends, but the interface does not provide a task-restore action.

---


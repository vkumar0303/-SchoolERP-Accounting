# GitHub Workflow Requirement

This project is connected to a GitHub repository.

For every development task, follow this workflow.

## Before Making Changes

Run:

git status

git branch --show-current

git pull --ff-only

Confirm the working tree state before editing.

Do not overwrite or discard unrelated user changes.

---

## During Development

Perform only the work explicitly requested in the current task.

Do not begin later tasks.

Run all validation required by the task, including where applicable:

dotnet restore

dotnet build

dotnet test

---

## Before Commit

Run:

git status

git diff

Review all modified/untracked files.

NEVER commit:

* database files
* .mdf files
* .ldf files
* .env files
* passwords
* API keys
* authentication tokens
* connection strings containing credentials
* user secrets
* real student/personally identifiable data
* build output
* bin/
* obj/
* temporary files

If sensitive information is detected, STOP and report it instead of committing.

---

## Commit

After the task is fully completed and validation succeeds:

git add <only files belonging to this task>

Commit using a descriptive task-based message.

Example:

git commit -m "Task 2.2A: harden chart of accounts domain"

Do NOT use:

git add .

unless it has first been verified that every changed/untracked file belongs to the current task and is safe to commit.

---

## Push

Push the completed commit to the configured remote branch:

git push

Do not force push.

Never use:

git push --force

unless explicitly instructed by the user.

---

## Final Report

Every task completion report must include:

1. Task completed
2. Files created
3. Files modified
4. Tests added/modified
5. dotnet build result
6. dotnet test result
7. Git branch
8. Git commit hash
9. Git commit message
10. Push result
11. Confirmation that the remote GitHub repository contains the completed commit
12. Any uncommitted files remaining
13. Any warnings or security concerns

## HARD RULE

A development task is NOT considered complete until:

Code complete
+
Tests complete
+
Build successful
+
Commit created
+
Commit successfully pushed to GitHub

After pushing, STOP and wait for review.

Do not automatically begin the next task.

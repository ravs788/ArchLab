# Repository instructions

## Work tracking and Git

- Track implementation exercises as draft items in the [ArchLab Track A Project](https://github.com/users/ravs788/projects/4/views/1). Give each item a clear outcome and acceptance criteria. Reuse an existing item for the same work.
- Resolve review comments in their pull request when the fix belongs there. Create a repository issue for a review finding that needs separate work or verification. Link it to the original comment or the finding in [the review ledger](docs/review.md).
- Start each new task on a new branch. Keep follow-up work on the same branch and preserve unrelated local edits.
- Give each commit one purpose. Inspect the staged diff and include only the files or hunks needed for that change.

## Framework conventions

- Keep browser startup and shutdown in `Core`. Each xUnit browser fixture owns one `BrowserHost` instance. Each test creates and closes its own browser context.
- Keep selectors, locators, and UI mechanics in `Pages`. Tests express user intent through page-object methods and own the assertions.
- Keep practice fixtures local and deterministic. Update the [README](README.md) when a change affects setup, project responsibilities, or the documented flow.

## Verification

- Build the solution and verify the behavior affected by the change. For documentation changes, check the paths, commands, and diagrams against the current implementation.
- Use Playwright CLI in headed mode for manual browser checks. Close the tabs and windows opened for the run and preserve unrelated browser sessions.
- ArchLab's xUnit suite runs through the .NET test runner. If the active instructions require Playwright CLI for every test run, get the user's approval before running the xUnit suite through .NET.
- Before pushing, review the outgoing changes against the destination branch or its common base. Choose the review checks that fit the change and record what was actually verified.

## Review records

- Record actionable findings in [the review ledger](docs/review.md). Keep the finding ID stable and include the priority, evidence, impact, proposed action, and acceptance criteria.
- Record the review date, scope, and verification limits. Use **Implemented (verification pending)** when the fix is present. Move it to **Fixed** after the acceptance criteria are verified, and record the date and commit or PR.

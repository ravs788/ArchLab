# ArchLab Review

[← Project README](../README.md)

**Current repository state** — All three Day 1 fixes are verified and closed. Both Day 2 xUnit tests pass. The duplicate-title finding remains open.

**Maintaining this ledger**

- Record each review with its date, scope, reviewed commit where available, and verification limits.
- Keep finding IDs and detail anchors stable. Give new findings the next available ID.
- Sort open and pending items by priority, then ID. Use **P1** for urgent findings, **P2** for significant findings, and **P3** for minor findings.
- Use **Blocked** when an external prerequisite prevents progress. Use **Implemented (verification pending)** when the fix is ready for validation.
- Move verified findings to the closed table. Record the verification date and commit or PR, or the branch if the verified fix is uncommitted. Sort closed findings by descending ID and keep their evidence and acceptance criteria.

## Day 2 pre-push review · December 15, 2026

Reviewed the outgoing changes on `feat/day-2-todo-workflow` against `origin/main` at `9c7827b`, including the Todo fixture, page object, xUnit scenario, README diagram, agent guidance, and review ledger. The scratch build completed with zero warnings and zero errors. Both xUnit tests passed in headed Chromium. An independent headed Playwright CLI run checked the heading, blank input, adding and completing an item, literal text in an item title, and duplicate-title behavior. Both test-owned browser runs were closed.

| Review skill | Outcome |
|---|---|
| `code-review` | The unique-title flow and browser lifecycle work as intended. R4 records the duplicate-title lookup ambiguity. |
| `test-review` | The scenario asserts that the item appears and is checked. Each test gets its own context from the xUnit fixture. Both tests passed. |
| `coverage-review` | Coverlet measured 52 of 56 executable .NET lines across Core and Pages. The report contained no branch points and did not measure the fixture JavaScript. The independent browser run covered the fixture's blank-input behavior and reproduced the duplicate-title gap. |
| `documentation-review` | Checked project paths, setup commands, the diagram sequence, finding anchors, and repository links. The diagram describes the Day 1 lifecycle. GitHub rendering was not previewed. [GitHub Mermaid support](https://docs.github.com/en/get-started/writing-on-github/working-with-advanced-formatting/creating-diagrams) |
| `test-modernization-skill` | Keep the existing xUnit runner, per-test browser contexts, and accessible locators for this scope. An explicit item identity is the smallest improvement for R4. Revisit retrying assertions if the fixture gains asynchronous updates. [Playwright locators](https://playwright.dev/dotnet/docs/locators#strictness) · [Playwright assertions guidance](https://playwright.dev/dotnet/docs/writing-tests) · [xUnit fixtures](https://xunit.net/docs/shared-context) |
| `security-review` | The fixture adds the user-entered title as text. No credentials, dependency version changes, or CI configuration were introduced. NuGet's public feed reported no known vulnerabilities for the resolved direct and transitive packages across Core, Pages, and Tests at review time. |

## Day 1 runtime verification · December 14, 2026

Verified the source at `9c7827b` in an isolated copy of ArchLab using .NET 10, xUnit, and headed Chromium on macOS. The scratch build completed with zero warnings and zero errors. Two focused tests passed. In a separate run, one deliberate heading mismatch failed at the expected assertion. The original HTML fixture was restored in the scratch output. Repository source, tests, and fixtures were untouched.

| Finding | Runtime outcome |
|---|---|
| [R1](#r1) | The smoke test passed with `Todo`. With `Wrong heading` in the scratch fixture, xUnit failed at `Assert.Equal` and reported both values. |
| [R2](#r2) | After the deliberate assertion failure, probes confirmed that the context and page closed, the fixture's browser disconnected, and Playwright disposal completed. |
| [R3](#r3) | A temporary xUnit check started two browser hosts. Closing the first closed its page. The second still created a context and read its own heading. |

## Day 1 implementation recheck · December 14, 2026

Reviewed ArchLab at `f9de3e5`. All three fixes are present in the source, and the .NET 10 solution built with zero warnings and zero errors. This recheck did not run the xUnit suite. Each item below records the remaining runtime check.

## Day 1 follow-up · December 14, 2026

The revised solution built with zero errors. The compiler reported two `CS8618` warnings for the shared browser fields and one `CS9113` warning for the unread fixture parameter. This follow-up did not run the xUnit suite.

## Day 1 review · December 14, 2026

Reviewed the initial .NET 10 solution across `Core`, `Pages`, and `Tests`. The project references are acyclic, the page object owns the heading locator, and the test project copies the local Todo fixture to the build output. The solution built with zero errors and three `CS8602` warnings in `BrowserHost`. The Day 1 smoke test passed in the author's IDE. This review used source inspection and a build. It did not include a fresh xUnit run.

## Open review items

<details open>
<summary>1 open item</summary>

| ID | Priority | Status | Closed in | Item | Area | GitHub |
|---|---|---|---|---|---|
| R4 | P3 | Open | — | [Duplicate Todo titles make checkbox lookups ambiguous](#r4) | Page object and fixture | [#3](https://github.com/ravs788/ArchLab/issues/3) |

</details>

## Blocked or verification pending

<details open>
<summary>0 blocked or pending items</summary>

| ID | Priority | Status | Closed in | Item | Area | GitHub |
|---|---|---|---|---|---|---|

</details>

## Closed review items

<details>
<summary>3 closed items</summary>

| ID | Priority | Status | Closed in | Item | Area |
|---|---|---|---|---|---|
| R3 | P2 | Fixed | December 14, 2026 · `9c7827b` | [BrowserHost instances share process-wide browser state](#r3) | Browser ownership |
| R2 | P2 | Fixed | December 14, 2026 · `9c7827b` | [The smoke test starts and stops a second browser](#r2) | Resource lifecycle |
| R1 | P2 | Fixed | December 14, 2026 · `9c7827b` | [The smoke test does not assert the Todo heading](#r1) | Test correctness |

</details>

## Finding details

<a id="r1"></a>
### R1. The smoke test does not assert the Todo heading

- **Priority and kind** — P2. Test correctness defect.
- **Evidence** — The test asserts the navigation response status. `ReadHeadingAsync()` reads the text and writes it to the console. If the page loads with an `h1` containing `Wrong heading`, that change cannot cause the heading check to fail. [Smoke test](../Tests/TodoSmokeTest.cs) · [Page object](../Pages/TodoPage.cs)
- **Action** — Return the heading text from `ReadHeadingAsync()` and assert that it equals `Todo`. The heading assertion gives this local HTML smoke test a direct check of the expected content.
- **Acceptance** — Run the smoke test with the expected heading, then temporarily change the fixture heading and confirm the assertion fails with the expected and actual text.
- **Follow-up** — The page object now returns the heading text and the test asserts `Todo`, which matches the fixture's `h1`. The assertion is verified by inspection. The positive run and deliberate heading mismatch still need runtime verification. [Page object](../Pages/TodoPage.cs) · [Assertion](../Tests/TodoSmokeTest.cs) · [Fixture heading](../Tests/Fixtures/todo.html)
- **Implementation** — The committed test asserts `Todo` on line 37. The positive run and deliberate heading mismatch are still pending. [Heading assertion](../Tests/TodoSmokeTest.cs#L37)
- **Runtime verification (December 14, 2026)** — Positive case passed. Replacing the heading with `Wrong heading` in the scratch copy produced the expected assertion failure.

<a id="r2"></a>
### R2. The smoke test starts and stops a second browser

- **Priority and kind** — P2. Resource lifecycle defect.
- **Evidence** — The initial finding was “A failed test can skip browser cleanup.” `SmokeTest()` closes the browser only after navigation, the assertion, and the heading read succeed. If any of those steps throws, control skips the close call. The test also leaves the context open until browser shutdown. `BrowserFixture` has a teardown method, but the smoke test does not register the fixture. [Smoke test](../Tests/TodoSmokeTest.cs) · [Browser fixture](../Tests/Fixtures/BrowserFixture.cs)
- **Action** — Wire the existing fixture into the class with `IClassFixture<BrowserFixture>` so xUnit owns browser teardown. Give each test an `await using` context and let the scope dispose it.
- **Acceptance** — Force an assertion failure after creating the context and confirm that context disposal and fixture teardown both run.
- **Follow-up** — The test now registers `BrowserFixture`, creates a context in `InitializeAsync()`, and closes it in `DisposeAsync()`. The test body still calls `StartAsync()` after the fixture has started Chromium and the context has been created. That second start overwrites the shared handles, while the test's page still belongs to the first browser. The first browser can be left running and the second browser can be disposed more than once. Remove both browser lifecycle calls from `SmokeTest()`. Have the test obtain its context through the injected fixture. That also resolves the unread-parameter warning. [Fixture startup](../Tests/Fixtures/BrowserFixture.cs) · [Context creation](../Tests/TodoSmokeTest.cs) · [Second browser start](../Tests/TodoSmokeTest.cs) · [Browser close in the test](../Tests/TodoSmokeTest.cs)
- **Implementation** — The fixture starts and disposes the browser host. The test uses the injected fixture to create its context, closes the context in `DisposeAsync()`, and keeps navigation and assertions in the test body. The compiler no longer reports the unread-parameter warning. Cleanup after a forced assertion failure is still pending. [Fixture lifecycle](../Tests/Fixtures/BrowserFixture.cs#L13) · [Test lifecycle](../Tests/TodoSmokeTest.cs#L17)
- **Runtime verification (December 14, 2026)** — The negative run logged the context and page closing, the browser disconnecting, and Playwright disposal after the assertion failed.

<a id="r3"></a>
### R3. BrowserHost instances share process-wide browser state

- **Priority and kind** — P2. Browser ownership defect.
- **Evidence** — `StartAsync()` returns a new host, but all hosts share the same static browser and Playwright fields. If two test classes start hosts that overlap, one can overwrite the other's handles. Teardown can then close a browser the other class is using. The build also reports three possible null dereferences in the shared fields when cleanup or context creation runs without successful startup. [Shared fields and startup](../Core/BrowserHost.cs) · [Cleanup and context creation](../Core/BrowserHost.cs)
- **Action** — Store the successfully created Playwright and browser handles in non-null instance fields. Have each fixture retain the host returned by `StartAsync()` and use that instance for context creation and cleanup.
- **Acceptance** — Rebuild and confirm the three `CS8602` warnings are gone. With two hosts alive, close one and confirm the other can still open a page.
- **Follow-up** — The two fields are still static. Removing their nullable annotations changed the compiler diagnostics to two `CS8618` warnings because the fields still start uninitialized. The original ownership issue remains. Rebuild after assigning both handles in an instance constructor and verify that each fixture disposes the host it started. [Browser fields](../Core/BrowserHost.cs)
- **Implementation** — Commit `f9de3e5` initializes both handles in a private constructor and stores them in readonly instance fields. Each fixture retains and disposes its own host. The compiler no longer reports the initialization warnings. Running two hosts and closing one while the other remains usable is still pending. [Host constructor](../Core/BrowserHost.cs#L12) · [Fixture ownership](../Tests/Fixtures/BrowserFixture.cs#L13)
- **Runtime verification (December 14, 2026)** — The two-host check passed. The first host's page closed on disposal. A new page in the second host displayed `Second host`.

<a id="r4"></a>
### R4. Duplicate Todo titles make checkbox lookups ambiguous

- **Priority and kind** — P3. Locator reliability defect.
- **Evidence** — The local fixture accepts two items with the same title. The page object identifies a checkbox by its exact accessible name, so identical titles produce two matches and a strict-mode error. Reproduced in headed Chromium. [Checkbox locator](../Pages/TodoPage.cs#L14) · [Fixture item creation](../Tests/Fixtures/todo.html#L33)
- **Action** — Give each item a stable identity if duplicate titles are supported. If duplicates are prohibited, enforce that rule in the fixture and make it observable.
- **Acceptance** — A focused check can complete the intended item when titles match, or verifies that a duplicate is rejected. The existing unique-title scenario still passes. [Issue #3](https://github.com/ravs788/ArchLab/issues/3)

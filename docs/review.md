# ArchLab Review

## Day 1 review · December 14, 2026

Reviewed the initial .NET 10 solution across `Core`, `Pages`, and `Tests`. The project references are acyclic, the page object owns the heading locator, and the test project copies the local Todo fixture to the build output. The solution built with zero errors and three `CS8602` warnings in `BrowserHost`. The Day 1 smoke test passed in the author's IDE. This review used source inspection and a build. It did not include a fresh xUnit run.

## Open review items

| ID | Priority | Status | Item | Area |
|---|---|---|---|---|
| R2 | P2 | Open | [The smoke test starts and stops a second browser](#r2) | Resource lifecycle |
| R3 | P2 | Open | [BrowserHost instances share process-wide browser state](#r3) | Browser ownership |

## Verification pending

| ID | Priority | Status | Item | Area |
|---|---|---|---|---|
| R1 | P2 | Implemented (verification pending) | [The smoke test does not assert the Todo heading](#r1) | Test correctness |

## Day 1 follow-up · December 14, 2026

The revised solution built with zero errors. The compiler reported two `CS8618` warnings for the shared browser fields and one `CS9113` warning for the unread fixture parameter. This follow-up did not run the xUnit suite.

### R1

**The smoke test does not assert the Todo heading**

The test asserts the navigation response status. `ReadHeadingAsync()` reads the text and writes it to the console. If the page loads with an `h1` containing `Wrong heading`, that change cannot cause the heading check to fail. [Smoke test](/Users/ravishankar/Documents/Learning/ArchLab/Tests/TodoSmokeTest.cs:19) · [Page object](/Users/ravishankar/Documents/Learning/ArchLab/Pages/TodoPage.cs:23)

**Action.** Return the heading text from `ReadHeadingAsync()` and assert that it equals `Todo`. The heading assertion gives this local HTML smoke test a direct check of the expected content.

**Verify.** Run the smoke test with the expected heading, then temporarily change the fixture heading and confirm the assertion fails with the expected and actual text.

**Follow-up.** The page object now returns the heading text and the test asserts `Todo`, which matches the fixture's `h1`. The assertion is verified by inspection. The positive run and deliberate heading mismatch still need runtime verification. [Page object](/Users/ravishankar/Documents/Learning/ArchLab/Pages/TodoPage.cs:23) · [Assertion](/Users/ravishankar/Documents/Learning/ArchLab/Tests/TodoSmokeTest.cs:39) · [Fixture heading](/Users/ravishankar/Documents/Learning/ArchLab/Tests/Fixtures/todo.html:9)

### R2

**A failed test can skip browser cleanup**

`SmokeTest()` closes the browser only after navigation, the assertion, and the heading read succeed. If any of those steps throws, control skips the close call. The test also leaves the context open until browser shutdown. `BrowserFixture` has a teardown method, but the smoke test does not register the fixture. [Smoke test](/Users/ravishankar/Documents/Learning/ArchLab/Tests/TodoSmokeTest.cs:9) · [Browser fixture](/Users/ravishankar/Documents/Learning/ArchLab/Tests/Fixtures/BrowserFixture.cs:9)

**Action.** Wire the existing fixture into the class with `IClassFixture<BrowserFixture>` so xUnit owns browser teardown. Give each test an `await using` context and let the scope dispose it.

**Verify.** Force an assertion failure after creating the context and confirm that context disposal and fixture teardown both run.

**Follow-up.** The test now registers `BrowserFixture`, creates a context in `InitializeAsync()`, and closes it in `DisposeAsync()`. The test body still calls `StartAsync()` after the fixture has started Chromium and the context has been created. That second start overwrites the shared handles, while the test's page still belongs to the first browser. The first browser can be left running and the second browser can be disposed more than once. Remove both browser lifecycle calls from `SmokeTest()`. Have the test obtain its context through the injected fixture. That also resolves the unread-parameter warning. [Fixture startup](/Users/ravishankar/Documents/Learning/ArchLab/Tests/Fixtures/BrowserFixture.cs:17) · [Context creation](/Users/ravishankar/Documents/Learning/ArchLab/Tests/TodoSmokeTest.cs:25) · [Second browser start](/Users/ravishankar/Documents/Learning/ArchLab/Tests/TodoSmokeTest.cs:35) · [Browser close in the test](/Users/ravishankar/Documents/Learning/ArchLab/Tests/TodoSmokeTest.cs:40)

### R3

**BrowserHost instances share process-wide browser state**

`StartAsync()` returns a new host, but all hosts share the same static browser and Playwright fields. If two test classes start hosts that overlap, one can overwrite the other's handles. Teardown can then close a browser the other class is using. The build also reports three possible null dereferences in the shared fields when cleanup or context creation runs without successful startup. [Shared fields and startup](/Users/ravishankar/Documents/Learning/ArchLab/Core/BrowserHost.cs:12) · [Cleanup and context creation](/Users/ravishankar/Documents/Learning/ArchLab/Core/BrowserHost.cs:33)

**Action.** Store the successfully created Playwright and browser handles in non-null instance fields. Have each fixture retain the host returned by `StartAsync()` and use that instance for context creation and cleanup.

**Verify.** Rebuild and confirm the three `CS8602` warnings are gone. With two hosts alive, close one and confirm the other can still open a page.

**Follow-up.** The two fields are still static. Removing their nullable annotations changed the compiler diagnostics to two `CS8618` warnings because the fields still start uninitialized. The original ownership issue remains. Rebuild after assigning both handles in an instance constructor and verify that each fixture disposes the host it started. [Browser fields](/Users/ravishankar/Documents/Learning/ArchLab/Core/BrowserHost.cs:12)

# ArchLab

ArchLab is a practice project for Track A of the Software Testing Competence Tracker. It uses .NET, xUnit, and Playwright to build a browser test framework from the ground up.

The Day 1 smoke test opens a local Todo page in a visible Chromium window and checks that its heading is `Todo`. The page comes with the test project, so the exercise runs without an application server. The Day 2 scenario uses the same fixture to add a Todo, verify it appears, mark it complete, and verify the checked state through the page object.

## Get started

You’ll need the .NET 10 SDK and Chromium installed through Playwright. From the solution folder, build the project and run the generated browser installer with PowerShell 7:

```sh
dotnet build ArchLab.slnx
pwsh -File Tests/bin/Debug/net10.0/playwright.ps1 install chromium
```

On Apple Silicon macOS, you can also run the installer bundled with the build directly from your shell:

```sh
Tests/bin/Debug/net10.0/.playwright/node/darwin-arm64/node \
  Tests/bin/Debug/net10.0/.playwright/package/cli.js install chromium
```

Run `TodoSmokeTest` from your IDE’s test explorer. The build copies the [local HTML fixture](Tests/Fixtures/todo.html) next to the test assembly, where the test can find it.

## Project layout

| Project | Responsibility |
|---|---|
| [Core](Core/Core.csproj) | Starts and closes Chromium and creates browser contexts. |
| [Pages](Pages/Pages.csproj) | Wraps navigation and page queries in the Todo page object. |
| [Tests](Tests/Tests.csproj) | Uses an xUnit fixture for browser setup and shutdown. The smoke test creates and closes its own context and asserts the heading. |

The [review log](docs/review.md) records Day 1 findings and how to verify each fix.

## Day 1 control and data flow

Solid arrows show calls. Dashed arrows show what comes back. The build copies `todo.html` into the test output, and the test uses that copy as its input.

```mermaid
sequenceDiagram
    participant X as xUnit
    participant F as BrowserFixture
    participant H as BrowserHost
    participant T as TodoSmokeTest
    participant P as TodoPage
    participant B as Playwright / Chromium
    participant D as todo.html

    Note over X,H: Once per test class
    X->>F: InitializeAsync()
    F->>H: StartAsync()
    H->>B: Create Playwright and launch Chromium
    B-->>H: Playwright and browser handles
    H-->>F: BrowserHost instance

    Note over X,B: Before each test
    X->>T: InitializeAsync()
    T->>F: Request a fresh browser context
    F->>H: NewContextAsync()
    H->>B: Create isolated context
    B-->>H: IBrowserContext
    H-->>F: IBrowserContext
    F-->>T: IBrowserContext
    T->>B: Open a tab in the context
    B-->>T: IPage
    T->>P: Construct TodoPage with IPage

    Note over T,D: Smoke test
    X->>T: SmokeTest()
    T->>P: OpenAsync(file URL)
    P->>B: GotoAsync(file URL)
    B->>D: Load local fixture
    D-->>B: HTML containing the Todo heading
    B-->>P: Navigation response
    P-->>T: Navigation response
    T->>P: ReadHeadingAsync()
    P->>B: Read the h1 text
    B-->>P: Todo
    P-->>T: Todo
    T->>T: Assert status 200 and heading Todo

    Note over X,B: Teardown runs even after a failed assertion
    X->>T: DisposeAsync() after each test
    T->>B: Close the context and its tab
    X->>F: DisposeAsync() after the test class
    F->>H: DisposeAsync()
    H->>B: Close Chromium and dispose Playwright
```

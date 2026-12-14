# ArchLab

ArchLab is a practice project for Track A of the Software Testing Competence Tracker. It uses .NET, xUnit, and Playwright to build a browser test framework from the ground up.

The Day 1 smoke test opens a local Todo page in a visible Chromium window and checks that its heading is `Todo`. The page comes with the test project, so the exercise runs without an application server.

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

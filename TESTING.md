# Valorant Agent Explorer testing

The suite uses .NET 10, NUnit 4.6.1, Microsoft.Playwright.NUnit 1.65.2, NUnit3TestAdapter 5.2.0 and Microsoft.NET.Test.Sdk 18.0.1. The test project has its own dependencies and starts each test with a fresh Chromium browser context. Chromium runs headless by default. [Playwright .NET test runners](https://playwright.dev/dotnet/docs/test-runners)

## Install and build

Run these commands in PowerShell from the repository root with the .NET 10 SDK installed.

```powershell
$testProject = "./ValorantAgentExplorer.E2ETests/ValorantAgentExplorer.E2ETests.csproj"
dotnet clean ./ValorantAgentExplorer.csproj --nologo
dotnet build ./ValorantAgentExplorer.csproj --nologo
dotnet build $testProject --nologo
powershell -NoProfile -File ./ValorantAgentExplorer.E2ETests/bin/Debug/net10.0/playwright.ps1 install chromium
```

On Linux, use `pwsh` for the install command and pass `install --with-deps chromium` to install Chromium and its OS dependencies. [Playwright browser installation](https://playwright.dev/dotnet/docs/browsers)

## Run the application and tests

Start the Blazor WebAssembly development server in one terminal and leave it running.

```powershell
dotnet run --project ./ValorantAgentExplorer.csproj --no-build --launch-profile http
```

Run the whole suite in a second terminal from the repository root.

```powershell
$testProject = "./ValorantAgentExplorer.E2ETests/ValorantAgentExplorer.E2ETests.csproj"
$settings = "./ValorantAgentExplorer.E2ETests/playwright.runsettings"
dotnet test $testProject --no-build --settings $settings --logger 'trx;LogFileName=e2e.trx' --results-directory artifacts/test-results --nologo
```

The default application URL is `http://localhost:5137`. To test a server on another port, set the base URL in the test terminal before running the suite.

```powershell
$env:VALORANT_E2E_BASE_URL = "http://localhost:55137"
```

Run only mocked scenarios or only the live smoke test using their NUnit categories.

```powershell
dotnet test $testProject --no-build --settings $settings --filter 'TestCategory=MockedApi'
dotnet test $testProject --no-build --settings $settings --filter 'TestCategory=LiveApi'
```

Run the suite with a visible browser using the same server and project settings.

```powershell
dotnet test $testProject --no-build --settings $settings -- Playwright.LaunchOptions.Headless=false
```

The mocked cases intercept the agents endpoint before navigation and return the six-agent fixture, including local data URI images. The retry case returns HTTP 503 for its first request and returns the fixture on the retry. The live smoke case makes the real API request and checks that agent cards render. If a browser test fails after opening a page, the teardown attempts to attach a screenshot under the NUnit work directory's `TestResults/screenshots` folder. The TRX file records the run results and any attachments. [Playwright request interception](https://playwright.dev/dotnet/docs/mock)

## Test cases

| Category | Test | Expected result |
| --- | --- | --- |
| Mocked API | LoadsAgentCards | The Agent Explorer renders six cards in alphabetical order with an image visible. |
| Mocked API | SearchesForAnAgentRegardlessOfCase | Searching for both `Fade` and `fAdE` returns only Fade. |
| Mocked API | FiltersByAgentRole | The Initiator filter shows only Fade and Gekko, both labelled Initiator. |
| Mocked API | SortsInBothAlphabeticalDirections | The six names appear in descending order and then return to ascending order. |
| Mocked API | ShowsNoResultsAndResetRestoresRoster | An unmatched search shows the empty state. Reset restores the full roster and the default search, role, and sorting controls. |
| Mocked API | ShowsAnApiErrorAndRetriesSuccessfully | HTTP 503 shows the error state. Try again replaces it with the six cards. |
| Mocked API | OpensModalWithAgentAndAbilityDetails | Gekko's modal shows the agent name, role, descriptions, ability names and the initial ability description. |
| Mocked API | SelectingAnAbilityUpdatesItsDescription | Selecting Dizzy updates its description and pressed state while the modal stays open. |
| Mocked API | ClosesModal (close button) | The Close button dismisses the modal. |
| Mocked API | ClosesModal (backdrop) | Clicking the backdrop dismisses the modal. |
| Mocked API | NavigatesToTeamBuilderWithFiveEmptySlots | The navigation link opens the Team Builder at `0/5` with five empty slots and `0%` coverage. |
| Mocked API | AddsAndRemovesAnAgentAndPreventsADuplicate | Adding Gekko fills one slot, disables his card, and increases the Initiator count. Removing him reverses those changes. |
| Mocked API | CapsTheTeamAtFiveAndReportsFullRoleCoverage | Five selections fill the team and disable a sixth. The chart counts repeated roles and coverage reaches `100%` with four distinct roles. |
| Mocked API | ReportsMissingRolesAndResetClearsCompositionAndAnalysis | Repeated roles count once toward coverage. The analysis lists covered and missing roles, and reset restores the empty team and zero counts. |
| Live API | LiveApiReturnsPlayableAgents | The live agents endpoint returns an HTTP success response and the app renders a named agent card. |

## Execution results

The complete suite ran on 7 December 2026 on Windows with .NET SDK 10.0.402 and headless Chromium. The live test depends on an internet connection and availability of the public Valorant API. Use the MockedApi category for an offline browser run after package and browser installation.

| Category | Passed | Failed | Skipped |
| --- | ---: | ---: | ---: |
| Mocked API | 14 | 0 | 0 |
| Live API | 1 | 0 | 0 |
| **Total** | **15** | **0** | **0** |

| Build | Warnings | Errors |
| --- | ---: | ---: |
| Blazor WebAssembly application, clean Debug build | 0 | 0 |
| End-to-end test project, Debug build | 0 | 0 |

## Code quality measurements

The application enables the .NET 10 recommended SDK analyzer set. Microsoft.CodeAnalysis.Metrics 5.6.0 produced the following source-based measurements. Source Lines and Executable Lines are separate values defined by the tool. [Microsoft code metrics documentation](https://learn.microsoft.com/en-us/visualstudio/code-quality/how-to-generate-code-metrics-data?view=vs-2022)

| Report scope | Maintainability index | Cyclomatic complexity | Class coupling | Source lines | Executable lines |
| --- | ---: | ---: | ---: | ---: | ---: |
| Application assembly | 92 | 68 | 40 | 162 | 58 |
| Global namespace, application startup | 56 | 2 | 12 | 17 | 14 |
| `ValorantAgentExplorer.Models` | 100 | 36 | 6 | 38 | 0 |
| `ValorantAgentExplorer.Services` | 90 | 28 | 24 | 91 | 40 |

The authored C# scope contains `Program.cs`, `Models/Ability.cs`, `Models/Agent.cs`, `Models/AgentResponse.cs`, `Models/Role.cs`, `Services/TeamComposition.cs`, and `Services/ValorantApiService.cs`. The latter contains the serializer context declaration alongside the API service. The CLI report omits the Razor pages and components, CSS, static files and E2E code. Its assembly aggregate still includes two generator-emitted helper types in `Microsoft.CodeAnalysis` and `Microsoft.Extensions.Validation.Embedded`, which contribute 16 source lines. The three authored namespace rows exclude those helper namespaces.

### Reproduce the metrics on Windows

Run the following commands from the repository root. The optional target stages the matching Roslyn build hosts alongside the metrics executable under `artifacts/metrics-tool` because version 5.6.0 ships without those hosts.

```powershell
New-Item -ItemType Directory -Force artifacts | Out-Null
$metricsPath = Join-Path (Get-Location) "artifacts/code-metrics.xml"
dotnet msbuild ./ValorantAgentExplorer.csproj -restore -t:Metrics -p:EnableCodeMetrics=true "-p:MetricsOutputFile=$metricsPath" -nologo
[xml]$metrics = Get-Content -Raw -LiteralPath $metricsPath
$metrics.SelectNodes('//Assembly/Metrics/Metric') | Select-Object Name, Value
```

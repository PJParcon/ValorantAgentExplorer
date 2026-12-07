# Deploy Valorant Agent Explorer to GitHub Pages

## Enable Pages

1. Open the repository on GitHub and go to **Settings → Pages**.
2. Under **Build and deployment**, set **Source** to **GitHub Actions**.
3. Once the workflow is on `main`, open **Actions → Build, Test and Deploy** to watch the run. Pushes to `main` start it automatically. [Configure a GitHub Pages publishing source](https://docs.github.com/en/pages/getting-started-with-github-pages/configuring-a-publishing-source-for-your-github-pages-site)

To run it manually, open **Actions → Build, Test and Deploy → Run workflow**, select `main` and click **Run workflow**. A manual run on another branch runs the build and tests. The production deployment runs from `main`. [Run a workflow manually](https://docs.github.com/en/actions/managing-workflow-runs/manually-running-a-workflow)

## Pipeline stages

| Stage | What happens |
| --- | --- |
| Build | An Ubuntu 24.04 runner installs .NET 10 and restores and builds the Blazor app and E2E project in Release mode. |
| Test | The runner installs Playwright Chromium and its Linux dependencies, waits for the app at `http://localhost:5137`, then runs all 15 headless tests, including the live API smoke test. The step stops the app process group on exit. |
| Report | The `playwright-results` artifact contains the startup log, the TRX report when available, and failure screenshots captured by NUnit. This step also runs after a failed test. |
| Package | After the tests pass on `main`, the workflow publishes the Blazor project, sets the Pages base path in the published HTML, adds `.nojekyll`, and uploads `artifacts/publish/wwwroot`. |
| Deploy | The official Pages action deploys the artifact using the `github-pages` environment and attaches the site's URL to that environment. |

Build or test failures block packaging and deployment. The live test and deployed app use the public Valorant API, so external outages can block a run or trigger the app's API error state. [Playwright CI setup](https://playwright.dev/dotnet/docs/ci-intro)

## Verify a deployment

1. Open the workflow run and confirm **Build, test and package** and **Deploy to GitHub Pages** both succeeded. Download **playwright-results** to confirm all 15 tests ran. On failure, review the failed step, `app.log`, the TRX report and any screenshots.
2. Follow the URL from the **github-pages** environment or **Settings → Pages**. For this repository, the expected default address is [the Valorant Agent Explorer project site](https://pjparcon.github.io/ValorantAgentExplorer/).
3. Confirm that the Explorer loads its styles and agent portraits. Open **Team Builder**, refresh it, then open its deep link in a new tab. Confirm that the team slots and agent list load and that the **Agents** link returns to the Explorer.

## Routing and hosting limits

The workflow uses the base path supplied by GitHub Pages, normally `/ValorantAgentExplorer/`, with a trailing slash. Local development keeps `/`. GitHub Pages serves `404.html` when a client-side route has no matching file. That page redirects to the app root with the original route, query and fragment, which `index.html` restores before Blazor starts. A first request to a deep link can therefore show an HTTP 404 in the network log before the app loads. [Microsoft guidance for Blazor on GitHub Pages](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/github-pages?view=aspnetcore-10.0)

Pages serves the published app as static files. The browser downloads WebAssembly and contacts the public API and image host directly. The published package includes the uncompressed runtime files for hosts without native Brotli handling.

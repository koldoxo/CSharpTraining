# CSharpTraining

A professional C# and .NET learning repository and a companion concise technical handbook. The project is developed alongside the Udemy course *Die komplette C# Masterclass*: the course provides a learning path, while this repository contains independent practice, tests, and notes. It is not an official course repository or a replacement for the course.

## Development Environment Setup

### Prerequisites

The documented development baseline is:

- 64-bit Windows, with PowerShell and Git.
- Visual Studio Community 2026, version 18.0 or later, for .NET 10 support.
- .NET 10 LTS, targeting `net10.0`, using C# 14 and the .NET SDK 10.0.405.
- .NET SDK/MSBuild for building and xUnit for unit testing.

The .NET SDK includes the C# compiler, .NET CLI, runtime, and build tools required for development. Install the SDK rather than only the runtime.

### Install .NET 10 SDK

Download the .NET 10 SDK from [Microsoft's .NET 10 download page](https://dotnet.microsoft.com/download/dotnet/10.0). This repository pins SDK version **10.0.405** in [global.json](global.json). That file controls SDK selection for `dotnet` commands run from the repository root or its subdirectories; keep it in place.

For details, see Microsoft's [.NET SDK overview](https://learn.microsoft.com/en-us/dotnet/core/sdk) and [global.json reference](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json).

### Configure Visual Studio Community 2026

Use the Visual Studio Installer to verify the installed edition and version, and confirm the **.NET desktop development** workload is selected. In Visual Studio, check **Help → About Microsoft Visual Studio**; use version 18.0 or later to support .NET 10 and C# 14. See the [Visual Studio 2026 release notes](https://learn.microsoft.com/en-us/visualstudio/releases/2026/release-notes) and Microsoft's [Community workload reference](https://learn.microsoft.com/en-us/visualstudio/install/workload-component-id-vs-community?view=visualstudio) for workload details.

### Verify Installation

Run these commands in PowerShell from the repository root:

```powershell
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes
```

- `dotnet --version` should report `10.0.405` from the repository root.
- `dotnet --list-sdks` should include `10.0.405`.
- `dotnet --list-runtimes` should include the .NET 10 runtime.

### Restore and Build

From the repository root, run the initial workflow in PowerShell:

```powershell
dotnet restore
dotnet build
dotnet test
```

- `dotnet restore` downloads the projects' NuGet dependencies.
- `dotnet build` builds the solution and its projects.
- `dotnet test` runs tests in the test projects.

The test projects currently contain no tests, so zero executed tests do not represent test coverage.

## Objectives and methodology

- Develop practical C# and .NET engineering skills through focused exercises and small, independently written examples.
- Reinforce understanding with automated tests, code review, refactoring, and verification against authoritative documentation.
- Build a condensed, technically accurate handbook that captures concepts, trade-offs, and references rather than reproducing course material.

For each topic, study the relevant course material, consult current official documentation, implement a small example, test its behavior, and summarize verified insights in the handbook. Keep exercises and their solutions separate from handbook explanations. Review progress at the end of each week; the roadmap is a guide rather than a fixed syllabus.

## Eight-week roadmap

| Week | Focus |
| --- | --- |
| 1 | C# language fundamentals: types, control flow, and methods |
| 2 | Object-oriented programming and design |
| 3 | Advanced C#: generics, delegates, events, and LINQ |
| 4 | .NET ecosystem, tooling, and data processing |
| 5 | Software architecture and maintainability |
| 6 | Asynchronous programming and concurrency |
| 7 | Automated testing and CI/CD |
| 8 | Professional development, review, and consolidation |

## Repository structure

- [src/](src/): production and learning projects grouped by subject: Fundamentals, OOP, AdvancedCSharp, DotNet, and DataProcessing.
- [tests/](tests/): xUnit projects for Fundamentals, AdvancedCSharp, and DataProcessing.
- [docs/](docs/): LaTeX handbook source, chapter skeletons, and supporting materials.
- [docs/chapters/](docs/chapters/): working materials organized by handbook topic.
- [docs/exercises/](docs/exercises/): weekly exercise materials; no solutions are provided initially.
- [docs/figures/](docs/figures/) and [docs/references.bib](docs/references.bib): shared illustrations and bibliography.
- [scripts/](scripts/): repository automation when needed.
- [CSharpTraining.sln](CSharpTraining.sln): solution containing all projects.

## Technology stack and prerequisites

- .NET SDK 10.0.405, configured in [global.json](global.json); the existing roll-forward policy permits a later compatible feature band if available.
- .NET 10 (`net10.0`), C# 14, SDK-style projects, and MSBuild.
- xUnit with the .NET test SDK; package versions are centrally managed in [Directory.Packages.props](Directory.Packages.props).
- Visual Studio 2026 Community with .NET development support, or the .NET CLI.
- Git, and a LaTeX distribution with standard packages for the handbook. A LaTeX installation is only needed to build the handbook.

## Build and test

From the repository root, using an available NuGet package source:

```sh
dotnet --version
dotnet restore
dotnet build
dotnet test
```

The Fundamentals test project covers the calculator, grade boundaries, and score-input validation. Other test projects may still have no tests; zero executed tests do not represent test coverage.

To build the handbook, install a LaTeX distribution with `pdflatex` on the PATH and the packages used by [docs/preamble.tex](docs/preamble.tex), such as TeX Live or MiKTeX. From the repository root, run in PowerShell:

```powershell
.\docs\MakeTex.ps1
```

The script produces `docs/main.pdf`. The first pass collects the table of contents and cross-reference information; the second incorporates it. On successful compilation, the script removes the main document's auxiliary files. The bibliography is a placeholder for future cited sources; no bibliography tool is required for the initial skeleton.

## Documentation conventions

Use English for source code, identifiers, comments, and documentation. Organize working notes by topic and exercises by week. Keep handbook chapters concise and technically accurate, distinguish language features from runtime behavior, and record relevant version assumptions. Prefer official Microsoft and language documentation for technical claims; add bibliographic references when sources are used. Write original explanations and examples, and do not reproduce course material. Store reusable figures in [docs/figures/](docs/figures/).

## Handbook

The handbook is an independently written, condensed reference for the roadmap topics. Chapter 01 now includes the first five language-fundamentals sections; later chapters remain in progress. The chapter organization can evolve as the learning project develops.

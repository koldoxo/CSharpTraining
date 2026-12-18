# CSharpTraining

A C# and .NET learning repository with focused example programs, xUnit tests, weekly exercises, and a concise technical handbook. It is developed alongside the Udemy course *Die komplette C# Masterclass* as independent practice and documentation; it is not an official course repository or a replacement for the course.

## Development environment

- Windows 64-bit, PowerShell, and Git.
- .NET 10 targeting `net10.0`, C# 14, and .NET SDK **10.0.405**.
- Visual Studio Community 2026 (18.0 or later) with .NET desktop development, or the .NET CLI.
- xUnit for unit tests. Install a LaTeX distribution with `pdflatex` only if building the handbook.

The SDK version is selected by [global.json](global.json). Install the SDK, not only the runtime. Verify the setup from the repository root:

```powershell
dotnet --version
dotnet --list-sdks
dotnet --list-runtimes
```

`dotnet --version` should report `10.0.405` at the repository root. The SDK includes the compiler, CLI, runtime, and build tools.

## Objectives and methodology

The learning workflow is **Learn → Implement → Test → Review → Document**. Study a topic and authoritative references, implement a focused example, verify behavior with tests or manual checks, review the result, then record concise and technically accurate insights in the handbook. Exercises remain separate from handbook explanations; the roadmap is a guide rather than a fixed syllabus.

## Eight-week roadmap

| Week | Focus | Status |
| --- | --- | --- |
| 1 | C# language fundamentals: first program, data types, methods, decisions, and loops | Completed |
| 2 | Object-oriented programming and design | Planned |
| 3 | Advanced C#: generics, delegates, events, and LINQ | Planned |
| 4 | .NET ecosystem, tooling, and data processing | Planned |
| 5 | Software architecture and maintainability | Planned |
| 6 | Asynchronous programming and concurrency | Planned |
| 7 | Automated testing and CI/CD | Planned |
| 8 | Professional development, review, and consolidation | Planned |

## Repository structure

- [src/](src/): learning projects grouped by subject. The five Chapter 01 programs are:

	| Program | Learning topics |
	| --- | --- |
	| [FirstProgram](src/Fundamentals/FirstProgram/) | Top-level entry point, console I/O, nullable input, whitespace handling, and interpolation |
	| [DataTypesExplorer](src/Fundamentals/DataTypesExplorer/) | Built-in types, inference, constants, conversions, division, precision, and formatting |
	| [CalculatorApp](src/Fundamentals/CalculatorApp/) | Methods, overloads, parameters, validation, dispatch, exceptions, and floating-point behavior |
	| [GradeEvaluation](src/Fundamentals/GradeEvaluation/) | Input validation, enums, decisions, patterns, grade boundaries, and separation of concerns |
	| [NumberGuessingGame](src/Fundamentals/NumberGuessingGame/) | Loop forms, validation, control flow, nested loops, and formatted output |
- [tests/](tests/): xUnit projects for Fundamentals, AdvancedCSharp, and DataProcessing; the Fundamentals tests cover calculator behavior, grade evaluation, and score validation.
- [docs/](docs/): LaTeX handbook source and build script. [main.tex](docs/main.tex) assembles the chapters; [preamble.tex](docs/preamble.tex) contains shared formatting; [MakeTex.ps1](docs/MakeTex.ps1) builds the PDF.
- [docs/chapters/](docs/chapters/): Chapter 01 is complete and split into five files under [chapter_01_language_fundamentals/](docs/chapters/chapter_01_language_fundamentals/). Chapters 02–08 currently contain chapter headings only.
- [docs/exercises/](docs/exercises/): weekly exercise directories.
- [docs/figures/](docs/figures/) and [docs/references.bib](docs/references.bib): shared figures and bibliography source.
- [CSharpTraining.sln](CSharpTraining.sln): solution containing the projects.

## Technology stack and prerequisites

- .NET SDK 10.0.405 (with the configured feature-band roll-forward), .NET 10 (`net10.0`), C# 14, and MSBuild.
- xUnit and the .NET test SDK; package versions are centrally managed in [Directory.Packages.props](Directory.Packages.props).
- Visual Studio 2026 Community with .NET development support, or the .NET CLI.
- LaTeX with `pdflatex` and the packages in [docs/preamble.tex](docs/preamble.tex) to build the handbook.

## Build and test

From the repository root, using PowerShell and an available NuGet package source:

```powershell
dotnet restore
dotnet build
dotnet test
```

To build the handbook PDF, run:

```powershell
.\docs\MakeTex.ps1
```

The script runs `pdflatex` twice to populate the table of contents and references, and produces [docs/main.pdf](docs/main.pdf). It removes the main document's auxiliary files after a successful build.

## Handbook

The independently written handbook uses English, concise explanations, original examples, and references to authoritative documentation. Chapter 01 — Language Fundamentals is complete with these sections, in order:

1. Your First C# Program
2. Data Types and Variables
3. Functions and Methods
4. Decisions
5. Loops

Chapters 02–08 are not yet documented beyond their chapter headings.

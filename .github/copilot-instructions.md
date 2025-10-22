# Copilot / AI agent instructions — Newsov

This repository is a small .NET 8 web API and core library that serves textual data from a filesystem data source and records simple provenance. Keep guidance concise and specific to what's discoverable in the codebase.

Key concepts (big picture)
- The app is a minimal ASP.NET Core Web API in `src/Newsov.Api/Program.cs` exposing a single GET `/data` endpoint. It resolves an `IDataProvider` and returns a `DataItem`.
- Core domain objects live in `src/Newsov.Core/`:
  - `DataItem` (content + `Provenance`)
  - `IDataProvider` (reading by source identifier)
  - `FileDataProvider` (reads `{source}.txt` from configured directory)
  - `ProvenanceService` (creates `Provenance` records with UTC timestamp)

Configuration and runtime
- `FileDataProvider` expects configuration key `DataSource:DirectoryPath` (see constructor). When running locally the project includes `appsettings.json` and `appsettings.Development.json` in `src/Newsov.Api/` and the compiled output in `bin/Debug/net8.0/`.
- The API default source name is `newbill` when query `source` is not provided.

Patterns and conventions
- DI: services are registered in `Program.cs`. `FileDataProvider` is registered as a singleton: builder.Services.AddSingleton<IDataProvider, FileDataProvider>();
- Error modes: `FileDataProvider.ReadData` throws `FileNotFoundException` for missing files; constructor throws `InvalidOperationException` if the configuration key is absent. Tests assert these behaviors.
- Tests use MSTest and Moq and live in `tests/Newsov.Core.Tests/`. Follow the existing style: small focused unit tests, arrange-act-assert, cleanup temp files in finally blocks.

Where to change behavior
- To add new providers (S3, HTTP, DB): implement `IDataProvider` and register it in `Program.cs` (swap or add configuration-driven resolution).
- To change provenance details: update `Provenance` and `ProvenanceService.Create`.

Build / test / debug
- This is a .NET solution. Typical commands (from repo root):
  - dotnet build
  - dotnet test
  - dotnet run --project src/Newsov.Api
- When running the API locally, ensure `DataSource:DirectoryPath` in `appsettings.json` or environment overrides points to a directory containing `{source}.txt` files (ex: `newbill.txt`).

Examples to reference in edits
- Use `FileDataProvider.ReadData(string source)` as canonical example for file-based IO and error handling.
- Use tests in `tests/Newsov.Core.Tests/` as examples for mocking `IConfiguration` and asserting exceptions.

Agent behavior rules (project-specific)
- Preserve the lightweight, explicit error-throwing behavior (don't silently swallow IO errors).
- Keep core types immutable records (`DataItem`, `Provenance`) unless a clear reason exists to refactor.
- Add unit tests for any new public behavior; follow MSTest + Moq patterns already present.
- When modifying configuration keys, update `appsettings.json` and tests that depend on them.

Files to read first (quick onboarding)
- `src/Newsov.Api/Program.cs`
- `src/Newsov.Core/FileDataProvider.cs`
- `src/Newsov.Core/IDataProvider.cs`
- `tests/Newsov.Core.Tests/FileDataProviderTests.cs`

If anything is ambiguous or needs a design decision (e.g., adding a new provider type or changing DI lifetime), ask a focused question instead of guessing.

---
If you'd like, I can also add a short README snippet for running the service locally or wire a configuration-driven provider factory.

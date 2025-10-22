Newsov — quick start

This small solution exposes a minimal ASP.NET Core Web API and a core library that reads textual data and records provenance.

Quick commands (PowerShell)

```powershell
# build the solution
dotnet build

# run tests
dotnet test

# run the API locally
dotnet run --project src/Newsov.Api

# create a sample data directory and file (ensure DataSource:DirectoryPath points here)
mkdir -Force C:\tmp\newsdata
Set-Content -Path C:\tmp\newsdata\newbill.txt -Value "Example content"
```

Example /explain usage (curl)

```powershell
# POST a raw string as JSON body to /explain
curl -X POST "http://localhost:5000/explain?explainMode=true" -H "Content-Type: application/json" -d '"This contains SSN and W-2"'
```

Notes

- `FileDataProvider` expects configuration key `DataSource:DirectoryPath` in `src/Newsov.Api/appsettings.json` or environment overrides.
- Tests use MSTest and Moq and live in `tests/Newsov.Core.Tests/`.

```powershell
# run API with environment override example
$env:DataSource__DirectoryPath = 'C:\tmp\newsdata'; dotnet run --project src/Newsov.Api
```

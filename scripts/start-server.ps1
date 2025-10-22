param(
    [string]$Url = 'http://localhost:5000',
    [string]$DataDir = 'C:\tmp\newsdata'
)

# Ensure data dir exists
if (-not (Test-Path $DataDir)) { New-Item -Path $DataDir -ItemType Directory -Force | Out-Null }

# Start server in new PowerShell window (build a safe command array)
$startCommands = @(
    "cd '$PSScriptRoot'",
    "cd ..",
    "`$env:DataSource__DirectoryPath = '$DataDir'",
    "dotnet run --project src/Newsov.Api --urls $Url"
)

Start-Process powershell -ArgumentList '-NoExit','-Command', ($startCommands -join '; ')
Write-Host "Started server (new window). URL: $Url, DataDir: $DataDir"

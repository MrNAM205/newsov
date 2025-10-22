# detect-system.ps1
#
# Gathers system hardware and software specifications and outputs them to a JSON file.
# This profile will be used to tailor the application's build and runtime configuration.

# Initialize a hashtable to store the machine profile.
$machineProfile = @{
    "timestamp"  = (Get-Date -Format "o")
    "hostname"   = $env:COMPUTERNAME
    "os"         = @{}
    "hardware"   = @{
        "cpu"    = @{}
        "memory" = @{}
        "gpu"    = @()
    }
    "runtimes"   = @{
        "dotnet" = @{}
        "python" = @{}
        "nodejs" = @{}
    }
}

# --- OS and Memory ---
# Get-ComputerInfo provides a rich, structured object for system details.
try {
    $computerInfo = Get-ComputerInfo
    $machineProfile.os = @{
        "productName"  = $computerInfo.OsProductName
        "version"      = $computerInfo.OsVersion
        "build"        = $computerInfo.OsBuildNumber
        "architecture" = $computerInfo.OsArchitecture
        "installDate"  = $computerInfo.OsInstallDate
    }
    $machineProfile.hardware.memory = @{
        "totalPhysicalMB" = [math]::Round($computerInfo.TotalPhysicalMemory / 1MB)
    }
} catch {
    $machineProfile.os.error = "Get-ComputerInfo failed: $($_.Exception.Message)"
}

# --- CPU ---
# WMIC is a reliable legacy tool for specific hardware queries.
try {
    $cpuInfo = Get-CimInstance -ClassName Win32_Processor
    $machineProfile.hardware.cpu = @{
        "name"              = $cpuInfo.Name.Trim()
        "cores"             = $cpuInfo.NumberOfCores
        "logicalProcessors" = $cpuInfo.NumberOfLogicalProcessors
    }
} catch {
    $machineProfile.hardware.cpu.error = "Get-CimInstance for CPU info failed: $($_.Exception.Message)"
}

# --- GPU ---
# Querying WMI/CIM for video controllers is more direct for scripting than parsing dxdiag output.
try {
    $gpuInfo = Get-CimInstance -ClassName Win32_VideoController
    foreach ($gpu in $gpuInfo) {
        $machineProfile.hardware.gpu += @{
            "name"          = $gpu.Name
            "driverVersion" = $gpu.DriverVersion
            "adapterRAM_MB" = if ($gpu.AdapterRAM) { [math]::Round($gpu.AdapterRAM / 1MB) } else { 0 }
        }
    }
} catch {
    $machineProfile.hardware.gpu = @{ "error" = "Get-CimInstance for GPU info failed: $($_.Exception.Message)" }
}

# --- .NET Runtimes ---
try {
    $dotnetSdks = & dotnet --list-sdks 2>&1 | Out-String
    $dotnetRuntimes = & dotnet --list-runtimes 2>&1 | Out-String
    if ($LASTEXITCODE -eq 0) {
        $machineProfile.runtimes.dotnet = @{
            "sdks"     = ($dotnetSdks -split '\r?\n' | Where-Object { $_ -ne '' })
            "runtimes" = ($dotnetRuntimes -split '\r?\n' | Where-Object { $_ -ne '' })
        }
    } else { throw "dotnet command failed." }
} catch {
    $machineProfile.runtimes.dotnet = @{ "error" = "Failed to get .NET info. Is the .NET SDK installed and in PATH?" }
}

# --- Python Runtime ---
try {
    $pythonVersion = & python --version 2>&1 | Out-String
    if ($LASTEXITCODE -eq 0) {
        $pipListOutput = & pip list --format=json 2>&1 | Out-String
        $machineProfile.runtimes.python = @{
            "version"  = $pythonVersion.Trim()
            "packages" = if ($LASTEXITCODE -eq 0) { $pipListOutput | ConvertFrom-Json } else { "pip command failed." }
        }
    } else { throw "python command failed." }
} catch {
    $machineProfile.runtimes.python = @{ "error" = "Failed to get Python info. Is Python installed and in PATH?" }
}

# --- Node.js Runtime ---
try {
    $nodeVersion = & node --version 2>&1 | Out-String
    $npmVersion = & npm --version 2>&1 | Out-String
    if ($LASTEXITCODE -eq 0) {
        $machineProfile.runtimes.nodejs = @{
            "nodeVersion" = $nodeVersion.Trim()
            "npmVersion"  = $npmVersion.Trim()
        }
    } else { throw "node command failed." }
} catch {
    $machineProfile.runtimes.nodejs = @{ "error" = "Failed to get Node.js info. Is Node.js installed and in PATH?" }
}

# --- Output ---
$jsonOutput = $machineProfile | ConvertTo-Json -Depth 5
$jsonOutput | Out-File -FilePath "machine-profile.json" -Encoding utf8

Write-Host "Machine profile saved to machine-profile.json"
Write-Host $jsonOutput

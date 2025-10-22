param(
    [string]$Url = 'http://localhost:5000',
    [string]$Body = 'This document references SSN and W-2'
)

$fullUri = "$Url/explain?explainMode=true"
$response = Invoke-RestMethod -Method Post -Uri $fullUri -ContentType 'application/json' -Body ('"' + $Body + '"')
$response | ConvertTo-Json -Depth 5

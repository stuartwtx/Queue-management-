# Give the server a moment to spin up and create the db
Start-Sleep -Seconds 3

$baseUrl = "http://localhost:5080"
$dept = "LAB"

Write-Host "=== JCRC Priority Queue Simulation ===" -ForegroundColor Cyan

# 1. Issue 3 Normal Tickets
Write-Host "1. Issuing 3 regular tickets for $dept..." -ForegroundColor Yellow
$n1 = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$dept`", `"isPriority`": false}"
Write-Host "   Issued: $($n1.queueNumber) (Priority: $($n1.isPriority))" -ForegroundColor Gray
Start-Sleep -Seconds 1

$n2 = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$dept`", `"isPriority`": false}"
Write-Host "   Issued: $($n2.queueNumber) (Priority: $($n2.isPriority))" -ForegroundColor Gray
Start-Sleep -Seconds 1

$n3 = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$dept`", `"isPriority`": false}"
Write-Host "   Issued: $($n3.queueNumber) (Priority: $($n3.isPriority))" -ForegroundColor Gray
Start-Sleep -Seconds 1

# 2. Issue 2 Emergency Tickets (Priority)
Write-Host "`n2. Issuing 2 emergency tickets for $dept..." -ForegroundColor Yellow
$e1 = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$dept`", `"isPriority`": true}"
Write-Host "   Issued: $($e1.queueNumber) (Priority: $($e1.isPriority))" -ForegroundColor Red
Start-Sleep -Seconds 1

$e2 = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$dept`", `"isPriority`": true}"
Write-Host "   Issued: $($e2.queueNumber) (Priority: $($e2.isPriority))" -ForegroundColor Red
Start-Sleep -Seconds 1

# 3. Call 5 times
Write-Host "`n3. Calling next patients (Expected: Emergency first, then Normal)..." -ForegroundColor Yellow

for ($counter = 1; $counter -le 5; $counter++) {
    $called = Invoke-RestMethod -Uri "$baseUrl/api/queue/next" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$dept`", `"counterNumber`": $counter}"
    
    $pString = if ($called.isPriority) { "EMERGENCY" } else { "NORMAL" }
    $pColor = if ($called.isPriority) { "Red" } else { "Green" }
    
    Write-Host "   [Call $counter] -> Counter $counter calls: $($called.queueNumber) ($pString) | Arrived: $($called.arrivalTimestamp)" -ForegroundColor $pColor
}

Write-Host "`n=== Simulation Complete ===" -ForegroundColor Cyan

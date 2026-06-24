# initial test cases
# Issue a ticket for Laboratory
Invoke-RestMethod -Uri "http://localhost:5128/api/queue/issue" -Method Post -ContentType "application/json" -Body '{"departmentCode": "LAB"}'

# Issue another ticket for Laboratory
Invoke-RestMethod -Uri "http://localhost:5128/api/queue/issue" -Method Post -ContentType "application/json" -Body '{"departmentCode": "LAB"}'

# Issue a ticket for Pharmacy
Invoke-RestMethod -Uri "http://localhost:5128/api/queue/issue" -Method Post -ContentType "application/json" -Body '{"departmentCode": "PHARM"}' 

# Call the next patient for Laboratory
Invoke-RestMethod -Uri "http://localhost:5128/api/queue/next" -Method Post -ContentType "application/json" -Body '{"departmentCode": "LAB", "counterNumber": 1}'

# Call the next patient for Pharmacy
Invoke-RestMethod -Uri "http://localhost:5128/api/queue/next" -Method Post -ContentType "application/json" -Body '{"departmentCode": "PHARM", "counterNumber": 1}'

#TEST CASE II

# Wait for server to fully initialize
Start-Sleep -Seconds 1

$baseUrl = "http://localhost:5080"
$department1 = "LAB"
$department2 = "PHARM"
$ticketCount = 50

Write-Host "=== Starting Simulation ===" -ForegroundColor Cyan
Write-Host "Issuing $ticketCount tickets for $department1..." -ForegroundColor Yellow

# Issue tickets for LAB
$labTickets = @()
for ($i = 1; $i -le $ticketCount; $i++) {
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$department1`"}"
        $labTickets += $response
    } catch {
        Write-Host "Error issuing ticket $i - $_" -ForegroundColor Red
    }
}
Write-Host "Successfully issued $ticketCount tickets for $department1. Range: $($labTickets[0].queueNumber) to $($labTickets[-1].queueNumber)" -ForegroundColor Green

Write-Host "Issuing $ticketCount tickets for $department2..." -ForegroundColor Yellow
# Issue tickets for PHARM
$pharmTickets = @()
for ($i = 1; $i -le $ticketCount; $i++) {
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/api/queue/issue" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$department2`"}"
        $pharmTickets += $response
    } catch {
        Write-Host "Error issuing ticket $i - $_" -ForegroundColor Red
    }
}
Write-Host "Successfully issued $ticketCount tickets for $department2. Range: $($pharmTickets[0].queueNumber) to $($pharmTickets[-1].queueNumber)" -ForegroundColor Green

# Wait a second
Start-Sleep -Seconds 1

Write-Host "`n=== Calling Next Patient Simulation (FIFO Priority Check) ===" -ForegroundColor Cyan
Write-Host "Calling 5 patients from $department1..." -ForegroundColor Yellow
for ($c = 1; $c -le 5; $c++) {
    $called = Invoke-RestMethod -Uri "$baseUrl/api/queue/next" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$department1`", `"counterNumber`": $c}"
    Write-Host "Called: $($called.queueNumber) to Counter $c (Arrival time: $($called.arrivalTimestamp))" -ForegroundColor Green
}

Write-Host "`nCalling 5 patients from $department2..." -ForegroundColor Yellow
for ($c = 1; $c -le 5; $c++) {
    $called = Invoke-RestMethod -Uri "$baseUrl/api/queue/next" -Method Post -ContentType "application/json" -Body "{`"departmentCode`": `"$department2`", `"counterNumber`": $c}"
    Write-Host "Called: $($called.queueNumber) to Counter $c (Arrival time: $($called.arrivalTimestamp))" -ForegroundColor Green
}

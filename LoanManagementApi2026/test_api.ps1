$apiUrl = "http://localhost:5123/api"

Write-Host "Starting API..."
$process = Start-Process dotnet -ArgumentList "run --urls=$($apiUrl.Replace('/api','')) -v q" -RedirectStandardOutput api_log.txt -RedirectStandardError api_err.txt -PassThru -NoNewWindow
Start-Sleep -Seconds 7

try {
    Write-Host "Testing Login as Admin..."
    $adminLogin = Invoke-RestMethod -Uri "$apiUrl/Auth/Login" -Method Post -ContentType "application/json" -Body '{"email":"admin@gmail.com","password":"admin123"}'
    
    if ($adminLogin.Token) {
        Write-Host "✅ Admin Login SUCCESS"
        $adminHeader = @{ Authorization = "Bearer $($adminLogin.Token)" }
    } else {
        Write-Host "❌ Admin Login FAILED"
    }

    Write-Host "Testing GET /Admin/Customers..."
    $customers = Invoke-RestMethod -Uri "$apiUrl/Admin/Customers" -Method Get -Headers $adminHeader
    Write-Host "✅ GET Customers SUCCESS. Found $($customers.Count) customers."

    Write-Host "Testing POST /Admin/FeedbackQuestion..."
    $qBody = '{"questionText":"How easy was it to apply for a loan?"}'
    $addQ = Invoke-RestMethod -Uri "$apiUrl/Admin/FeedbackQuestion" -Method Post -Headers $adminHeader -ContentType "application/json" -Body $qBody
    Write-Host "✅ POST FeedbackQuestion SUCCESS. Result: $($addQ.Message)"

    Write-Host "Testing Login as Customer..."
    $custLogin = Invoke-RestMethod -Uri "$apiUrl/Auth/Login" -Method Post -ContentType "application/json" -Body '{"email":"customer@gmail.com","password":"cust123"}'
    
    if ($custLogin.Token) {
        Write-Host "✅ Customer Login SUCCESS"
        $custHeader = @{ Authorization = "Bearer $($custLogin.Token)" }
    }

    Write-Host "Testing POST /Customer/ApplyLoan..."
    $loanBody = '{"loanType":"Car Loan","amount":50000,"duration":60}'
    $applyLoan = Invoke-RestMethod -Uri "$apiUrl/Customer/ApplyLoan" -Method Post -Headers $custHeader -ContentType "application/json" -Body $loanBody
    Write-Host "✅ ApplyLoan SUCCESS. Result: $($applyLoan.Message)"
    
    Write-Host "Testing GET /Customer/LoanRequests..."
    $loanRequests = Invoke-RestMethod -Uri "$apiUrl/Customer/LoanRequests" -Method Get -Headers $custHeader
    Write-Host "✅ GET LoanRequests SUCCESS. Found $($loanRequests.Count) requests."

} catch {
    Write-Host "❌ Error: $_"
} finally {
    Write-Host "Stopping API..."
    Stop-Process -Id $process.Id -Force
}

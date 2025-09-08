# Test admin login with your credentials
$loginBody = @{
    email = "admin@gmail.com"
    password = "admin123"
} | ConvertTo-Json

Write-Host "Testing admin login..."
Write-Host "Request body: $loginBody"

try {
    $loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/admin/login" -Method POST -Body $loginBody -ContentType "application/json"
    Write-Host "Login successful!"
    Write-Host "Token: $($loginResponse.token)"
    Write-Host "User: $($loginResponse.user | ConvertTo-Json)"
    
    # Test a protected endpoint
    $headers = @{
        "Authorization" = "Bearer $($loginResponse.token)"
        "Content-Type" = "application/json"
    }
    
    Write-Host "`nTesting protected endpoint (GET categories)..."
    $categoriesResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/categories" -Method GET -Headers $headers
    Write-Host "Categories endpoint successful!"
    Write-Host "Response: $($categoriesResponse | ConvertTo-Json)"
    
} catch {
    Write-Host "Error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response body: $responseBody"
    }
}


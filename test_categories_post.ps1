# Test categories POST endpoint
$loginBody = @{
    email = "admin@gmail.com"
    password = "admin123"
} | ConvertTo-Json

Write-Host "Testing categories POST endpoint..."

try {
    # First, get the JWT token
    $loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/admin/login" -Method POST -Body $loginBody -ContentType "application/json"
    $token = $loginResponse.token
    Write-Host "✅ Login successful! Token obtained."
    Write-Host "User role: $($loginResponse.user.role)"
    
    # Test POST categories with JWT token
    $headers = @{
        "Authorization" = "Bearer $token"
        "Content-Type" = "application/json"
    }
    
    $categoryBody = @{
        name = "Test Category"
        description = "Test category created via API"
        displayOrder = 10
    } | ConvertTo-Json
    
    Write-Host "`nTesting POST /api/categories..."
    Write-Host "Request body: $categoryBody"
    
    $postResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/categories" -Method POST -Body $categoryBody -Headers $headers
    Write-Host "✅ POST successful!"
    Write-Host "Response: $($postResponse | ConvertTo-Json)"
    
} catch {
    Write-Host "❌ Error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $statusCode = $_.Exception.Response.StatusCode
        Write-Host "Status Code: $statusCode"
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response body: $responseBody"
    }
}


$body = @{
    email = "test@example.com"
    password = "test123"
} | ConvertTo-Json

Write-Host "Testing API endpoint: http://localhost:5000/api/auth/admin/login"
Write-Host "Request body: $body"

try {
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/admin/login" -Method POST -Body $body -ContentType "application/json"
    Write-Host "Success: $($response | ConvertTo-Json)"
} catch {
    Write-Host "Error: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response body: $responseBody"
    }
}

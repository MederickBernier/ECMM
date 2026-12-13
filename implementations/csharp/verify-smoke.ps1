$ErrorActionPreference = "Stop"

Write-Host "ECMM-MFC — Application Smoke Test"

$output = dotnet run `
    --project src/ECMM.Host/ECMM.Host.csproj `
    --configuration Debug

if ($LASTEXITCODE -ne 0) {
    throw "Application execution failed."
}

$text = $output -join "`n"

if ($text -notmatch "Order created successfully") {
    throw "Expected order creation message was not found."
}

if ($text -notmatch "Total price:") {
    throw "Expected total price was not found."
}

Write-Host "Smoke test passed."
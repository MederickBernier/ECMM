param(
    [ValidateSet("Fast", "Standard", "Full")]
    [string]$Level = "Standard"
)

$ErrorActionPreference = "Stop"

$solution = Join-Path $PSScriptRoot "ECMM.slnx"

Write-Host ""
Write-Host "ECMM-MFC Verification"
Write-Host "Level: $Level"
Write-Host ""

function Invoke-Dotnet {
    param(
        [string[]]$Arguments
    )

    & dotnet @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed."
    }
}

switch ($Level) {
    "Fast" {
        Invoke-Dotnet @(
            "build",
            $solution,
            "-c",
            "Debug"
        )

        Invoke-Dotnet @(
            "test",
            $solution,
            "-c",
            "Debug",
            "--no-build"
        )
    }

    "Standard" {
        Invoke-Dotnet @(
            "build",
            $solution,
            "-c",
            "Debug"
        )

        Invoke-Dotnet @(
            "test",
            $solution,
            "-c",
            "Debug",
            "--no-build"
        )

        & (Join-Path $PSScriptRoot "verify-smoke.ps1")

        if ($LASTEXITCODE -ne 0) {
            throw "Smoke verification failed."
        }
    }

    "Full" {
        Invoke-Dotnet @(
            "build",
            $solution,
            "-c",
            "Debug"
        )

        Invoke-Dotnet @(
            "test",
            $solution,
            "-c",
            "Debug",
            "--no-build"
        )

        & (Join-Path $PSScriptRoot "verify-smoke.ps1")

        Write-Host "Extended verification is not configured yet."
    }
}

Write-Host ""
Write-Host "ECMM-MFC verification passed."
[CmdletBinding()]
param(
    [string]$OutputDirectory = (Join-Path $PSScriptRoot 'dist')
)

$ErrorActionPreference = 'Stop'
$compilerCandidates = @(
    (Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe')
    (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe')
)
$compiler = $compilerCandidates |
    Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } |
    Select-Object -First 1

if (-not $compiler) {
    throw 'The .NET Framework C# compiler (csc.exe) could not be found.'
}

$sourceDirectory = Join-Path $PSScriptRoot 'src'
$outputPath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
[IO.Directory]::CreateDirectory($outputPath) | Out-Null
$executable = Join-Path $outputPath '连点器.exe'
$icon = Join-Path $sourceDirectory 'click.ico'
$manifest = Join-Path $sourceDirectory 'Clicker.manifest'

$compilerArguments = @(
    '/nologo'
    '/target:winexe'
    '/platform:anycpu'
    '/optimize+'
    '/codepage:65001'
    '/warnaserror'
    '/reference:System.Windows.Forms.dll'
    '/reference:System.Drawing.dll'
    "/win32icon:$icon"
    "/win32manifest:$manifest"
    "/out:$executable"
    (Join-Path $sourceDirectory 'Clicker.cs')
    (Join-Path $sourceDirectory 'NativeInput.cs')
)

& $compiler @compilerArguments
if ($LASTEXITCODE -ne 0) {
    throw "Build failed with compiler exit code $LASTEXITCODE."
}

Write-Output $executable

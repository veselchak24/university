param(
    [string]$GplexPath = ".\gplex.exe"
)

$ErrorActionPreference = "Stop"
$toolPath = if ([System.IO.Path]::IsPathRooted($GplexPath)) {
    $GplexPath
}
else {
    Join-Path $PSScriptRoot $GplexPath
}
$tool = Resolve-Path -LiteralPath $toolPath -ErrorAction SilentlyContinue
if (-not $tool) {
    throw "Не найден GPLex. Укажите путь: .\generateScanner.ps1 -GplexPath <путь-к-Gplex.dll-или-exe>"
}

$outputPath = Join-Path $PSScriptRoot "build\SimpleLex.cs"
$lexPath = Join-Path $PSScriptRoot "SimpleLex.lex"
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $outputPath) | Out-Null

if ($tool.Path.EndsWith(".dll", [StringComparison]::OrdinalIgnoreCase)) {
    & dotnet $tool.Path /noParser "/out:$outputPath" $lexPath
}
else {
    & $tool.Path /noParser "/out:$outputPath" $lexPath
}

if ($LASTEXITCODE -ne 0) {
    throw "GPLex завершился с кодом $LASTEXITCODE"
}

if (-not (Test-Path -LiteralPath $outputPath)) {
    throw "GPLex не создал build\SimpleLex.cs"
}

$generatedSource = Get-Content -Raw -LiteralPath $outputPath
$generatedSource = $generatedSource -replace '(?m)^(\s*)public ScanBuff Buffer', '$1internal ScanBuff Buffer'
Set-Content -LiteralPath $outputPath -Value $generatedSource -Encoding utf8

dotnet build (Join-Path $PSScriptRoot "MPK.Task3.csproj")

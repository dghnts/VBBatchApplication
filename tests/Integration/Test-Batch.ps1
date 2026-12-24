#requires -Version 7.0
# Run an isolated copy with a private LocalDB catalog and temporary input/output.
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$source = Resolve-Path "$PSScriptRoot/../../src/Batch"
$id = [guid]::NewGuid().ToString('N')
$db = "BatchTest_$id"
$server = '(localdb)\MSSQLLocalDB'
$work = New-Item -ItemType Directory (Join-Path ([IO.Path]::GetTempPath()) $db)
$root = Join-Path $work.FullName 'bin/Release/net481/data'
$exe = Join-Path $work.FullName 'bin/Release/net481/VBSampleApp.Batch.exe'
function Invoke-TestSql([string]$query, [string]$catalog = $db) {
    $result = sqlcmd -S $server -E -b -d $catalog -h -1 -W -Q "SET NOCOUNT ON; $query"
    if ($LASTEXITCODE) { throw "$result" }
    return ($result -join '').Trim()
}
function Assert-BatchExit([int]$expected, [string[]]$arguments) {
    $output = & $exe @arguments 2>&1
    if ($LASTEXITCODE -ne $expected) { throw "$arguments exited $LASTEXITCODE instead of $expected. $output" }
}
function Assert-RowCount([int]$count) {
    if ((Invoke-TestSql 'SELECT COUNT(*) FROM dbo.Receipts') -ne "$count") { throw "Expected $count receipts" }
}
try {
    Get-ChildItem $source -Exclude bin,obj | Copy-Item -Destination $work.FullName -Recurse
    $paths = Join-Path $work.FullName 'Infrastructure/AppPaths.vb'
    $code = Get-Content $paths -Raw
    $old = 'Path.Combine(localAppData, "VBSampleApp")'
    if (!$code.Contains($old)) { throw 'Cannot isolate application paths' }
    $code.Replace($old, 'Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data")') | Set-Content $paths
    dotnet build "$work/Batch.vbproj" -c Release -v:q
    if ($LASTEXITCODE) { throw 'Build failed' }
    [xml]$config = Get-Content "$exe.config" -Raw
    $setting = $config.configuration.connectionStrings.add
    $setting.connectionString = ''
    $config.Save("$exe.config")
    Assert-BatchExit 0 '--help'
    Assert-BatchExit 2 '--unknown'
    Assert-BatchExit 2 '--export-corrections'
    Assert-BatchExit 0 '--create-template'
    $template = "$root/receipt-template.csv"
    $header = (Get-Content $template -Raw).TrimEnd()
    'keep' | Set-Content $template
    Assert-BatchExit 0 '--create-template'
    if ((Get-Content $template) -ne 'keep') { throw 'Overwrote existing template' }

    $setting.connectionString = "Data Source=$server;Initial Catalog=$db;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
    $config.Save("$exe.config")
    Assert-BatchExit 0 '--show-options'
    Assert-BatchExit 0 '--run'
    $summary = "$root/Output/monthly_summary.csv"
    if (@(Get-Content $summary).Count -ne 1) { throw 'Expected header only' }
    $line = ',2024-02-29,"A, ""B""",100,,'
    $header,'bad' | Set-Content "$root/Input/a.csv" -Encoding utf8BOM
    $header,$line | Set-Content "$root/Input/b.csv" -Encoding utf8BOM
    Assert-BatchExit 1 '--run'
    Assert-RowCount 1
    if ((Get-Content $summary)[1] -ne '2024-02,100') { throw 'Wrong total' }
    Assert-BatchExit 1 '--run'
    Remove-Item -LiteralPath "$root/Input/a.csv"
    Copy-Item "$root/Processed/b.csv" "$root/Input/b.csv"
    Assert-BatchExit 0 '--run'
    Assert-RowCount 1
    if (@(Get-ChildItem "$root/Processed/b*.csv").Count -ne 2) { throw 'Name collision' }
    $export = "$root/corrections.csv"
    Assert-BatchExit 0 @('--export-corrections', $export)
    $csv = Get-Content $export -Raw
    if (!$csv.Contains($line)) { throw 'CSV quoting' }
    $csv.Replace(',100,,',',321,,') | Set-Content "$root/Input/c.csv" -Encoding utf8BOM -NoNewline
    Assert-BatchExit 0 '--run'
    Assert-RowCount 1
    if ((Get-Content $summary)[1] -ne '2024-02,321') { throw 'Correction failed' }

    # Fail the second insert. Both the first insert and Imported status must roll back.
    Invoke-TestSql 'ALTER TABLE dbo.Receipts ADD CONSTRAINT Reject42 CHECK (TotalAmount <> 42)'
    $header,$line,',2024-03-01,X,42,,' | Set-Content "$root/Input/d.csv" -Encoding utf8BOM
    $header | Set-Content "$root/Input/e.csv" -Encoding utf8BOM
    Assert-BatchExit 1 '--run'
    Assert-RowCount 1
    if (!(Test-Path "$root/Input/e.csv")) { throw 'Did not stop after failure' }
    if ((Invoke-TestSql "SELECT Status FROM dbo.ImportedFiles WHERE FileName='d.csv'") -ne 'SystemFailure') { throw 'Rollback failed' }
    Invoke-TestSql 'ALTER TABLE dbo.Receipts DROP CONSTRAINT Reject42'
    Assert-BatchExit 0 '--run'
    Assert-RowCount 3

    # A directory at the target path blocks the move after commit.
    $null = New-Item -ItemType Directory "$root/Processed/f.csv"
    $header,',2024-03-02,X,99,,' | Set-Content "$root/Input/f.csv" -Encoding utf8BOM
    Assert-BatchExit 1 '--run'
    Assert-RowCount 4
    Remove-Item -LiteralPath "$root/Processed/f.csv"
    Assert-BatchExit 0 '--run'
    Assert-RowCount 4
    if (!(Test-Path "$root/Processed/f.csv" -PathType Leaf)) { throw 'Retry failed' }
    # Two processes with separate input directories share the same test catalog.
    $other = Join-Path $work.FullName 'second'
    $null = New-Item -ItemType Directory $other
    Get-ChildItem (Split-Path $exe) -Exclude data | Copy-Item -Destination $other -Recurse
    $exe2 = Join-Path $other 'VBSampleApp.Batch.exe'
    Assert-BatchExit 0 '--run'
    $null = New-Item -ItemType Directory "$other/data/Input"
    $header,',2024-03-02,X,77,,' | Set-Content "$root/Input/g.csv" -Encoding utf8BOM
    Copy-Item "$root/Input/g.csv" "$other/data/Input/g.csv"
    $first = Start-Process $exe -ArgumentList '--run' -WindowStyle Hidden -PassThru
    $second = Start-Process $exe2 -ArgumentList '--run' -WindowStyle Hidden -PassThru
    $first.WaitForExit()
    $second.WaitForExit()
    if ($first.ExitCode -or $second.ExitCode) { throw 'Concurrent batch failed' }
    Assert-RowCount 5

    $before = Get-Content $summary -Raw
    $lock = [IO.File]::Open($summary, 'Open', 'Read', 'None')
    try { Assert-BatchExit 1 '--run' } finally { $lock.Dispose() }
    if ((Get-Content $summary -Raw) -ne $before -or (Get-ChildItem "$root/Output/*.tmp")) {
        throw 'Failed replacement changed existing summary or leaked a temporary file'
    }
    Write-Host 'Batch integration OK'
} finally {
    if ($db -match '^BatchTest_[a-f0-9]{32}$') {
        Invoke-TestSql "IF DB_ID('$db') IS NOT NULL DROP DATABASE [$db]" 'master'
        if ($work.FullName -eq (Join-Path ([IO.Path]::GetTempPath()) $db)) {
            Remove-Item -LiteralPath $work.FullName -Recurse -Force
        }
    }
}

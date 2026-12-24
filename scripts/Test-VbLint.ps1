#requires -Version 7.0
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$fixture = New-Item -ItemType Directory (Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid()))
try {
    $targets = (Resolve-Path "$PSScriptRoot/../Directory.Build.targets").Path
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net`$(NETCoreSdkVersion.Split('.')[0]).0</TargetFramework>
    <OptionStrict>On</OptionStrict>
    <OptionExplicit>On</OptionExplicit>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <Import Project="$targets" />
</Project>
"@ | Set-Content "$fixture/Fixture.vbproj"
    @"
Public Class SampleTests
    Public Sub Example()
        If True Then
            While False
                If True Then
                    If True Then Return
                End If
            End While
        End If
    End Sub
End Class
"@ | Set-Content "$fixture/Sample.vb"
    $output = dotnet build $fixture.FullName 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0 -or $output -notmatch 'warning VB204') { throw $output }

    @"
Public Class SampleTests
    <TestMethod>
    Public Sub Invalid()
        Dim Bad = 1
    End Sub
End Class
"@ | Set-Content "$fixture/Sample.vb"
    $output = dotnet build $fixture.FullName --no-restore 2>&1 | Out-String
    if ($LASTEXITCODE -eq 0) { throw 'Expected lint failure' }
    foreach ($id in 'VB104', 'VB106', 'VB107') {
        if ($output -notmatch "error $id") { throw $output }
    }
    Write-Host 'VB lint checks passed'
} finally {
    if ($fixture.Parent.FullName -eq [IO.Path]::TrimEndingDirectorySeparator([IO.Path]::GetTempPath()) -and
        $fixture.Name -as [guid]) {
        Remove-Item -LiteralPath $fixture.FullName -Recurse -Force
    }
}
exit 0

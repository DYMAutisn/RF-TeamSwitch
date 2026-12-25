param([string]$Dotnet='H:\dotnet\dotnet.exe')
$ErrorActionPreference='Stop'
if(!(Test-Path $Dotnet)){$Dotnet=(Get-Command dotnet.exe).Source}
$dir=Join-Path $env:TEMP ([guid]::NewGuid().ToString())
mkdir $dir|Out-Null
try {
 $base=Split-Path $Dotnet
 $refs=Get-ChildItem "$base\packs\Microsoft.NETCore.App.Ref\8.*\ref\net8.0\*.dll"|group Name|%{'/r:'+$_.Group[0].FullName}
 & $Dotnet "$base\sdk\8.0.428\Roslyn\bincore\csc.dll" /nologo /nostdlib+ "/out:$dir\Check.dll" $refs "$PSScriptRoot\src\Transfer.cs" "$PSScriptRoot\tests\Check.cs"
 if($LASTEXITCODE){throw 'Test build failed'}
 '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}'|Set-Content "$dir\Check.runtimeconfig.json" -Encoding Ascii
 & $Dotnet "$dir\Check.dll"
 if($LASTEXITCODE){throw 'Test failed'}
} finally {Remove-Item -LiteralPath $dir -Recurse -Force}


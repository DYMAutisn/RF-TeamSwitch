param([string]$Game='C:\steam\steamapps\common\Ravenfield',[string]$Dotnet='H:\dotnet\dotnet.exe')
$ErrorActionPreference='Stop'
if(!(Test-Path $Dotnet)){$Dotnet=(Get-Command dotnet.exe).Source}
$csc=Join-Path (Split-Path $Dotnet) 'sdk\8.0.428\Roslyn\bincore\csc.dll'
$m=Join-Path $Game 'ravenfield_Data\Managed'
$refs=@("/r:$Game\BepInEx\core\BepInEx.dll")
foreach($x in 'mscorlib','System','System.Core','netstandard','Assembly-CSharp','UnityEngine','UnityEngine.CoreModule','UnityEngine.UI','UnityEngine.TextRenderingModule','UnityEngine.UIModule'){$refs+="/r:$m\$x.dll"}
$out=Join-Path $PSScriptRoot 'dist\BepInEx\plugins\TeamSwitch'
New-Item -ItemType Directory -Force $out|Out-Null
$files='Plugin','Transfer','TranslatorFont'|%{Join-Path $PSScriptRoot "src\$_.cs"}
& $Dotnet $csc /nologo /noconfig /nostdlib+ /target:library /deterministic+ /optimize+ "/out:$out\TeamSwitch.dll" $refs $files
if($LASTEXITCODE){throw 'Build failed'}


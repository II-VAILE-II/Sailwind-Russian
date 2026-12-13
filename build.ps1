param(
    [Parameter(Mandatory=$true)][string]$Game,
    [string]$Python='python',
    [string]$Dotnet='dotnet',
    [string]$Loader,
    [string]$Notices
)
$ErrorActionPreference='Stop'
$Game=(Resolve-Path -LiteralPath $Game).Path
if(!$Loader){$Loader=$Game}
$loaderCore=Join-Path $Loader 'BepInEx\core'
$managed=Join-Path $Game 'Sailwind_Data\Managed'
$src=Join-Path $PSScriptRoot 'src'
$out=Join-Path $PSScriptRoot 'out'
$bep=Join-Path $out 'mod\BepInEx'
$core=Join-Path $bep 'core'
$plugin=Join-Path $bep 'plugins\SailwindRU'
$patch=Join-Path $bep 'patchers'
foreach($folder in $core,$plugin,$patch){[IO.Directory]::CreateDirectory($folder)|Out-Null}
$sdk=& $Dotnet --list-sdks | Where-Object {$_ -match '^\d+\.\d+\.\d+ \[.+\]$'} | Select-Object -Last 1
if($sdk -notmatch '^(\S+) \[(.+)\]$'){throw 'Install a .NET SDK'}
$csc=Join-Path $Matches[2] "$($Matches[1])\Roslyn\bincore\csc.dll"
function New-Reference([string]$file){'/reference:'+$file}
$refs=@('mscorlib','netstandard','System','System.Core','UnityEngine','UnityEngine.CoreModule','UnityEngine.TextRenderingModule','UnityEngine.ImageConversionModule','UnityEngine.IMGUIModule','UnityEngine.UI','UnityEngine.TextCoreModule') | ForEach-Object { New-Reference (Join-Path $managed ($_+'.dll')) }
$argsBase=@('/nologo','/nostdlib+','/target:library','/optimize+','/deterministic+','/utf8output')
$runtime=Join-Path $core 'Sailwind.Russian.Core.dll'
& $Dotnet $csc @argsBase @refs ("/out:"+$runtime) "$src\Dictionary.cs" "$src\View.cs" "$src\BookArt.cs"
if ($LASTEXITCODE){throw 'Runtime compilation failed'}
& $Dotnet $csc @argsBase @refs (New-Reference $runtime) (New-Reference "$loaderCore\BepInEx.dll") ("/out:$plugin\Sailwind.Russian.dll") "$src\Plugin.cs"
if ($LASTEXITCODE){throw 'Plugin compilation failed'}
& $Dotnet $csc @argsBase @refs (New-Reference "$loaderCore\Mono.Cecil.dll") ("/out:$patch\Sailwind.Russian.Patcher.dll") "$src\Patcher.cs"
if ($LASTEXITCODE){throw 'Patcher compilation failed'}
foreach($script in 'pack.py','books.py'){
    & $Python -X utf8 "$PSScriptRoot\tools\$script"
    if($LASTEXITCODE){throw $script}
}
& $Python -X utf8 "$PSScriptRoot\tools\release.py" $Loader $Notices
if($LASTEXITCODE){throw 'Packaging failed'}

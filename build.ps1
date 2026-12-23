param([string]$SimHubPath = 'C:\Program Files (x86)\SimHub')
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = $PSScriptRoot
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'
$wpf = Join-Path $framework 'WPF'
$output = Join-Path $root 'bin'
New-Item -ItemType Directory -Path $output -Force | Out-Null
$references = @('GameReaderCommon.dll','SimHub.Plugins.dll','SimHub.Logging.dll','log4net.dll','SharpDX.dll','SharpDX.DirectInput.dll') | ForEach-Object {
 $path = Join-Path $SimHubPath $_
 if(!(Test-Path -LiteralPath $path)){throw "Missing SimHub reference: $path"}
 '/reference:' + $path
}
$references += @('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll') | ForEach-Object { '/reference:' + (Join-Path $wpf $_) }
$references += '/reference:' + (Join-Path $framework 'System.Xaml.dll')
$sources = @('src\SyncLogic.cs','src\Settings.cs','src\Plugin.cs') | ForEach-Object { Join-Path $root $_ }
& $compiler /nologo /target:library /platform:anycpu ('/out:'+(Join-Path $output 'SimRig.LmuIgnition.dll')) @references @sources
if($LASTEXITCODE -ne 0){throw 'Plugin build failed.'}
& $compiler /nologo ('/out:'+(Join-Path $output 'EntryTests.exe')) (Join-Path $root 'src\SyncLogic.cs') (Join-Path $root 'tests\EntryTests.cs')
if($LASTEXITCODE -ne 0){throw 'Entry test build failed.'}
& (Join-Path $output 'EntryTests.exe')
if($LASTEXITCODE -ne 0){throw 'Entry tests failed.'}
& $compiler /nologo ('/out:'+(Join-Path $output 'SettingsTests.exe')) (Join-Path $root 'src\Settings.cs') (Join-Path $root 'tests\SettingsTests.cs')
if($LASTEXITCODE -ne 0){throw 'Settings test build failed.'}
& (Join-Path $output 'SettingsTests.exe')
if($LASTEXITCODE -ne 0){throw 'Settings tests failed.'}
$package = Join-Path $root 'dist\LMU-Ignition-Sync-0.1.0-test'
New-Item -ItemType Directory -Path $package -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $output 'SimRig.LmuIgnition.dll') -Destination $package -Force
foreach($name in @('README.md','LICENSE','BRANDING.md')) {Copy-Item -LiteralPath (Join-Path $root $name) -Destination $package -Force}
Copy-Item -LiteralPath (Join-Path $root 'docs') -Destination $package -Recurse -Force
Copy-Item -LiteralPath (Join-Path $root 'assets') -Destination $package -Recurse -Force
$zip = Join-Path $root 'dist\LMU-Ignition-Sync-0.1.0-test.zip'
Compress-Archive -Path (Join-Path $package '*') -DestinationPath $zip -Force
Get-FileHash -LiteralPath $zip

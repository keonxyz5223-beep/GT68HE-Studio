$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force release | Out-Null
$fx='C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
& "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /win32icon:assets\KZZI.ico /out:release\KZZI-Hub-6.0.exe /r:System.Web.Extensions.dll /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll "/r:$fx\WPF\WindowsBase.dll" "/r:$fx\WPF\PresentationCore.dll" "/r:$fx\WPF\PresentationFramework.dll" src\*.cs
if($LASTEXITCODE){exit 1}
& "$fx\csc.exe" /nologo /main:Offline /platform:x64 /optimize+ /win32icon:assets\KZZI.ico /out:release\Offline.exe /r:System.Web.Extensions.dll /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll "/r:$fx\WPF\WindowsBase.dll" "/r:$fx\WPF\PresentationCore.dll" "/r:$fx\WPF\PresentationFramework.dll" src\*.cs tests\Offline.cs
if($LASTEXITCODE){exit 1}
& .\release\Offline.exe --test
if($LASTEXITCODE){exit 1}
$test=Start-Process .\release\KZZI-Hub-6.0.exe -ArgumentList '--test' -PassThru -Wait
"UI test exit $($test.ExitCode)"
exit $test.ExitCode

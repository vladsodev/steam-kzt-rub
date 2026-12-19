$ErrorActionPreference='Stop'
$runtime='.millennium\runtime.zip'
if(!(Test-Path $runtime)){
    New-Item -ItemType Directory -Force .millennium | Out-Null
    Invoke-WebRequest 'https://github.com/SteamClientHomebrew/Millennium/releases/download/v3.7.0/millennium-v3.7.0-windows-x86_64.zip' -OutFile $runtime
}
if((Get-FileHash $runtime).Hash -ne 'D85EFC841FA92780823CC9C58D2041667D440E86A61857A231F9AF329C04C31C'){throw 'Invalid runtime hash'}
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$options=@('/nologo','/optimize+','/platform:x64','/r:System.IO.Compression.dll','/r:System.Web.Extensions.dll','/resource:.millennium\runtime.zip,runtime','/resource:dist\local.steam.kzt-rub.star,plugin','/resource:installer\Millennium-LICENSE.txt,license')
& $compiler @options /target:exe /main:Tests /out:.millennium\check.exe installer\Setup.cs installer\Tests.cs
if($LASTEXITCODE){throw 'Compile error'}
& .\.millennium\check.exe
if($LASTEXITCODE){throw 'Test failure'}
& $compiler @options /target:winexe /win32manifest:installer\app.manifest /out:dist\Steam-KZT-RUB-Setup.exe installer\Setup.cs
if($LASTEXITCODE){throw 'Build failed'}

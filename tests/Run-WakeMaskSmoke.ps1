$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$out = Join-Path ([IO.Path]::GetTempPath()) ('fct-wake-host-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $out | Out-Null
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -latest -products '*' -find 'MSBuild\Current\Bin\Roslyn\csc.exe' | Select-Object -First 1
if (!$compiler) { throw 'Visual Studio C# compiler not found' }
Copy-Item -Path (Join-Path $repo 'FCT\bin\Debug\*.dll') -Destination $out
& $compiler /nologo /target:exe "/out:$out\WakeMaskSmoke.exe" "/reference:$out\Common.dll" (Join-Path $PSScriptRoot 'WakeMaskSmoke.cs')
if ($LASTEXITCODE) { throw 'Wake mask smoke host build failed' }
Push-Location $out
try { & '.\WakeMaskSmoke.exe'; if ($LASTEXITCODE) { throw 'Wake mask smoke failed' } }
finally { Pop-Location }

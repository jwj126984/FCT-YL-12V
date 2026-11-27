$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$out = Join-Path ([IO.Path]::GetTempPath()) ('fct-log-host-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $out | Out-Null
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$compiler = & $vswhere -latest -products '*' -find 'MSBuild\Current\Bin\Roslyn\csc.exe' | Select-Object -First 1
if (!$compiler) { throw 'Visual Studio C# compiler not found' }
$nlog = Join-Path $repo 'packages\NLog.5.4.0\lib\net46\NLog.dll'
$json = Join-Path $repo 'packages\Newtonsoft.Json.13.0.3\lib\net45\Newtonsoft.Json.dll'
Copy-Item -LiteralPath $nlog,$json -Destination $out
& $compiler /nologo /target:exe "/out:$out\LoggingSmoke.exe" "/reference:$nlog" "/reference:$json" (Join-Path $repo 'Common\LogHelper.cs') (Join-Path $repo 'Common\MeasurementJudgement.cs') (Join-Path $PSScriptRoot 'LoggingSmoke.cs')
if ($LASTEXITCODE) { throw 'Smoke host build failed' }
& (Join-Path $out 'LoggingSmoke.exe')
if ($LASTEXITCODE) { throw 'Logging smoke failed' }

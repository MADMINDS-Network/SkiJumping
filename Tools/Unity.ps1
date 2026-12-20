param(
    [Parameter(Mandatory)]
    [ValidateSet('Test', 'Android', 'Capture')]
    [string]$Action,
    [string]$TestFilter,
    [string]$Editor = $env:UNITY_EDITOR
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$output = Join-Path $root 'Builds'
$version = (Get-Content (Join-Path $root 'ProjectSettings/ProjectVersion.txt') -First 1).Split(' ')[1]
if (-not $Editor) {
    $Editor = "D:\Programs\Unity\Hub\Editor\$version\Editor\Unity.exe"
}
if (-not (Test-Path -LiteralPath $Editor -PathType Leaf)) {
    throw "Set UNITY_EDITOR to the path to Unity.exe for $version."
}
New-Item -ItemType Directory -Force -Path $output | Out-Null
$log = Join-Path $output "$Action.log"
$arguments = @('-batchmode', '-projectPath', ('"{0}"' -f $root), '-logFile', ('"{0}"' -f $log))
switch ($Action) {
    Test {
        $results = Join-Path $output 'EditMode.xml'
        $arguments += @('-nographics', '-runTests', '-testPlatform', 'EditMode', '-testResults', ('"{0}"' -f $results))
        if ($TestFilter) { $arguments += @('-testFilter', ('"{0}"' -f $TestFilter)) }
    }
    Android {
        $arguments += @('-quit', '-nographics', '-buildTarget', 'Android', '-executeMethod', 'SkiJumping.Editor.Build.Android')
    }
    Capture {
        $arguments += @('-quit', '-executeMethod', 'SkiJumping.Editor.Build.Capture')
    }
}
Write-Output "Unity $version $Action. Log at $log"
$start = Get-Date
$process = Start-Process -FilePath $Editor -WorkingDirectory $root -ArgumentList $arguments -WindowStyle Hidden -PassThru
$process.WaitForExit()
if ($process.ExitCode -ne 0) {
    if (Test-Path -LiteralPath $log) {
        Get-Content -LiteralPath $log -Tail 65
    }
    throw "Unity exited with code $($process.ExitCode). See $log."
}
if ($Action -eq 'Test') {
    if ((Get-Item -LiteralPath $results).LastWriteTime -lt $start) { throw 'No new test report.' }
    $run = ([xml](Get-Content -LiteralPath $results -Raw)).'test-run'
    Write-Output "$($run.passed) passed, $($run.failed) failed, $($run.skipped) skipped"
    if ([int]$run.passed -lt 1 -or $run.result -ne 'Passed') { throw "Check $results." }
}

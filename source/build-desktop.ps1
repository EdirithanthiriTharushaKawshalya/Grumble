param([string]$SourceDirectory = $PSScriptRoot)

$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
$output = Join-Path (Split-Path -Parent $SourceDirectory) 'desktop'
New-Item -ItemType Directory -Path $output -Force | Out-Null
$staging = Join-Path $output ([guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $staging | Out-Null
$pet = Join-Path $staging 'Sidekick.exe'
$sprites = Join-Path $SourceDirectory 'Assets\Sprites'
$brand = Join-Path $SourceDirectory 'Assets\Brand'
$sprite = Join-Path $sprites 'Grumpy Pixel Tabby Sprite Sheet.png'
$dogSprite = Join-Path $sprites 'Pippin Sprite Sheet.png'
$dragonSprite = Join-Path $sprites 'Ember Sprite Sheet.png'
$miraSprite = Join-Path $sprites 'Mira Sprite Sheet.png'
$icon = Join-Path $brand 'Sidekick.ico'
$setupIcon = Join-Path $brand 'Sidekick Setup.ico'
$app = Join-Path $SourceDirectory 'App'
$metadata = Join-Path $app 'AssemblyInfo.cs'
$sources = Get-ChildItem -LiteralPath $app -Recurse -File -Filter '*.cs' | ForEach-Object { $_.FullName }
try {
    & $compiler /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/win32icon:$icon" "/out:$pet" "/resource:$sprite,Grumble.Sprite" "/resource:$dogSprite,Grumble.DogSprite" "/resource:$dragonSprite,Grumble.DragonSprite" "/resource:$miraSprite,Grumble.MiraSprite" @sources
    if ($LASTEXITCODE -ne 0) { throw 'Sidekick failed to compile.' }
    $version = [version][System.Diagnostics.FileVersionInfo]::GetVersionInfo($pet).FileVersion
    $setup = Join-Path $output ("SidekickSetup-{0}.exe" -f $version.ToString(3))
    & $compiler /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/win32icon:$setupIcon" "/out:$setup" "/resource:$pet,Sidekick.Payload" (Join-Path $SourceDirectory 'Installer\DesktopSetup.cs') $metadata
    if ($LASTEXITCODE -ne 0) { throw 'Sidekick Setup failed to compile.' }
}
finally {
    if (Test-Path -LiteralPath $pet) { Remove-Item -LiteralPath $pet }
    Remove-Item -LiteralPath $staging
}

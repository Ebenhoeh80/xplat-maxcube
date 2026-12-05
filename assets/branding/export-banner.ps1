# Erzeugt png/banner.png (1280 px breit) aus banner.svg (ImageMagick 7 mit librsvg).
# Aufruf aus dem Repository-Stamm: pwsh assets/branding/export-banner.ps1
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$png = Join-Path $here 'png'
New-Item -ItemType Directory -Force -Path $png | Out-Null

magick -background none -density 72 (Join-Path $here 'banner.svg') -resize '1280x' -strip "png32:$(Join-Path $png 'banner.png')"
if ($LASTEXITCODE -ne 0) { throw 'Banner-Export fehlgeschlagen.' }

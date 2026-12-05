# Erzeugt die PNG-Exporte und app-icon.ico aus app-icon.svg (ImageMagick 7 mit librsvg).
# Aufruf aus dem Repository-Stamm: pwsh assets/icon/export-icon.ps1
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$sizes = 16, 24, 32, 48, 64, 128, 256
$png = Join-Path $here 'png'
New-Item -ItemType Directory -Force -Path $png | Out-Null

foreach ($size in $sizes) {
    magick -background none -density 288 (Join-Path $here 'app-icon.svg') -resize "${size}x${size}" -strip "png32:$(Join-Path $png "app-icon-$size.png")"
    if ($LASTEXITCODE -ne 0) { throw "PNG-Export $size px fehlgeschlagen." }
}

$inputs = $sizes | ForEach-Object { Join-Path $png "app-icon-$_.png" }
magick @inputs (Join-Path $here 'app-icon.ico')
if ($LASTEXITCODE -ne 0) { throw 'ICO-Erzeugung fehlgeschlagen.' }

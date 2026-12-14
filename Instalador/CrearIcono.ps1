param(
    [Parameter(Mandatory = $true)]
    [string]$OutputPath
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$outputDirectory = Split-Path -Parent $OutputPath
New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

$bitmap = [System.Drawing.Bitmap]::new(64, 64)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$background = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(8, 18, 34))
$portalBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(0, 144, 204))
$crystalBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(117, 237, 255))
$ringPen = [System.Drawing.Pen]::new([System.Drawing.Color]::FromArgb(72, 220, 255), 3)

try {
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.Clear([System.Drawing.Color]::FromArgb(8, 18, 34))
    $graphics.FillEllipse($background, 2, 2, 60, 60)
    $graphics.DrawEllipse($ringPen, 5, 5, 54, 54)
    $graphics.FillEllipse($portalBrush, 17, 12, 30, 40)

    $points = [System.Drawing.Point[]]@(
        [System.Drawing.Point]::new(32, 15),
        [System.Drawing.Point]::new(43, 31),
        [System.Drawing.Point]::new(32, 49),
        [System.Drawing.Point]::new(21, 31)
    )
    $graphics.FillPolygon($crystalBrush, $points)

    $handle = $bitmap.GetHicon()
    try {
        $icon = [System.Drawing.Icon]::FromHandle($handle)
        $stream = [System.IO.File]::Create($OutputPath)
        try {
            $icon.Save($stream)
        }
        finally {
            $stream.Dispose()
            $icon.Dispose()
        }
    }
    finally {
        Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
public static class NexusIconNative {
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool DestroyIcon(IntPtr handle);
}
'@
        [NexusIconNative]::DestroyIcon($handle) | Out-Null
    }
}
finally {
    $ringPen.Dispose()
    $crystalBrush.Dispose()
    $portalBrush.Dispose()
    $background.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
}

Write-Host "Icono creado: $OutputPath"

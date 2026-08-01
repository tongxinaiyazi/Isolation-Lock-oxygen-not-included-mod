param(
    [Parameter(Mandatory = $true)]
    [string] $OutputPath
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$target = [IO.Path]::GetFullPath($OutputPath)
$parent = [IO.Path]::GetDirectoryName($target)
[IO.Directory]::CreateDirectory($parent) | Out-Null

$bitmap = [Drawing.Bitmap]::new(100, 100, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
$graphics = [Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([Drawing.Color]::Transparent)

$fill = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(52, 230, 28, 34))
$outer = [Drawing.Pen]::new([Drawing.Color]::FromArgb(235, 12, 12, 14), 10)
$inner = [Drawing.Pen]::new([Drawing.Color]::FromArgb(235, 235, 35, 42), 5)
$slashShadow = [Drawing.Pen]::new([Drawing.Color]::FromArgb(245, 8, 8, 10), 13)
$slash = [Drawing.Pen]::new([Drawing.Color]::FromArgb(245, 235, 35, 42), 7)

$outer.LineJoin = [Drawing.Drawing2D.LineJoin]::Bevel
$inner.LineJoin = [Drawing.Drawing2D.LineJoin]::Bevel
$slashShadow.StartCap = [Drawing.Drawing2D.LineCap]::Round
$slashShadow.EndCap = [Drawing.Drawing2D.LineCap]::Round
$slash.StartCap = [Drawing.Drawing2D.LineCap]::Round
$slash.EndCap = [Drawing.Drawing2D.LineCap]::Round

$graphics.FillRectangle($fill, 8, 8, 84, 84)
$graphics.DrawRectangle($outer, 7, 7, 86, 86)
$graphics.DrawRectangle($inner, 13, 13, 74, 74)
$graphics.DrawLine($slashShadow, 24, 76, 76, 24)
$graphics.DrawLine($slash, 24, 76, 76, 24)

$cornerBrush = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(245, 235, 35, 42))
foreach ($point in @(@(4, 4), @(84, 4), @(4, 84), @(84, 84))) {
    $graphics.FillRectangle($cornerBrush, $point[0], $point[1], 12, 12)
}

$bitmap.Save($target, [Drawing.Imaging.ImageFormat]::Png)

$cornerBrush.Dispose()
$slash.Dispose()
$slashShadow.Dispose()
$inner.Dispose()
$outer.Dispose()
$fill.Dispose()
$graphics.Dispose()
$bitmap.Dispose()

Write-Output $target

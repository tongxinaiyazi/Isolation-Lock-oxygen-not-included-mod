param(
    [Parameter(Mandatory = $true)]
    [string] $OutputPath
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$target = [IO.Path]::GetFullPath($OutputPath)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target)) | Out-Null

$bitmap = [Drawing.Bitmap]::new(512, 512, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
$graphics = [Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([Drawing.Color]::FromArgb(255, 19, 22, 27))

$gridPen = [Drawing.Pen]::new([Drawing.Color]::FromArgb(40, 214, 225, 233), 2)
for ($position = 0; $position -le 512; $position += 64) {
    $graphics.DrawLine($gridPen, $position, 0, $position, 512)
    $graphics.DrawLine($gridPen, 0, $position, 512, $position)
}

$glow = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(35, 235, 35, 42))
$graphics.FillEllipse($glow, 48, 48, 416, 416)

$fill = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(70, 230, 28, 34))
$outer = [Drawing.Pen]::new([Drawing.Color]::FromArgb(255, 5, 6, 8), 42)
$inner = [Drawing.Pen]::new([Drawing.Color]::FromArgb(255, 235, 35, 42), 22)
$slashShadow = [Drawing.Pen]::new([Drawing.Color]::FromArgb(255, 5, 6, 8), 58)
$slash = [Drawing.Pen]::new([Drawing.Color]::FromArgb(255, 235, 35, 42), 30)

$outer.LineJoin = [Drawing.Drawing2D.LineJoin]::Bevel
$inner.LineJoin = [Drawing.Drawing2D.LineJoin]::Bevel
$slashShadow.StartCap = [Drawing.Drawing2D.LineCap]::Round
$slashShadow.EndCap = [Drawing.Drawing2D.LineCap]::Round
$slash.StartCap = [Drawing.Drawing2D.LineCap]::Round
$slash.EndCap = [Drawing.Drawing2D.LineCap]::Round

$graphics.FillRectangle($fill, 88, 88, 336, 336)
$graphics.DrawRectangle($outer, 80, 80, 352, 352)
$graphics.DrawRectangle($inner, 110, 110, 292, 292)
$graphics.DrawLine($slashShadow, 158, 354, 354, 158)
$graphics.DrawLine($slash, 158, 354, 354, 158)

$bitmap.Save($target, [Drawing.Imaging.ImageFormat]::Png)

$slash.Dispose()
$slashShadow.Dispose()
$inner.Dispose()
$outer.Dispose()
$fill.Dispose()
$glow.Dispose()
$gridPen.Dispose()
$graphics.Dispose()
$bitmap.Dispose()

Write-Output $target

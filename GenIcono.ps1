Add-Type -AssemblyName System.Drawing

function Draw-Lock([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size)
    $g   = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)
    $s = $size / 24.0

    $br = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255,99,102,241))
    $rx=[float](3*$s); $ry=[float](11*$s); $rw=[float](18*$s); $rh=[float](11*$s); $r=[float](2*$s)
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc($rx,           $ry,           $r*2,$r*2, 180, 90)
    $path.AddArc($rx+$rw-$r*2, $ry,           $r*2,$r*2, 270, 90)
    $path.AddArc($rx+$rw-$r*2, $ry+$rh-$r*2, $r*2,$r*2,   0, 90)
    $path.AddArc($rx,           $ry+$rh-$r*2, $r*2,$r*2,  90, 90)
    $path.CloseFigure()
    $g.FillPath($br, $path)

    $ap = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255,99,102,241),[float](2.2*$s))
    $ap.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $ap.EndCap   = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawArc($ap, [float](7*$s), [float](3*$s), [float](10*$s), [float](9*$s), 180, 180)

    $dotR = [float](1.6*$s)
    $g.FillEllipse(
        (New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)),
        [float](12*$s-$dotR), [float](15.5*$s-$dotR), $dotR*2, $dotR*2)

    $g.Dispose()
    return $bmp
}

$dest = Split-Path $MyInvocation.MyCommand.Path
$assetsDir = Join-Path $dest "Assets"
New-Item -ItemType Directory -Force -Path $assetsDir | Out-Null
$icoPath = Join-Path $assetsDir "candado.ico"

$sizes   = @(16, 32, 48)
$pngData = @()
foreach ($sz in $sizes) {
    $bmp = Draw-Lock $sz
    $ms  = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    $pngData += ,$ms.ToArray()
    $ms.Dispose()
}

$stream = [System.IO.File]::OpenWrite($icoPath)
$w = New-Object System.IO.BinaryWriter($stream)
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]3)

$offset = 6 + 16*3
for ($i = 0; $i -lt 3; $i++) {
    $d = $pngData[$i]
    $w.Write([byte]$sizes[$i]); $w.Write([byte]$sizes[$i])
    $w.Write([byte]0);          $w.Write([byte]0)
    $w.Write([uint16]1);        $w.Write([uint16]32)
    $w.Write([uint32]$d.Length); $w.Write([uint32]$offset)
    $offset += $d.Length
}
foreach ($d in $pngData) { $w.Write($d) }
$w.Close(); $stream.Close()

Write-Host "OK: $icoPath"

# Genera un candado como candado.ico (16x16, 32x32, 48x48 en un solo .ico)
Add-Type -AssemblyName System.Drawing

function Draw-Lock {
    param([int]$size)

    $bmp = New-Object System.Drawing.Bitmap($size, $size)
    $g   = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)

    $s    = $size / 24.0   # escala respecto al viewBox 24x24

    $pen  = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255,99,102,241), [float](2*$s))
    $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    $pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.EndCap   = [System.Drawing.Drawing2D.LineCap]::Round

    $fill = [System.Drawing.Color]::FromArgb(255,99,102,241)
    $br   = New-Object System.Drawing.SolidBrush($fill)

    # Cuerpo del candado (rectángulo redondeado)
    $rx = [float](3*$s); $ry = [float](11*$s)
    $rw = [float](18*$s); $rh = [float](11*$s); $r = [float](2*$s)
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc($rx, $ry, $r*2, $r*2, 180, 90)
    $path.AddArc($rx+$rw-$r*2, $ry, $r*2, $r*2, 270, 90)
    $path.AddArc($rx+$rw-$r*2, $ry+$rh-$r*2, $r*2, $r*2, 0, 90)
    $path.AddArc($rx, $ry+$rh-$r*2, $r*2, $r*2, 90, 90)
    $path.CloseFigure()
    $g.FillPath($br, $path)

    # Arco superior
    $arcPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255,99,102,241), [float](2.2*$s))
    $arcPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $arcPen.EndCap   = [System.Drawing.Drawing2D.LineCap]::Round
    $g.DrawArc($arcPen, [float](7*$s), [float](3*$s), [float](10*$s), [float](9*$s), 180, 180)

    # Punto central (ojo del candado)
    $dotR = [float](1.5*$s)
    $dotX = [float](12*$s - $dotR)
    $dotY = [float](15.5*$s - $dotR)
    $dotBr = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
    $g.FillEllipse($dotBr, $dotX, $dotY, $dotR*2, $dotR*2)

    $g.Dispose()
    return $bmp
}

# Crear .ico con tres tamaños
$sizes  = @(16, 32, 48)
$bitmaps = $sizes | ForEach-Object { Draw-Lock $_ }

$icoPath = "c:\Users\jcale\Documents\Mis Proyectos\GestiónCont\Assets\candado.ico"
New-Item -ItemType Directory -Force -Path (Split-Path $icoPath) | Out-Null

$stream = [System.IO.File]::OpenWrite($icoPath)
$writer = New-Object System.IO.BinaryWriter($stream)

$count = $bitmaps.Count

# ICO header
$writer.Write([uint16]0)      # reserved
$writer.Write([uint16]1)      # type = icon
$writer.Write([uint16]$count) # image count

# Calcular offsets: header(6) + direntry(16)*count + suma tamaños PNG previos
$pngData = @()
foreach ($bmp in $bitmaps) {
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngData += ,$ms.ToArray()
    $ms.Dispose()
}

$offset = 6 + 16 * $count
for ($i = 0; $i -lt $count; $i++) {
    $sz   = $sizes[$i]
    $data = $pngData[$i]
    $w    = if ($sz -ge 256) { 0 } else { $sz }
    $h    = if ($sz -ge 256) { 0 } else { $sz }
    $writer.Write([byte]$w)           # width
    $writer.Write([byte]$h)           # height
    $writer.Write([byte]0)            # color count
    $writer.Write([byte]0)            # reserved
    $writer.Write([uint16]1)          # planes
    $writer.Write([uint16]32)         # bit count
    $writer.Write([uint32]$data.Length)
    $writer.Write([uint32]$offset)
    $offset += $data.Length
}

foreach ($data in $pngData) { $writer.Write($data) }

$writer.Close()
$stream.Close()

foreach ($bmp in $bitmaps) { $bmp.Dispose() }

Write-Host "Icono generado: $icoPath"

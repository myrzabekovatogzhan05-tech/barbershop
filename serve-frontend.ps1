# Simple HTTP server for static files (no Python needed)
param([string]$Root = (Split-Path -Parent $PSScriptRoot), [int]$Port = 8000)

$url = "http://localhost:$Port/"
$contentTypes = @{
    '.html' = 'text/html; charset=utf-8'
    '.htm'  = 'text/html; charset=utf-8'
    '.css'  = 'text/css'
    '.js'   = 'application/javascript'
    '.json' = 'application/json'
    '.ico'  = 'image/x-icon'
    '.png'  = 'image/png'
    '.jpg'  = 'image/jpeg'
    '.jpeg' = 'image/jpeg'
    '.gif'  = 'image/gif'
    '.svg'  = 'image/svg+xml'
    '.woff' = 'font/woff'
    '.woff2'= 'font/woff2'
}

$listener = New-Object System.Net.HttpListener
$listener.Prefixes.Add($url)
$listener.Start()
Write-Host "Serving $Root at $url (Ctrl+C to stop)"

while ($listener.IsListening) {
    try {
        $context = $listener.GetContext()
        $request = $context.Request
        $response = $context.Response
        $localPath = $request.Url.LocalPath.TrimStart('/').Replace('/', [IO.Path]::DirectorySeparatorChar)
        if ([string]::IsNullOrEmpty($localPath)) { $localPath = 'index.html' }
        $filePath = [IO.Path]::Combine($Root, $localPath)
        if (![IO.File]::Exists($filePath)) { $filePath = [IO.Path]::Combine($Root, 'index.html') }
        if (![IO.File]::Exists($filePath)) {
            $response.StatusCode = 404
            $response.Close()
            continue
        }
        $ext = [IO.Path]::GetExtension($filePath).ToLowerInvariant()
        $response.ContentType = $contentTypes[$ext]
        if (!$response.ContentType) { $response.ContentType = 'application/octet-stream' }
        $bytes = [IO.File]::ReadAllBytes($filePath)
        $response.ContentLength64 = $bytes.Length
        $response.OutputStream.Write($bytes, 0, $bytes.Length)
        $response.Close()
    } catch { break }
}
$listener.Stop()

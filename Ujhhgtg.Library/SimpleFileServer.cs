namespace Ujhhgtg.Library;

using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public sealed class SimpleFileServer
{
    private readonly string _baseDir;
    private readonly HttpListener _listener = new();
    private CancellationTokenSource? _cts;
    private Task? _serverTask;

    private const long MaxUploadBytes = 1000 * 1024 * 1024;

    public SimpleFileServer(IEnumerable<string> prefixes, string baseDirectory)
    {
        _baseDir = Path.GetFullPath(baseDirectory);

        foreach (var prefix in prefixes)
        {
            _listener.Prefixes.Add(prefix);
            Log.Information("Listening prefix added: {Prefix}", prefix);
        }

        Log.Information("SimpleFileServer initialized. Base directory: {BaseDir}", _baseDir);
    }

    public void Start()
    {
        if (_listener.IsListening)
            return;

        _cts = new CancellationTokenSource();
        _listener.Start();

        Log.Information("HTTP listener started");
        _serverTask = Task.Run(() => ListenLoopAsync(_cts.Token));
    }

    public void Stop()
    {
        if (!_listener.IsListening)
            return;

        Log.Information("Stopping HTTP listener");

        _cts?.Cancel();
        _listener.Stop();
        _listener.Close();

        try { _serverTask?.Wait(); }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while stopping server");
        }
    }

    private async Task ListenLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            HttpListenerContext ctx;
            try
            {
                ctx = await _listener.GetContextAsync();
            }
            catch
            {
                break;
            }

            _ = Task.Run(() => HandleRequest(ctx), token);
        }
    }

    private void HandleRequest(HttpListenerContext ctx)
    {
        try
        {
            Log.Information("{Method} {Url}", ctx.Request.HttpMethod, ctx.Request.Url);

            string relativePath = Uri.UnescapeDataString(
                ctx.Request.Url!.AbsolutePath.TrimStart('/'));

            string fullPath = Path.GetFullPath(
                Path.Combine(_baseDir, relativePath));

            if (!fullPath.StartsWith(_baseDir, StringComparison.OrdinalIgnoreCase))
            {
                Log.Warning("Path traversal blocked: {Path}", fullPath);
                ctx.Response.StatusCode = 403;
                ctx.Response.Close();
                return;
            }

            if (ctx.Request.HttpMethod == "POST")
            {
                HandleUpload(ctx, fullPath);
                return;
            }

            if (Directory.Exists(fullPath))
            {
                ServeDirectory(ctx, fullPath, relativePath);
            }
            else if (File.Exists(fullPath))
            {
                ServeFile(ctx, fullPath);
            }
            else
            {
                ctx.Response.StatusCode = 404;
                ctx.Response.Close();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unhandled request error");
            ctx.Response.StatusCode = 500;
            ctx.Response.Close();
        }
    }

    private void HandleUpload(HttpListenerContext ctx, string targetPath)
    {
        if (!ctx.Request.HasEntityBody ||
            ctx.Request.ContentLength64 <= 0 ||
            ctx.Request.ContentLength64 > MaxUploadBytes ||
            ctx.Request.ContentType == null ||
            !ctx.Request.ContentType.StartsWith("multipart/form-data",
                StringComparison.OrdinalIgnoreCase))
        {
            ctx.Response.StatusCode = 400;
            ctx.Response.Close();
            return;
        }

        if (!Directory.Exists(targetPath))
            targetPath = Path.GetDirectoryName(targetPath)!;

        string boundary = GetBoundary(ctx.Request.ContentType)!;

        using var input = ctx.Request.InputStream;
        using var reader = new StreamReader(input, Encoding.UTF8, leaveOpen: true);

        string? line;
        string fileName = "";
        FileStream? output = null;

        while ((line = reader.ReadLine()) != null)
        {
            if (line.StartsWith("Content-Disposition", StringComparison.OrdinalIgnoreCase))
            {
                int idx = line.IndexOf("filename=\"", StringComparison.Ordinal);
                if (idx >= 0)
                {
                    idx += 10;
                    int end = line.IndexOf('"', idx);
                    fileName = line[idx..end];
                }
            }

            if (string.IsNullOrEmpty(line) && !string.IsNullOrEmpty(fileName))
                break;
        }

        if (string.IsNullOrEmpty(fileName))
            throw new InvalidDataException("No file in upload");

        string safeName = Path.GetFileName(fileName);
        string dest = Path.Combine(targetPath, safeName);

        output = new FileStream(dest, FileMode.Create, FileAccess.Write);

        byte[] buffer = new byte[81920];
        int read;
        while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            output.Write(buffer, 0, read);

        output.Dispose();

        Log.Information("Upload completed: {File}", dest);

        ctx.Response.StatusCode = 204;
        ctx.Response.Close();
    }

    private static void ServeDirectory(
        HttpListenerContext ctx,
        string dir,
        string relativePath)
    {
        var sb = new StringBuilder();

        sb.Append("""
<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8">
<title>Index</title>
<style>
progress { width: 300px; }
</style>
</head>
<body>
<h2>Index of /
""");

        sb.Append(WebUtility.HtmlEncode(relativePath));
        sb.Append("</h2><ul>");

        if (!string.IsNullOrEmpty(relativePath))
            sb.Append("<li><a href=\"../\">[..]</a></li>");

        foreach (var d in Directory.GetDirectories(dir))
        {
            string name = Path.GetFileName(d);
            sb.Append($"<li>[DIR] <a href=\"{Uri.EscapeUriString(name)}/\">{name}</a></li>");
        }

        foreach (var f in Directory.GetFiles(dir))
        {
            string name = Path.GetFileName(f);
            sb.Append($"<li><a href=\"{Uri.EscapeUriString(name)}\">{name}</a></li>");
        }

        sb.Append("""
</ul>
<hr>

<input type="file" id="file">
<button onclick="upload()">Upload</button><br><br>
<progress id="bar" value="0" max="100"></progress>
<span id="pct">0%</span>

<script>
function upload() {
    const file = document.getElementById('file').files[0];
    if (!file) return;

    const form = new FormData();
    form.append('file', file);

    const xhr = new XMLHttpRequest();
    xhr.open('POST', window.location.href);

    xhr.upload.onprogress = function (e) {
        if (e.lengthComputable) {
            const pct = Math.round((e.loaded / e.total) * 100);
            document.getElementById('bar').value = pct;
            document.getElementById('pct').innerText = pct + '%';
        }
    };

    xhr.onload = function () {
        if (xhr.status === 204)
            location.reload();
        else
            alert('Upload failed');
    };

    xhr.send(form);
}
</script>
</body>
</html>
""");

        byte[] data = Encoding.UTF8.GetBytes(sb.ToString());
        ctx.Response.ContentType = "text/html; charset=utf-8";
        ctx.Response.ContentLength64 = data.Length;
        ctx.Response.OutputStream.Write(data);
        ctx.Response.Close();
    }

    private static void ServeFile(HttpListenerContext ctx, string file)
    {
        ctx.Response.ContentType = "application/octet-stream";
        ctx.Response.AddHeader(
            "Content-Disposition",
            $"attachment; filename=\"{Path.GetFileName(file)}\"");

        using var fs = File.OpenRead(file);
        ctx.Response.ContentLength64 = fs.Length;
        fs.CopyTo(ctx.Response.OutputStream);
        ctx.Response.Close();
    }

    private static string GetBoundary(string contentType)
    {
        const string marker = "boundary=";
        int idx = contentType.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        return "--" + contentType[(idx + marker.Length)..];
    }
}

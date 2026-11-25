using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace UTAUVoiceConverter.Services
{
    public sealed class UpdateService
    {
        private const string LatestReleaseApi =
            "https://api.github.com/repos/takonosunomono0101/Voice-Converter-for-UTAU-Singers/releases/latest";
        private const string PackageName = "VoiceConverter-win-x64.zip";

        private static readonly HttpClient HttpClient = CreateHttpClient();

        public async Task<UpdateRelease?> CheckForUpdateAsync(Version? currentVersion)
        {
            if (currentVersion == null)
            {
                return null;
            }

            using CancellationTokenSource checkTimeout = new(TimeSpan.FromSeconds(15));
            using HttpResponseMessage response = await HttpClient.GetAsync(LatestReleaseApi, checkTimeout.Token);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();

            await using Stream content = await response.Content.ReadAsStreamAsync(checkTimeout.Token);
            GitHubRelease? release = await JsonSerializer.DeserializeAsync<GitHubRelease>(content, cancellationToken: checkTimeout.Token);
            if (release == null || release.Draft || release.Prerelease ||
                !TryParseTag(release.TagName, out Version? releaseVersion) || releaseVersion == null ||
                releaseVersion.CompareTo(currentVersion) <= 0)
            {
                return null;
            }

            GitHubAsset? package = release.Assets.FirstOrDefault(
                asset => string.Equals(asset.Name, PackageName, StringComparison.Ordinal));
            if (package == null || !Uri.TryCreate(package.BrowserDownloadUrl, UriKind.Absolute, out Uri? downloadUri) ||
                !string.Equals(downloadUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(downloadUri.Host, "github.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("リリースにWindows用更新ファイルがありません。");
            }

            const string digestPrefix = "sha256:";
            if (package.Digest == null || !package.Digest.StartsWith(digestPrefix, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("更新ファイルのSHA-256情報を取得できませんでした。");
            }

            string sha256 = package.Digest[digestPrefix.Length..];
            if (sha256.Length != 64 || !sha256.All(Uri.IsHexDigit))
            {
                throw new InvalidDataException("更新ファイルのSHA-256情報が正しくありません。");
            }

            return new UpdateRelease
            {
                TagName = release.TagName,
                DownloadUri = downloadUri,
                Sha256 = sha256
            };
        }

        public async Task<string> DownloadAndVerifyAsync(UpdateRelease update)
        {
            string archivePath = Path.Combine(Path.GetTempPath(), $"VoiceConverter-{Guid.NewGuid():N}.zip");
            try
            {
                using CancellationTokenSource downloadTimeout = new(TimeSpan.FromMinutes(10));
                using HttpResponseMessage response = await HttpClient.GetAsync(
                    update.DownloadUri, HttpCompletionOption.ResponseHeadersRead, downloadTimeout.Token);
                response.EnsureSuccessStatusCode();

                await using Stream input = await response.Content.ReadAsStreamAsync(downloadTimeout.Token);
                await using FileStream output = new(archivePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                byte[] buffer = new byte[81920];
                int bytesRead;
                while ((bytesRead = await input.ReadAsync(buffer.AsMemory(), downloadTimeout.Token)) > 0)
                {
                    hash.AppendData(buffer, 0, bytesRead);
                    await output.WriteAsync(buffer.AsMemory(0, bytesRead), downloadTimeout.Token);
                }

                await output.FlushAsync();
                string actualHash = Convert.ToHexString(hash.GetHashAndReset());
                if (!string.Equals(actualHash, update.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("ダウンロードした更新ファイルの検証に失敗しました。");
                }

                ValidateArchivePaths(archivePath);

                return archivePath;
            }
            catch
            {
                if (File.Exists(archivePath))
                {
                    File.Delete(archivePath);
                }
                throw;
            }
        }

        public bool CanWriteToDirectory(string directory)
        {
            string probePath = Path.Combine(directory, $".update-check-{Guid.NewGuid():N}.tmp");
            try
            {
                using (File.Create(probePath)) { }
                File.Delete(probePath);
                return true;
            }
            catch
            {
                try { if (File.Exists(probePath)) File.Delete(probePath); } catch { }
                return false;
            }
        }

        public void StartUpdateHelper(string archivePath, string installDirectory, string appPath, int processId)
        {
            string scriptPath = Path.Combine(Path.GetTempPath(), $"VoiceConverter-update-{Guid.NewGuid():N}.ps1");
            File.WriteAllText(scriptPath, CreateUpdateScript(archivePath, installDirectory, appPath, processId), new UTF8Encoding(false));

            try
            {
                ProcessStartInfo startInfo = new()
                {
                    FileName = "powershell.exe",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                startInfo.ArgumentList.Add("-NoProfile");
                startInfo.ArgumentList.Add("-NonInteractive");
                startInfo.ArgumentList.Add("-ExecutionPolicy");
                startInfo.ArgumentList.Add("Bypass");
                startInfo.ArgumentList.Add("-File");
                startInfo.ArgumentList.Add(scriptPath);

                if (Process.Start(startInfo) == null)
                {
                    throw new InvalidOperationException("更新処理を開始できませんでした。");
                }
            }
            catch
            {
                try { File.Delete(scriptPath); } catch { }
                try { File.Delete(archivePath); } catch { }
                throw;
            }
        }

        private static HttpClient CreateHttpClient()
        {
            HttpClient client = new() { Timeout = Timeout.InfiniteTimeSpan };
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("VoiceConverter", "1.0"));
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            return client;
        }

        private static bool TryParseTag(string tagName, out Version? version)
        {
            string value = tagName.Length > 0 && (tagName[0] == 'v' || tagName[0] == 'V')
                ? tagName[1..]
                : tagName;
            return Version.TryParse(value, out version);
        }

        private static void ValidateArchivePaths(string archivePath)
        {
            using ZipArchive archive = ZipFile.OpenRead(archivePath);
            string stagePath = Path.Combine(Path.GetTempPath(), "VoiceConverter-archive-check");
            string stagePrefix = Path.GetFullPath(stagePath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                string entryPath = entry.FullName.Replace('/', Path.DirectorySeparatorChar)
                    .Replace('\\', Path.DirectorySeparatorChar);
                if (Path.IsPathRooted(entryPath) || entryPath.Split(Path.DirectorySeparatorChar).Any(part =>
                        part == ".." || part.Contains(':')))
                {
                    throw new InvalidDataException("更新ファイルに不正なパスが含まれています。");
                }

                string resolvedPath = Path.GetFullPath(Path.Combine(stagePath, entryPath));
                if (!resolvedPath.StartsWith(stagePrefix, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("更新ファイルに不正なパスが含まれています。");
                }
            }
        }

        private static string CreateUpdateScript(string archivePath, string installDirectory, string appPath, int processId)
        {
            static string B64(string value) => Convert.ToBase64String(Encoding.UTF8.GetBytes(value));

            return $$"""
                $ErrorActionPreference = 'Stop'
                $archive = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('{{B64(archivePath)}}'))
                $target = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('{{B64(installDirectory)}}'))
                $app = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('{{B64(appPath)}}'))
                $waitPid = {{processId}}
                $stage = Join-Path $env:TEMP ('VoiceConverter-stage-' + [Guid]::NewGuid().ToString('N'))
                try {
                    $oldProcess = Get-Process -Id $waitPid -ErrorAction SilentlyContinue
                    if ($null -ne $oldProcess) {
                        Wait-Process -Id $waitPid -Timeout 120
                    }
                    if ($null -ne (Get-Process -Id $waitPid -ErrorAction SilentlyContinue)) {
                        throw 'アプリケーションが終了しませんでした。'
                    }

                    New-Item -ItemType Directory -Path $stage | Out-Null
                    Expand-Archive -LiteralPath $archive -DestinationPath $stage -Force
                    $exeName = [IO.Path]::GetFileName($app)
                    if (-not (Test-Path -LiteralPath (Join-Path $stage $exeName) -PathType Leaf)) {
                        throw '更新ファイルにアプリケーション本体がありません。'
                    }

                    $targetPrefix = [IO.Path]::GetFullPath($target).TrimEnd('\') + '\'
                    Get-ChildItem -LiteralPath $stage -Recurse -File | ForEach-Object {
                        $relative = $_.FullName.Substring($stage.Length).TrimStart([char[]]@('\', '/'))
                        $destination = [IO.Path]::GetFullPath((Join-Path $target $relative))
                        if (-not $destination.StartsWith($targetPrefix, [StringComparison]::OrdinalIgnoreCase)) {
                            throw '更新ファイルに不正なパスが含まれています。'
                        }
                        $destinationDirectory = [IO.Path]::GetDirectoryName($destination)
                        [IO.Directory]::CreateDirectory($destinationDirectory) | Out-Null
                        [IO.File]::Copy($_.FullName, $destination, $true)
                    }

                    Start-Process -FilePath $app -WorkingDirectory $target
                    Remove-Item -LiteralPath $archive -Force
                }
                catch {
                    Add-Type -AssemblyName System.Windows.Forms
                    [System.Windows.Forms.MessageBox]::Show(
                        "アップデートを適用できませんでした。既存のファイルを確認してから再度お試しください。`r`n`r`n$($_.Exception.Message)",
                        'アップデート',
                        [System.Windows.Forms.MessageBoxButtons]::OK,
                        [System.Windows.Forms.MessageBoxIcon]::Error) | Out-Null
                }
                finally {
                    if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue }
                    if (Test-Path -LiteralPath $archive) { Remove-Item -LiteralPath $archive -Force -ErrorAction SilentlyContinue }
                    $scriptPath = $MyInvocation.MyCommand.Path
                    if ($scriptPath) { Remove-Item -LiteralPath $scriptPath -Force -ErrorAction SilentlyContinue }
                }
                """;
        }

        private sealed class GitHubRelease
        {
            public GitHubRelease() { }

            [JsonPropertyName("tag_name")]
            public string TagName { get; set; } = "";

            [JsonPropertyName("html_url")]
            public string HtmlUrl { get; set; } = "";

            [JsonPropertyName("draft")]
            public bool Draft { get; set; }

            [JsonPropertyName("prerelease")]
            public bool Prerelease { get; set; }

            [JsonPropertyName("assets")]
            public List<GitHubAsset> Assets { get; set; } = new();
        }

        private sealed class GitHubAsset
        {
            public GitHubAsset() { }

            [JsonPropertyName("name")]
            public string Name { get; set; } = "";

            [JsonPropertyName("browser_download_url")]
            public string BrowserDownloadUrl { get; set; } = "";

            [JsonPropertyName("digest")]
            public string? Digest { get; set; }
        }
    }
}

using System.Reflection;
using UTAUVoiceConverter.Services;

namespace UTAUVoiceConverter
{
    public partial class AboutForm
    {
        private readonly UpdateService updateService = new();

        private async void btnCheckUpdates_Click(object? sender, EventArgs e)
        {
            btnCheckUpdates.Enabled = false;
            btnCheckUpdates.Text = "確認中...";

            try
            {
                Version? currentVersion = Assembly.GetEntryAssembly()?.GetName().Version;
                UpdateRelease? update = await updateService.CheckForUpdateAsync(currentVersion);
                if (update == null)
                {
                    MessageBox.Show(this, "新しい更新は見つかりませんでした。", "アップデート",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult answer = MessageBox.Show(this,
                    $"新しいバージョン {update.TagName} が見つかりました。ダウンロードして更新しますか？",
                    "アップデート", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (answer != DialogResult.Yes)
                {
                    return;
                }

                string? appPath = Environment.ProcessPath;
                string? installDirectory = appPath == null ? null : Path.GetDirectoryName(appPath);
                if (appPath == null || installDirectory == null ||
                    !string.Equals(Path.GetFileNameWithoutExtension(appPath),
                        Assembly.GetEntryAssembly()?.GetName().Name, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this,
                        "この起動方法では自動更新できません。GitHubのリリースページから最新版を取得してください。",
                        "アップデート", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!updateService.CanWriteToDirectory(installDirectory))
                {
                    MessageBox.Show(this,
                        "アプリのフォルダーに書き込めないため、自動更新できません。GitHubのリリースページから最新版を取得してください。",
                        "アップデート", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                UseWaitCursor = true;
                btnCheckUpdates.Text = "ダウンロード中...";
                string archivePath = await updateService.DownloadAndVerifyAsync(update);
                updateService.StartUpdateHelper(archivePath, installDirectory, appPath, Environment.ProcessId);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"アップデートを確認または準備できませんでした。\r\n{ex.Message}",
                    "アップデート", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnCheckUpdates.Enabled = true;
                    btnCheckUpdates.Text = "アップデートを確認";
                }
            }
        }
    }
}

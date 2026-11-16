using System.Diagnostics;
using System.Reflection;
using UTAUVoiceConverter.Services;

namespace UTAUVoiceConverter
{
    public partial class MainForm
    {
        private readonly UpdateService updateService = new();

        private async void MainForm_Shown(object? sender, EventArgs e)
        {
            if (Debugger.IsAttached)
            {
                return;
            }

            UpdateRelease? update;
            try
            {
                Version? currentVersion = Assembly.GetEntryAssembly()?.GetName().Version;
                update = await updateService.CheckForUpdateAsync(currentVersion);
            }
            catch
            {
                // 更新確認の失敗で通常の起動を妨げない。
                return;
            }

            if (update == null || IsDisposed)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                $"新しいバージョン {update.TagName} が見つかりました。ダウンロードして更新しますか？",
                "アップデート",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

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
                MessageBox.Show("この起動方法では自動更新できません。GitHubのリリースページから最新版を取得してください。",
                    "アップデート", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!updateService.CanWriteToDirectory(installDirectory))
            {
                MessageBox.Show("アプリのフォルダーに書き込めないため、自動更新できません。GitHubのリリースページから最新版を取得してください。",
                    "アップデート", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                UseWaitCursor = true;
                string archivePath = await updateService.DownloadAndVerifyAsync(update);
                updateService.StartUpdateHelper(archivePath, installDirectory, appPath, Environment.ProcessId);
                Close();
            }
            catch (Exception ex)
            {
                UseWaitCursor = false;
                MessageBox.Show($"アップデートを準備できませんでした。\r\n{ex.Message}",
                    "アップデート", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

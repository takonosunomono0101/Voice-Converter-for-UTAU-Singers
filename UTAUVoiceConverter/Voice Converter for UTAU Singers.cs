using System.Diagnostics;
using System.Linq;
using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services;
using UTAUVoiceConverter.Services.Engine;

namespace UTAUVoiceConverter
{
    public partial class MainForm : Form
    {
        private readonly FileService fileService = new FileService();
        private readonly SettingsService settingsService = new SettingsService();
        private readonly ResamplerService resamplerService = new ResamplerService();
        private readonly PresetService presetService = new PresetService();
        private EngineType currentEngine;
        private bool isLoadingSettings = false;

        public MainForm()
        {
            InitializeComponent();
            InitializeEngineList();
            cmbEngine.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            cmbPreset.SelectedIndexChanged += cmbPreset_SelectedIndexChanged;
            LoadSettings();
            LoadPresets();
            currentEngine = (EngineType)cmbEngine.SelectedIndex;
            this.FormClosing += Form1_FormClosing;
        }

        private void LoadSettings()
        {
            isLoadingSettings = true;

            ConvertSettings settings = settingsService.Load();

            txtInput.Text = settings.InputFolder;
            txtOutput.Text = settings.OutputFolder;

            if (settings.EnginePaths == null)
            {
                settings.EnginePaths = new Dictionary<EngineType, string>();
            }

            int engineIndex = (int)settings.Engine;

            if (engineIndex >= 0 && engineIndex < cmbEngine.Items.Count)
            {
                cmbEngine.SelectedIndex = engineIndex;
            }

            currentEngine = settings.Engine;

            if (settings.EnginePaths.TryGetValue(currentEngine, out string? enginePath))
            {
                txtResampler.Text = enginePath;
            }
            else
            {
                txtResampler.Text = settings.EnginePath;
            }

            txtFlags.Text = settings.Flags;
            txtPitch.Text = settings.Pitch.ToString();
            txtVelocity.Text = settings.Velocity.ToString();
            txtTempo.Text = settings.Tempo.ToString();

            isLoadingSettings = false;

            UpdateEngineStatus();
        }



        private void SaveSettings()
        {
            ConvertSettings settings = settingsService.Load();

            if (settings.EnginePaths == null)
            {
                settings.EnginePaths = new Dictionary<EngineType, string>();
            }

            settings.InputFolder = txtInput.Text;
            settings.OutputFolder = txtOutput.Text;
            settings.EnginePath = txtResampler.Text;
            settings.Flags = txtFlags.Text;
            settings.Pitch = int.Parse(txtPitch.Text);
            settings.Velocity = int.Parse(txtVelocity.Text);
            settings.Tempo = int.Parse(txtTempo.Text);
            settings.Engine =
                (EngineType)cmbEngine.SelectedIndex;

            settings.EnginePaths[settings.Engine] = txtResampler.Text;

            settingsService.Save(settings);
        }
        private void txtFlags_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtInput.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnOutput_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtOutput.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnResampler_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "実行ファイル (*.exe)|*.exe";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtResampler.Text = dialog.FileName;
                    UpdateEngineStatus();
                }
            }
        }

        private bool TryGetSettings(out ConvertSettings settings)
        {
            settings = new ConvertSettings();

            if (!int.TryParse(txtTempo.Text, out int tempo))
            {
                MessageBox.Show("Tempoには整数を入力してください。");
                txtTempo.Focus();
                return false;
            }

            if (tempo < 1 || tempo > 999)
            {
                MessageBox.Show("Tempoは1～999の範囲で入力してください。");
                txtTempo.Focus();
                return false;
            }

            if (!int.TryParse(txtPitch.Text, out int pitch))
            {
                MessageBox.Show("Pitchには整数を入力してください。");
                txtPitch.Focus();
                return false;
            }

            if (pitch < 1 || pitch > 200)
            {
                MessageBox.Show("Pitchは1～200の範囲で入力してください。");
                txtPitch.Focus();
                return false;
            }

            if (!int.TryParse(txtVelocity.Text, out int velocity))
            {
                MessageBox.Show("Velocityには整数を入力してください。");
                txtVelocity.Focus();
                return false;
            }

            if (velocity < 1 || velocity > 200)
            {
                MessageBox.Show("Velocityは1～200の範囲で入力してください。");
                txtVelocity.Focus();
                return false;
            }

            settings = new ConvertSettings()
            {
                InputFolder = txtInput.Text,
                OutputFolder = txtOutput.Text,
                EnginePath = txtResampler.Text,
                Flags = txtFlags.Text,
                Tempo = tempo,
                Pitch = pitch,
                Velocity = velocity,
                Engine = (EngineType)cmbEngine.SelectedIndex
            };

            return true;
        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();

            btnStart.Enabled = false;
            try
            {
                if (!TryGetSettings(out ConvertSettings settings))
                {
                    return;
                }

                if (!CheckEngine())
                {
                    return;
                }

                string inputFolder = settings.InputFolder;

                if (!Directory.Exists(inputFolder))
                {
                    MessageBox.Show("入力フォルダが存在しません。");
                    return;
                }

                if (!Directory.Exists(txtOutput.Text))
                {
                    fileService.CreateOutputFolder(txtOutput.Text);
                }

                string[] wavFiles = fileService.GetWavFiles(inputFolder);

                progressBar1.Minimum = 0;
                progressBar1.Maximum = wavFiles.Length;
                progressBar1.Value = 0;

                if (wavFiles.Length == 0)
                {
                    MessageBox.Show("WAVファイルがありません。");
                    return;
                }

                if (!CheckEngine())
                {
                    return;
                }

                int successCount = 0;
                List<string> failedFiles = new List<string>();
                foreach (string inputFile in wavFiles)
                {
                    lblStatus.Text = Path.GetFileName(inputFile);

                    Application.DoEvents();

                    string outputFile = fileService.GetOutputFilePath(settings.OutputFolder, inputFile);

                    bool result = resamplerService.Convert(inputFile, outputFile, settings);

                    if (result)
                    {
                        lstLog.Items.Add(Path.GetFileName(inputFile) + " 変換完了");
                        successCount++;
                    }
                    else
                    {
                        lstLog.Items.Add(Path.GetFileName(inputFile) + " 変換失敗");
                        failedFiles.Add(Path.GetFileName(inputFile));
                    }

                    progressBar1.Value++;

                    Application.DoEvents();
                }
                lblStatus.Text = "完了";
                MessageBox.Show($"{successCount} / {wavFiles.Length} 個のファイルを変換しました。");
                if (failedFiles.Count > 0)
                {
                    MessageBox.Show("変換できなかったファイル\n\n" + string.Join("\n", failedFiles));

                }

            }

            finally
            {
                btnStart.Enabled = true;
            }
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                SaveSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("設定の保存に失敗しました。\n\n" + ex.Message, "設定保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }


        private void LoadPresets()
        {
            cmbPreset.Items.Clear();

            cmbPreset.Items.Add("プリセットを選択...");

            foreach (Preset preset in presetService.LoadAll())
            {
                cmbPreset.Items.Add(preset.Name);
            }

            cmbPreset.SelectedIndex = 0;
        }
        private void SavePreset()
        {
            string name = cmbPreset.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("プリセット名を入力してください。");
                return;
            }

            if (!int.TryParse(txtPitch.Text, out int pitch))
            {
                MessageBox.Show("Pitchの値が正しくありません。");
                return;
            }

            if (!int.TryParse(txtVelocity.Text, out int velocity))
            {
                MessageBox.Show("Velocityの値が正しくありません。");
                return;
            }

            if (!int.TryParse(txtTempo.Text, out int tempo))
            {
                MessageBox.Show("Tempoの値が正しくありません。");
                return;
            }

            Preset preset = new Preset()
            {
                Name = name,

                Engine = (EngineType)cmbEngine.SelectedIndex,

                Flags = txtFlags.Text,

                Pitch = pitch,

                Velocity = velocity,

                Tempo = tempo
            };

            presetService.Save(preset);

            LoadPresets();

            cmbPreset.SelectedItem = name;

            MessageBox.Show($"プリセット「{name}」を保存しました。");
        }

        private void btnSavePreset_Click(object sender, EventArgs e)
        {
            SavePreset();
        }

        private void ApplyPreset(Preset preset)
        {

            txtFlags.Text = preset.Flags;

            txtPitch.Text = preset.Pitch.ToString();

            txtVelocity.Text = preset.Velocity.ToString();

            txtTempo.Text = preset.Tempo.ToString();

            UpdateEngineStatus();
        }

        private void cmbPreset_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbPreset.SelectedIndex <= 0)
                return;

            string presetName = cmbPreset.SelectedItem?.ToString() ?? string.Empty;

            Preset? preset = presetService.LoadAll()
                .FirstOrDefault(p => p.Name == presetName);

            if (preset != null)
            {
                ApplyPreset(preset);
            }
        }
        private void DeletePreset()
        {
            if (cmbPreset.SelectedItem == null)
            {
                MessageBox.Show("削除するプリセットを選択してください。");

                return;
            }

            string name = cmbPreset.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            DialogResult result = MessageBox.Show($"プリセット「{name}」を削除しますか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            presetService.Delete(name);

            LoadPresets();

            MessageBox.Show($"プリセット「{name}」を削除しました。");
        }

        private void btnDeletePreset_Click(object sender, EventArgs e)
        {
            DeletePreset();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private bool CheckEngine()
        {
            string enginePath = txtResampler.Text.Trim();

            if (string.IsNullOrEmpty(enginePath))
            {
                MessageBox.Show("Engineの実行ファイルが指定されていません。", "Engineエラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!File.Exists(enginePath))
            {
                MessageBox.Show("指定されたEngineが見つかりません。\n\n" + enginePath, "Engineエラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string extension = Path.GetExtension(enginePath).ToLower();

            if (extension != ".exe")
            {
                MessageBox.Show("Engineには実行ファイル（.exe）を指定してください。", "Engineエラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void UpdateEngineStatus()
        {
            string path = txtResampler.Text.Trim();

            if (string.IsNullOrEmpty(path))
            {
                lblEngineStatus.Text = "Engine未設定";
                return;
            }

            if (File.Exists(path))
            {
                lblEngineStatus.Text = "Engine OK";
            }
            else
            {
                lblEngineStatus.Text = "Engineが見つかりません";
            }
            switch ((EngineType)cmbEngine.SelectedIndex)
            {
                case EngineType.Resampler:

                    lblSupportedFlags.Text = @"対応フラグ：g, a, b, B, Y, H, c, C, D, E, F, G, H, h, L, N, W, x, Y, P, t";

                    break;

                case EngineType.Moresampler:

                    lblSupportedFlags.Text = @"対応フラグ：g, t, P, A, b, u, e, Mt, Mb, Mo, Mr, Md, MC, MG, MD, Ms, Mm, ME, Me";

                    break;

                case EngineType.TnFnds:

                    lblSupportedFlags.Text = @"対応フラグ：g, t, B, b, A, O, e, W";

                    break;

                case EngineType.Fresamp11:
                case EngineType.Fresamp14:

                    lblSupportedFlags.Text = @"対応フラグ：g, H, BRE, A, K, n, F, L, f, $";

                    break;

                case EngineType.Tips:

                    lblSupportedFlags.Text = @"対応フラグ：g, H, P, R, t";

                    break;

                case EngineType.HifiSampler:

                    lblSupportedFlags.Text = @"対応フラグ：g, Hb, Hv, Ht, P, A, t, G, He";

                    break;
            }
        }


        private void InitializeEngineList()
        {
            cmbEngine.Items.Clear();

            cmbEngine.Items.Add("resampler");
            cmbEngine.Items.Add("moresampler");
            cmbEngine.Items.Add("tn_fnds");
            cmbEngine.Items.Add("fresamp 0.11");
            cmbEngine.Items.Add("fresamp 0.14");
            cmbEngine.Items.Add("TIPS");
            cmbEngine.Items.Add("hifisampler");

            cmbEngine.SelectedIndex = 1;
        }
        private void comboBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (isLoadingSettings)
                return;

            if (cmbEngine.SelectedIndex < 0)
                return;

            EngineType newEngine =
                (EngineType)cmbEngine.SelectedIndex;

            ConvertSettings settings =
                settingsService.Load();

            if (settings.EnginePaths == null)
            {
                settings.EnginePaths =
                    new Dictionary<EngineType, string>();
            }

            // 変更前のEngineのパスを保存
            if (!string.IsNullOrWhiteSpace(txtResampler.Text))
            {
                settings.EnginePaths[currentEngine] =
                    txtResampler.Text;
            }

            // 新しいEngineのパスを読み込む
            if (settings.EnginePaths.TryGetValue(
                newEngine,
                out string? newPath))
            {
                txtResampler.Text = newPath;
            }
            else
            {
                txtResampler.Text = "";
            }

            // 現在のEngineを更新
            currentEngine = newEngine;

            settings.Engine = newEngine;
            settings.EnginePath = txtResampler.Text;

            settingsService.Save(settings);

            UpdateEngineStatus();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (AboutForm form = new AboutForm())
            {
                form.ShowDialog();
            }
        }
    }
}

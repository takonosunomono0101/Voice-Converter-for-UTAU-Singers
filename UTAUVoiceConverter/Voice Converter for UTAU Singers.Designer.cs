namespace UTAUVoiceConverter
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            txtInput = new TextBox();
            label1 = new Label();
            btnInput = new Button();
            btnResampler = new Button();
            label2 = new Label();
            txtResampler = new TextBox();
            label3 = new Label();
            txtFlags = new TextBox();
            txtOutput = new TextBox();
            label4 = new Label();
            btnOutput = new Button();
            btnStart = new Button();
            label5 = new Label();
            txtPitch = new TextBox();
            label6 = new Label();
            txtVelocity = new TextBox();
            progressBar1 = new ProgressBar();
            lblStatus = new Label();
            lstLog = new ListBox();
            label8 = new Label();
            cmbEngine = new ComboBox();
            cmbPreset = new ComboBox();
            label9 = new Label();
            btnSavePreset = new Button();
            btnDeletePreset = new Button();
            label7 = new Label();
            txtTempo = new TextBox();
            lblEngineStatus = new Label();
            lblSupportedFlags = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(197, 17);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(393, 27);
            txtInput.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 28);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 1;
            label1.Text = "入力フォルダ";
            // 
            // btnInput
            // 
            btnInput.Location = new Point(614, 24);
            btnInput.Name = "btnInput";
            btnInput.Size = new Size(94, 29);
            btnInput.TabIndex = 2;
            btnInput.Text = "参照";
            btnInput.UseVisualStyleBackColor = true;
            btnInput.Click += btnInput_Click;
            // 
            // btnResampler
            // 
            btnResampler.Location = new Point(614, 188);
            btnResampler.Name = "btnResampler";
            btnResampler.Size = new Size(94, 29);
            btnResampler.TabIndex = 5;
            btnResampler.Text = "参照";
            btnResampler.UseVisualStyleBackColor = true;
            btnResampler.Click += btnResampler_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 197);
            label2.Name = "label2";
            label2.Size = new Size(96, 20);
            label2.TabIndex = 4;
            label2.Text = "Engineファイル";
            label2.Click += label2_Click;
            // 
            // txtResampler
            // 
            txtResampler.Location = new Point(197, 189);
            txtResampler.Name = "txtResampler";
            txtResampler.Size = new Size(393, 27);
            txtResampler.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 279);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 7;
            label3.Text = "Flags";
            // 
            // txtFlags
            // 
            txtFlags.Location = new Point(197, 268);
            txtFlags.Name = "txtFlags";
            txtFlags.Size = new Size(393, 27);
            txtFlags.TabIndex = 6;
            txtFlags.TextChanged += txtFlags_TextChanged;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(197, 73);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(393, 27);
            txtOutput.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(85, 84);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 7;
            label4.Text = "出力フォルダ";
            // 
            // btnOutput
            // 
            btnOutput.Location = new Point(614, 80);
            btnOutput.Name = "btnOutput";
            btnOutput.Size = new Size(94, 29);
            btnOutput.TabIndex = 8;
            btnOutput.Text = "参照";
            btnOutput.UseVisualStyleBackColor = true;
            btnOutput.Click += btnOutput_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(294, 451);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 8;
            btnStart.Text = "変換開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(85, 373);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 10;
            label5.Text = "Pitch";
            // 
            // txtPitch
            // 
            txtPitch.Location = new Point(197, 362);
            txtPitch.Name = "txtPitch";
            txtPitch.Size = new Size(105, 27);
            txtPitch.TabIndex = 9;
            txtPitch.Text = "120";
            txtPitch.TextChanged += textBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(85, 424);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 12;
            label6.Text = "Velocity";
            label6.Click += label6_Click;
            // 
            // txtVelocity
            // 
            txtVelocity.Location = new Point(197, 413);
            txtVelocity.Name = "txtVelocity";
            txtVelocity.Size = new Size(105, 27);
            txtVelocity.TabIndex = 11;
            txtVelocity.Text = "100";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(0, 507);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(796, 34);
            progressBar1.TabIndex = 13;
            progressBar1.Click += progressBar1_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(0, 484);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(54, 20);
            lblStatus.TabIndex = 14;
            lblStatus.Text = "待機中";
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(573, 420);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(210, 84);
            lstLog.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(85, 143);
            label8.Name = "label8";
            label8.Size = new Size(54, 20);
            label8.TabIndex = 18;
            label8.Text = "Engine";
            // 
            // cmbEngine
            // 
            cmbEngine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEngine.FormattingEnabled = true;
            cmbEngine.Location = new Point(200, 140);
            cmbEngine.Name = "cmbEngine";
            cmbEngine.Size = new Size(151, 28);
            cmbEngine.TabIndex = 19;
            // 
            // cmbPreset
            // 
            cmbPreset.FormattingEnabled = true;
            cmbPreset.Location = new Point(333, 351);
            cmbPreset.Name = "cmbPreset";
            cmbPreset.Size = new Size(230, 28);
            cmbPreset.TabIndex = 20;
            cmbPreset.Text = "プリセットを選択";
            cmbPreset.SelectedIndexChanged += cmbPreset_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(334, 323);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 21;
            label9.Text = "プリセット";
            label9.Click += label9_Click;
            // 
            // btnSavePreset
            // 
            btnSavePreset.Location = new Point(334, 395);
            btnSavePreset.Name = "btnSavePreset";
            btnSavePreset.Size = new Size(94, 29);
            btnSavePreset.TabIndex = 22;
            btnSavePreset.Text = "保存";
            btnSavePreset.UseVisualStyleBackColor = true;
            btnSavePreset.Click += btnSavePreset_Click;
            // 
            // btnDeletePreset
            // 
            btnDeletePreset.Location = new Point(469, 395);
            btnDeletePreset.Name = "btnDeletePreset";
            btnDeletePreset.Size = new Size(94, 29);
            btnDeletePreset.TabIndex = 23;
            btnDeletePreset.Text = "削除";
            btnDeletePreset.UseVisualStyleBackColor = true;
            btnDeletePreset.Click += btnDeletePreset_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(85, 316);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 24;
            label7.Text = "Tempo";
            label7.Click += label7_Click;
            // 
            // txtTempo
            // 
            txtTempo.Location = new Point(198, 316);
            txtTempo.Name = "txtTempo";
            txtTempo.Size = new Size(104, 27);
            txtTempo.TabIndex = 25;
            txtTempo.Text = "120";
            txtTempo.UseWaitCursor = true;
            // 
            // lblEngineStatus
            // 
            lblEngineStatus.AutoSize = true;
            lblEngineStatus.Location = new Point(391, 148);
            lblEngineStatus.Name = "lblEngineStatus";
            lblEngineStatus.Size = new Size(99, 20);
            lblEngineStatus.TabIndex = 26;
            lblEngineStatus.Text = "Engine未確認";
            // 
            // lblSupportedFlags
            // 
            lblSupportedFlags.Location = new Point(200, 233);
            lblSupportedFlags.Name = "lblSupportedFlags";
            lblSupportedFlags.Size = new Size(564, 25);
            lblSupportedFlags.TabIndex = 27;
            lblSupportedFlags.Text = "対応フラグ：";
            // 
            // button1
            // 
            button1.Location = new Point(618, 389);
            button1.Name = "button1";
            button1.Size = new Size(165, 29);
            button1.TabIndex = 28;
            button1.Text = "バージョン情報";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnAbout_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(795, 540);
            Controls.Add(button1);
            Controls.Add(lblSupportedFlags);
            Controls.Add(lblEngineStatus);
            Controls.Add(txtTempo);
            Controls.Add(label7);
            Controls.Add(btnDeletePreset);
            Controls.Add(btnSavePreset);
            Controls.Add(label9);
            Controls.Add(cmbPreset);
            Controls.Add(cmbEngine);
            Controls.Add(label8);
            Controls.Add(lstLog);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(label6);
            Controls.Add(txtVelocity);
            Controls.Add(label5);
            Controls.Add(txtPitch);
            Controls.Add(btnOutput);
            Controls.Add(btnStart);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtOutput);
            Controls.Add(txtFlags);
            Controls.Add(btnResampler);
            Controls.Add(label2);
            Controls.Add(txtResampler);
            Controls.Add(btnInput);
            Controls.Add(label1);
            Controls.Add(txtInput);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Voice Converter for UTAU Singers";
            Shown += MainForm_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Label label1;
        private Button btnInput;
        private Label label2;
        private TextBox txtResampler;
        private Button btnResampler;
        private Label label3;
        private TextBox txtFlags;
        private TextBox txtOutput;
        private Label label4;
        private Button btnOutput;
        private Button btnStart;
        private Label label5;
        private TextBox txtPitch;
        private Label label6;
        private TextBox txtVelocity;
        private ProgressBar progressBar1;
        private Label lblStatus;
        private ListBox lstLog;
        private Label label8;
        private ComboBox cmbEngine;
        private ComboBox cmbPreset;
        private Label label9;
        private Button btnSavePreset;
        private Button btnDeletePreset;
        private Label label7;
        private TextBox txtTempo;
        private Label lblEngineStatus;
        private Label lblSupportedFlags;
        private Button button1;
    }
}

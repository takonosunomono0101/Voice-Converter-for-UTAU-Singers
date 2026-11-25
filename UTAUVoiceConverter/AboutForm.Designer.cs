namespace UTAUVoiceConverter
{
    partial class AboutForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            lblTitle = new Label();
            lblVersion = new Label();
            label1 = new Label();
            label2 = new Label();
            btnOK = new Button();
            btnCheckUpdates = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 128);
            lblTitle.Location = new Point(70, 102);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(318, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Voice Converter for UTAU Singers";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.UseWaitCursor = true;
            lblTitle.Click += lblTitle_Click;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(187, 141);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(91, 20);
            lblVersion.TabIndex = 1;
            lblVersion.Text = "Version 1.0.0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(106, 201);
            label1.Name = "label1";
            label1.Size = new Size(256, 20);
            label1.TabIndex = 2;
            label1.Text = "©2027  蛸之酢物 All Rights Reserved.";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(123, 170);
            label2.Name = "label2";
            label2.Size = new Size(224, 20);
            label2.TabIndex = 3;
            label2.Text = "UTAUボイチェン音源作成補助ツール";
            // 
            // btnOK
            // 
            btnOK.BackColor = SystemColors.Control;
            btnOK.Location = new Point(92, 234);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(94, 29);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = false;
            btnOK.Click += button1_Click;
            // 
            // btnCheckUpdates
            // 
            btnCheckUpdates.Location = new Point(196, 234);
            btnCheckUpdates.Name = "btnCheckUpdates";
            btnCheckUpdates.Size = new Size(170, 29);
            btnCheckUpdates.TabIndex = 6;
            btnCheckUpdates.Text = "アップデートを確認";
            btnCheckUpdates.UseVisualStyleBackColor = true;
            btnCheckUpdates.Click += btnCheckUpdates_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(197, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(81, 82);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 272);
            Controls.Add(pictureBox1);
            Controls.Add(btnCheckUpdates);
            Controls.Add(btnOK);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblVersion);
            Controls.Add(lblTitle);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AboutForm";
            Text = "aboutForm";
            Load += AboutForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblVersion;
        private Label label1;
        private Label label2;
        private Button btnOK;
        private Button btnCheckUpdates;
        private PictureBox pictureBox1;
    }
}

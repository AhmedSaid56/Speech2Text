namespace Speech2Text
{
    partial class frmMain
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            btnLoad = new Button();
            btnStartTranscription = new Button();
            btnSave = new Button();
            rtbResult = new RichTextBox();
            txbAudioFile = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cbLanguages = new ComboBox();
            openFileDialog1 = new OpenFileDialog();
            contextMenuStrip1 = new ContextMenuStrip(components);
            testToolStripMenuItem = new ToolStripMenuItem();
            wordToolStripMenuItem = new ToolStripMenuItem();
            pDFToolStripMenuItem = new ToolStripMenuItem();
            btnRefrech = new Button();
            lblProgressStatus = new Label();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ButtonHighlight;
            btnLoad.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoad.Image = Properties.Resources.Audio_file;
            btnLoad.Location = new Point(6, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(82, 102);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "Load";
            btnLoad.TextAlign = ContentAlignment.BottomCenter;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnStartTranscription
            // 
            btnStartTranscription.BackColor = Color.DarkViolet;
            btnStartTranscription.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStartTranscription.ForeColor = SystemColors.ButtonHighlight;
            btnStartTranscription.Location = new Point(213, 41);
            btnStartTranscription.Name = "btnStartTranscription";
            btnStartTranscription.Size = new Size(228, 54);
            btnStartTranscription.TabIndex = 1;
            btnStartTranscription.Text = "Start Transcription";
            btnStartTranscription.UseVisualStyleBackColor = false;
            btnStartTranscription.Click += btnStartTranscription_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.ButtonHighlight;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Image = Properties.Resources.save;
            btnSave.Location = new Point(104, 12);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(84, 102);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.TextAlign = ContentAlignment.BottomCenter;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // rtbResult
            // 
            rtbResult.BackColor = SystemColors.ButtonHighlight;
            rtbResult.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbResult.Location = new Point(12, 221);
            rtbResult.Name = "rtbResult";
            rtbResult.Size = new Size(1266, 412);
            rtbResult.TabIndex = 3;
            rtbResult.Text = "";
            // 
            // txbAudioFile
            // 
            txbAudioFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txbAudioFile.ForeColor = SystemColors.WindowText;
            txbAudioFile.Location = new Point(146, 134);
            txbAudioFile.Name = "txbAudioFile";
            txbAudioFile.Size = new Size(930, 34);
            txbAudioFile.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 137);
            label1.Name = "label1";
            label1.Size = new Size(124, 28);
            label1.TabIndex = 5;
            label1.Text = "Audio File : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 177);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 6;
            label2.Text = "Language: ";
            // 
            // cbLanguages
            // 
            cbLanguages.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbLanguages.ForeColor = SystemColors.WindowText;
            cbLanguages.FormattingEnabled = true;
            cbLanguages.Location = new Point(146, 174);
            cbLanguages.Name = "cbLanguages";
            cbLanguages.Size = new Size(930, 36);
            cbLanguages.TabIndex = 7;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { testToolStripMenuItem, wordToolStripMenuItem, pDFToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(126, 100);
            // 
            // testToolStripMenuItem
            // 
            testToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            testToolStripMenuItem.Image = Properties.Resources.Export_txt;
            testToolStripMenuItem.Name = "testToolStripMenuItem";
            testToolStripMenuItem.Size = new Size(125, 32);
            testToolStripMenuItem.Text = "Text";
            testToolStripMenuItem.Click += textToolStripMenuItem_Click;
            // 
            // wordToolStripMenuItem
            // 
            wordToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            wordToolStripMenuItem.Image = Properties.Resources.Export_doc;
            wordToolStripMenuItem.Name = "wordToolStripMenuItem";
            wordToolStripMenuItem.Size = new Size(125, 32);
            wordToolStripMenuItem.Text = "Doc";
            wordToolStripMenuItem.Click += docToolStripMenuItem_Click;
            // 
            // pDFToolStripMenuItem
            // 
            pDFToolStripMenuItem.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pDFToolStripMenuItem.Image = Properties.Resources.Export_PDF;
            pDFToolStripMenuItem.Name = "pDFToolStripMenuItem";
            pDFToolStripMenuItem.Size = new Size(125, 32);
            pDFToolStripMenuItem.Text = "PDF";
            pDFToolStripMenuItem.Click += pdfToolStripMenuItem_Click;
            // 
            // btnRefrech
            // 
            btnRefrech.BackColor = SystemColors.ButtonHighlight;
            btnRefrech.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefrech.Image = Properties.Resources.Load;
            btnRefrech.Location = new Point(981, 12);
            btnRefrech.Name = "btnRefrech";
            btnRefrech.Size = new Size(95, 102);
            btnRefrech.TabIndex = 8;
            btnRefrech.Text = "Refrech";
            btnRefrech.TextAlign = ContentAlignment.BottomCenter;
            btnRefrech.UseVisualStyleBackColor = false;
            btnRefrech.Click += btnRefrech_Click;
            // 
            // lblProgressStatus
            // 
            lblProgressStatus.AutoSize = true;
            lblProgressStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgressStatus.Location = new Point(12, 647);
            lblProgressStatus.Name = "lblProgressStatus";
            lblProgressStatus.Size = new Size(0, 28);
            lblProgressStatus.TabIndex = 9;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1305, 684);
            Controls.Add(lblProgressStatus);
            Controls.Add(btnRefrech);
            Controls.Add(cbLanguages);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txbAudioFile);
            Controls.Add(rtbResult);
            Controls.Add(btnSave);
            Controls.Add(btnStartTranscription);
            Controls.Add(btnLoad);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Speech2Text";
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoad;
        private Button btnStartTranscription;
        private Button btnSave;
        private RichTextBox rtbResult;
        private TextBox txbAudioFile;
        private Label label1;
        private Label label2;
        private ComboBox cbLanguages;
        private OpenFileDialog openFileDialog1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem testToolStripMenuItem;
        private ToolStripMenuItem wordToolStripMenuItem;
        private ToolStripMenuItem pDFToolStripMenuItem;
        private Button btnRefrech;
        private Label lblProgressStatus;
    }
}

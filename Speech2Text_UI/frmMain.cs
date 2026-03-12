using Speech2TestBusinessLayer.Serveces;

namespace Speech2Text
{
    public partial class frmMain : Form
    {

        private string _wavFile;
        string _modelPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "models",
            "vosk-model-small-en-us-0.15"
        );

        private string _Result;

        public frmMain()
        {
            InitializeComponent();
            _LoadLanguagesInComboBox();
            _RefrechMainForm();
        }

        #region Helper Methods

        private void _LoadLanguagesInComboBox()
        {
            cbLanguages.Items.Add("English");
            cbLanguages.Items.Add("Arabic");
            cbLanguages.SelectedIndex = 1;
        }

        private void _RefrechMainForm()
        {
            btnLoad.Enabled = true;
            btnSave.Enabled = false;
            btnStartTranscription.Enabled = false;

            txbAudioFile.Text = string.Empty;
            rtbResult.Text = string.Empty;
            lblProgressStatus.Text = string.Empty;
        }

        private void _LoadMideaFile()
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            openFileDialog1.Filter =
             "Media Files|*.mp3;*.wav;*.m4a;*.aac;*.ogg;*.flac;*.mp4;*.mkv;*.avi;*.mov;*.webm|" +
             "Audio Files|*.mp3;*.wav;*.m4a;*.aac;*.ogg;*.flac|" +
             "Video Files|*.mp4;*.mkv;*.avi;*.mov;*.webm|" +
             "All Files|*.*";

            openFileDialog1.Title = "Choose Media File";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string inputAudio = openFileDialog1.FileName;

                lblProgressStatus.Text = "Loading the media file.....";

                _wavFile = clsAudioConverterServices.ConvertToWav(inputAudio);

                lblProgressStatus.Text =
                    "The media file was loaded successfully, You can now start converting it to text.";

                MessageBox.Show(
                    "The media file was loaded successfully.\n\nYou can now start converting it to text.",
                    "Ready for Conversion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                btnLoad.Enabled = false;
                btnStartTranscription.Enabled = true;

                txbAudioFile.Text = openFileDialog1.FileName.ToString();
            }
            else
            {
                _RefrechMainForm();
            }
        }

        private void _HandleLanguageChoice()
        {
            if (cbLanguages.SelectedIndex == 0)
            {
                _modelPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "models",
                    "vosk-model-small-en-us-0.15"
                );
            }
            else if (cbLanguages.SelectedIndex == 1)
            {
                _modelPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "models",
                    "vosk-model-ar-mgb2-0.4"
                );
            }
        }

        private void _PrepareUIForConversion()
        {
            btnStartTranscription.Enabled = false;
            btnRefrech.Enabled = false;
            btnLoad.Enabled = false;

            txbAudioFile.ReadOnly = true;
            rtbResult.ReadOnly = true;

            lblProgressStatus.Text = "Conversion in progress... Please wait.";
        }

        private void _UpdateUIAfterConversion(string Result)
        {
            lblProgressStatus.Text =
                "Conversion completed successfully. You can now edit and save the text.";

            rtbResult.RightToLeft =
                cbLanguages.SelectedIndex == 0 ? RightToLeft.No : RightToLeft.Yes;

            rtbResult.Text = Result;

            btnSave.Enabled = true;
            btnRefrech.Enabled = true;
        }

        private string _GetResultText()
        {
            _Result = rtbResult.Text.Trim();

            if (string.IsNullOrWhiteSpace(_Result))
            {
                MessageBox.Show(
                    "No text to save.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return null;
            }

            return _Result;
        }

        private void _SaveFile(string filter, string title, string defaultName, Action<string, string> saveAction)
        {
            string result = _GetResultText();

            if (result == null)
                return;

            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = filter;
            saveFileDialog.Title = title;
            saveFileDialog.FileName = defaultName;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                saveAction(result, saveFileDialog.FileName);

                MessageBox.Show(
                    "File saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        #endregion

        #region Event Methods

        private void btnRefrech_Click(object sender, EventArgs e)
        {
            _RefrechMainForm();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            _LoadMideaFile();
        }

        private async void btnStartTranscription_Click(object sender, EventArgs e)
        {
            _PrepareUIForConversion();

            _HandleLanguageChoice();

            string Result =
                await clsSpeechRecognitionService.ConvertWAVtoTextAsync(_modelPath, _wavFile);

            _UpdateUIAfterConversion(Result);

            clsFileHelperServices.DeleteFile(_wavFile);

            MessageBox.Show(
                "The media file has been successfully converted to text.",
                "Conversion Completed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(btnSave, 0, btnSave.Height);
        }

        #endregion

        #region Save Events

        private void textToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SaveFile(
                "Text File (*.txt)|*.txt",
                "Save Text File",
                "Result.txt",
                clsFileExporter.CreateTxtFile
            );
        }

        private void docToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isRtl = cbLanguages.SelectedIndex == 1; // Arabic Language.

            _SaveFile(
                "Word Document (*.docx)|*.docx",
                "Save Word File",
                "Result.docx",
                (text, filePath) => clsFileExporter.CreateDocFile(text, filePath, isRtl)
            );
        }

        private void pdfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool isRtl = cbLanguages.SelectedIndex == 1; // Arabic Language.

            _SaveFile(
                "PDF File (*.pdf)|*.pdf",
                "Save PDF File",
                "Result.pdf",
                async (text, filePath) => await clsFileExporter.CreatePdfFile(text, filePath, isRtl)
            );
        }

        #endregion
    }
}
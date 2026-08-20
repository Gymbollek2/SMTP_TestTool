using System.Net.Mail;

namespace SMTPTesttool
{
    public partial class SmtpTestToolForm : Form
    {
        private SmtpMailService? _mailService;
        private List<string> _selectedAttachments = new();

        public SmtpTestToolForm()
        {
            InitializeComponent();
        }

        private void SmtpTestToolForm_Load(object sender, EventArgs e)
        {
            SetupUI();
            LoadSettingsFromUI();
        }

        private void SetupUI()
        {
            this.Text = "SMTP Testtool";
            this.Size = new Size(900, 810);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
        }

        private void LoadSettingsFromUI()
        {
            // Validiere Host und Port
            if (string.IsNullOrWhiteSpace(txtHost.Text))
            {
                MessageBox.Show("Bitte geben Sie einen Host an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Bitte geben Sie einen gültigen Port (1-65535) an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPort.Focus();
                return;
            }

            // Erstelle SMTP-Settings aus der UI
            var settings = new SmtpSettings
            {
                Host = txtHost.Text.Trim(),
                Port = port,
                EnableSsl = chkEnableSsl.Checked,
                Timeout = 10000
            };

            _mailService = new SmtpMailService(settings);
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            // Validiere Host und Port
            if (!ValidateServerSettings())
                return;

            if (string.IsNullOrWhiteSpace(txtFrom.Text))
            {
                MessageBox.Show("Bitte geben Sie einen Absender an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var toRecipients = GetRecipientsFromTextBox(txtTo.Text);
            if (toRecipients.Count == 0)
            {
                MessageBox.Show("Bitte geben Sie mindestens einen Empfänger an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                MessageBox.Show("Bitte geben Sie einen Betreff an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SendEmail(toRecipients);
        }

        private bool ValidateServerSettings()
        {
            if (string.IsNullOrWhiteSpace(txtHost.Text))
            {
                MessageBox.Show("Bitte geben Sie einen Host an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHost.Focus();
                return false;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Bitte geben Sie einen gültigen Port (1-65535) an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPort.Focus();
                return false;
            }

            return true;
        }

        private async void SendEmail(List<string> toRecipients)
        {
            try
            {
                // Validiere erneut und lade Settings
                if (!ValidateServerSettings())
                    return;

                LoadSettingsFromUI();

                btnSend.Enabled = false;
                pnlProgress.Visible = true;

                var ccRecipients = GetRecipientsFromTextBox(txtCC.Text);

                await _mailService!.SendMailAsync(
                    txtFrom.Text.Trim(),
                    toRecipients,
                    ccRecipients,
                    txtSubject.Text.Trim(),
                    txtBody.Text,
                    _selectedAttachments
                );

                pnlProgress.Visible = false;
                btnSend.Enabled = true;

                MessageBox.Show("E-Mail erfolgreich versendet!", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                pnlProgress.Visible = false;
                btnSend.Enabled = true;
                MessageBox.Show($"Fehler beim Versenden: {ex.Message}", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddAttachment_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Anhang auswählen";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (var fileName in openFileDialog.FileNames)
                    {
                        if (!_selectedAttachments.Contains(fileName))
                        {
                            _selectedAttachments.Add(fileName);
                        }
                    }

                    UpdateAttachmentsList();
                }
            }
        }

        private void BtnRemoveAttachment_Click(object sender, EventArgs e)
        {
            if (lstAttachments.SelectedItems.Count == 0)
                return;

            var selectedFileNames = lstAttachments.SelectedItems
                .Cast<object>()
                .Select(item => item?.ToString())
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            _selectedAttachments.RemoveAll(path => selectedFileNames.Contains(Path.GetFileName(path)));
            UpdateAttachmentsList();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void BtnDiagnostics_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHost.Text) || string.IsNullOrWhiteSpace(txtPort.Text))
            {
                MessageBox.Show(
                    "Bitte geben Sie Host und Port an, bevor Sie die Diagnose starten.",
                    "Hinweis",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtHost.Focus();
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Bitte geben Sie einen gültigen Port (1-65535) an.", "Validierung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPort.Focus();
                return;
            }

            var diagnosticsSettings = new SmtpSettings
            {
                Host = txtHost.Text.Trim(),
                Port = port,
                EnableSsl = chkEnableSsl.Checked,
                Timeout = 10000
            };

            var diagnosticsForm = new DiagnosticsForm(diagnosticsSettings);
            diagnosticsForm.ShowDialog(this);
        }

        private void UpdateAttachmentsList()
        {
            lstAttachments.Items.Clear();
            foreach (var attachment in _selectedAttachments)
            {
                lstAttachments.Items.Add(Path.GetFileName(attachment));
            }
        }

        private List<string> GetRecipientsFromTextBox(string text)
        {
            return text
                .Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();
        }

        private void ClearForm()
        {
            txtFrom.Clear();
            txtTo.Clear();
            txtCC.Clear();
            txtSubject.Clear();
            txtBody.Clear();
            _selectedAttachments.Clear();
            UpdateAttachmentsList();
        }
    }
}

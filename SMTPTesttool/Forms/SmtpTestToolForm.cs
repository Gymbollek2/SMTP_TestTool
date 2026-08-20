using System.Net.Mail;

namespace SMTPTesttool
{
    public partial class SmtpTestToolForm : Form
    {
        private static readonly Color ErrorBorderColor = Color.FromArgb(255, 145, 145);

        private readonly Dictionary<TextBox, Panel> _validationBorders = new();
        private SmtpMailService? _mailService;
        private List<string> _selectedAttachments = new();

        public SmtpTestToolForm()
        {
            InitializeComponent();

            using var iconStream = typeof(SmtpTestToolForm).Assembly
                .GetManifestResourceStream("SMTPTesttool.app.ico");

            if (iconStream is not null)
            {
                Icon = new Icon(iconStream);
            }
        }

        private void SmtpTestToolForm_Load(object sender, EventArgs e)
        {
            SetupUI();
            SetupValidationBorders();
            BringRequiredMarkersToFront();
        }

        private void SetupUI()
        {
            this.Text = "SMTP Testtool";
            this.Size = new Size(900, 810);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
        }

        private bool TryBuildSmtpSettings(out SmtpSettings settings)
        {
            settings = new SmtpSettings();

            if (string.IsNullOrWhiteSpace(txtHost.Text))
            {
                return false;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                return false;
            }

            settings = new SmtpSettings
            {
                Host = txtHost.Text.Trim(),
                Port = port,
                EnableSsl = chkEnableSsl.Checked,
                Timeout = 10000
            };

            return true;
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields(requireMailFields: true))
                return;

            if (!TryBuildSmtpSettings(out var smtpSettings))
                return;

            _mailService = new SmtpMailService(smtpSettings);
            var toRecipients = GetRecipientsFromTextBox(txtTo.Text);
            SendEmail(toRecipients);
        }

        private async void SendEmail(List<string> toRecipients)
        {
            try
            {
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
            if (!ValidateRequiredFields(requireMailFields: false))
                return;

            if (!TryBuildSmtpSettings(out var diagnosticsSettings))
                return;

            var diagnosticsForm = new DiagnosticsForm(diagnosticsSettings);
            diagnosticsForm.ShowDialog(this);
        }

        private void UpdateAttachmentsList()
        {
            lstAttachments.Items.Clear();
            long totalSizeInBytes = 0;

            foreach (var attachment in _selectedAttachments)
            {
                lstAttachments.Items.Add(Path.GetFileName(attachment));

                if (File.Exists(attachment))
                {
                    totalSizeInBytes += new FileInfo(attachment).Length;
                }
            }

            lblAttachments.Text = $"Anhänge: (Gesamtgröße: {FormatFileSize(totalSizeInBytes)})";
        }

        private static string FormatFileSize(long sizeInBytes)
        {
            const double bytesPerMegabyte = 1024d * 1024d;
            const double bytesPerGigabyte = bytesPerMegabyte * 1024d;

            return sizeInBytes >= bytesPerGigabyte
                ? $"{sizeInBytes / bytesPerGigabyte:0.##} GB"
                : $"{sizeInBytes / bytesPerMegabyte:0.##} MB";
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
            ClearFieldHighlights();
        }

        private void SetupValidationBorders()
        {
            WrapTextBoxWithBorder(txtHost);
            WrapTextBoxWithBorder(txtPort);
            WrapTextBoxWithBorder(txtFrom);
            WrapTextBoxWithBorder(txtTo);
            WrapTextBoxWithBorder(txtSubject);
        }

        private void BringRequiredMarkersToFront()
        {
            lblHostRequired.BringToFront();
            lblPortRequired.BringToFront();
            lblFromRequired.BringToFront();
            lblToRequired.BringToFront();
            lblSubjectRequired.BringToFront();
        }

        private void WrapTextBoxWithBorder(TextBox textBox)
        {
            var parent = textBox.Parent;
            if (parent is null)
            {
                return;
            }

            var borderPanel = new Panel
            {
                Name = $"pnlBorder_{textBox.Name}",
                BackColor = textBox.BackColor,
                Location = textBox.Location,
                Size = new Size(textBox.Width + 2, textBox.Height + 2),
                Anchor = textBox.Anchor,
                Margin = textBox.Margin,
                Padding = new Padding(1)
            };

            var childIndex = parent.Controls.GetChildIndex(textBox);
            parent.Controls.Add(borderPanel);
            parent.Controls.SetChildIndex(borderPanel, childIndex);

            textBox.Parent = borderPanel;
            textBox.Location = new Point(1, 1);
            textBox.Size = new Size(borderPanel.Width - 2, borderPanel.Height - 2);
            textBox.BorderStyle = BorderStyle.None;

            _validationBorders[textBox] = borderPanel;
        }

        private bool ValidateRequiredFields(bool requireMailFields)
        {
            var invalidFields = new List<TextBox>();
            var missingFieldNames = new List<string>();

            if (string.IsNullOrWhiteSpace(txtHost.Text))
            {
                invalidFields.Add(txtHost);
                missingFieldNames.Add("SMTP-Host");
            }

            if (!int.TryParse(txtPort.Text, out var port) || port < 1 || port > 65535)
            {
                invalidFields.Add(txtPort);
                missingFieldNames.Add("Port (1-65535)");
            }

            if (requireMailFields)
            {
                if (string.IsNullOrWhiteSpace(txtFrom.Text))
                {
                    invalidFields.Add(txtFrom);
                    missingFieldNames.Add("Absender");
                }

                if (GetRecipientsFromTextBox(txtTo.Text).Count == 0)
                {
                    invalidFields.Add(txtTo);
                    missingFieldNames.Add("Empfänger");
                }

                if (string.IsNullOrWhiteSpace(txtSubject.Text))
                {
                    invalidFields.Add(txtSubject);
                    missingFieldNames.Add("Betreff");
                }
            }

            HighlightInvalidFields(invalidFields);

            if (invalidFields.Count == 0)
            {
                return true;
            }

            MessageBox.Show(
                $"Bitte füllen Sie folgende Pflichtfelder aus:\n\n• {string.Join("\n• ", missingFieldNames)}",
                "Pflichtfelder fehlen",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            invalidFields[0].Focus();
            return false;
        }

        private void HighlightInvalidFields(IEnumerable<TextBox> invalidFields)
        {
            var invalidSet = invalidFields.ToHashSet();

            foreach (var entry in _validationBorders)
            {
                entry.Value.BackColor = invalidSet.Contains(entry.Key) ? ErrorBorderColor : entry.Key.BackColor;
            }
        }

        private void ClearFieldHighlights()
        {
            foreach (var entry in _validationBorders)
            {
                entry.Value.BackColor = entry.Key.BackColor;
            }
        }

        private void RequiredField_TextChanged(object sender, EventArgs e)
        {
            if (sender is not TextBox textBox || !_validationBorders.TryGetValue(textBox, out var borderPanel))
            {
                return;
            }

            var isValid = textBox switch
            {
                _ when textBox == txtPort => int.TryParse(txtPort.Text, out var port) && port >= 1 && port <= 65535,
                _ when textBox == txtTo => GetRecipientsFromTextBox(txtTo.Text).Count > 0,
                _ => !string.IsNullOrWhiteSpace(textBox.Text)
            };

            borderPanel.BackColor = isValid ? textBox.BackColor : ErrorBorderColor;
        }

        private void lstAttachments_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void lblHost_Click(object sender, EventArgs e)
        {

        }

        private void lblSubject_Click(object sender, EventArgs e)
        {

        }

        private void lblTo_Click(object sender, EventArgs e)
        {

        }

        private void lblTo_Click_1(object sender, EventArgs e)
        {

        }
    }
}

namespace SMTPTesttool
{
    public partial class DiagnosticsForm : Form
    {
        private readonly SmtpSettings _smtpSettings;
        private SmtpDiagnostics? _diagnostics;

        public DiagnosticsForm(SmtpSettings smtpSettings)
        {
            _smtpSettings = smtpSettings;
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void DiagnosticsForm_Load(object sender, EventArgs e)
        {
            _diagnostics = new SmtpDiagnostics(_smtpSettings);
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "SMTP Server Diagnose";
            this.Size = new Size(600, 500);
            this.BackColor = Color.FromArgb(240, 240, 240);
        }

        private async void BtnTestConnection_Click(object sender, EventArgs e)
        {
            btnTestConnection.Enabled = false;
            txtOutput.Text = FormatOutput(
                "SMTP-DIAGNOSE\n\n" +
                $"\n{_smtpSettings.Host}:{_smtpSettings.Port}\n\n" +
                "Bitte warten...");

            try
            {
                var (_, message, details) = await _diagnostics!.TestConnectionAsync();
                txtOutput.Text = FormatOutput($"{message}\n\n{details}");
            }
            catch (Exception ex)
            {
                txtOutput.Text = FormatOutput(
                    "❌ DIAGNOSEFEHLER\n\n" +
                    $"Geprüfter Host:Port:\n{_smtpSettings.Host}:{_smtpSettings.Port}\n\n" +
                    $"Fehlerdetails:\n{ex.Message}");
            }
            finally
            {
                btnTestConnection.Enabled = true;
            }
        }

        private async void BtnClearMailbox_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Sind Sie sicher? Dies löscht alle E-Mails auf dem Test-Server!",
                "Bestätigung",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            btnClearMailbox.Enabled = false;
            txtOutput.Text = "Leere Mailbox...";

            var (success, message) = await _diagnostics!.ClearMailboxAsync();

            txtOutput.Text = message;
            btnClearMailbox.Enabled = true;

            if (success)
            {
                MessageBox.Show("Mailbox erfolgreich geleert!", "Erfolg", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string FormatOutput(string text)
        {
            return text
                .Replace("\r\n\r\n", "  ║  ")
                .Replace("\n\n", "  ║  ")
                .Replace("\r\n", "  │  ")
                .Replace("\n", "  │  ");
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

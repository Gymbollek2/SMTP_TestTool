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
            txtOutput.Text = "Teste Verbindung...";

            var (success, message, details) = await _diagnostics!.TestConnectionAsync();

            txtOutput.Text = $"{message}\n\n{details}";
            btnTestConnection.Enabled = true;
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

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

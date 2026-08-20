namespace SMTPTesttool
{
    partial class DiagnosticsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private TextBox txtOutput;
        private Button btnTestConnection;
        private Button btnClearMailbox;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtOutput = new TextBox();
            btnTestConnection = new Button();
            btnClearMailbox = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(550, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SMTP Server Diagnose und Wartung";
            // 
            // txtOutput
            // 
            txtOutput.BackColor = Color.FromArgb(30, 30, 30);
            txtOutput.Font = new Font("Courier New", 10F);
            txtOutput.ForeColor = Color.FromArgb(0, 255, 0);
            txtOutput.Location = new Point(15, 50);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.ScrollBars = ScrollBars.Vertical;
            txtOutput.Size = new Size(550, 280);
            txtOutput.TabIndex = 1;
            txtOutput.Text = "Klicke auf einen Button, um zu beginnen...";
            // 
            // btnTestConnection
            // 
            btnTestConnection.BackColor = Color.FromArgb(70, 130, 180);
            btnTestConnection.Cursor = Cursors.Hand;
            btnTestConnection.FlatAppearance.BorderSize = 0;
            btnTestConnection.FlatStyle = FlatStyle.Flat;
            btnTestConnection.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTestConnection.ForeColor = Color.White;
            btnTestConnection.Location = new Point(15, 340);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(175, 40);
            btnTestConnection.TabIndex = 2;
            btnTestConnection.Text = "Verbindung testen";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += BtnTestConnection_Click;
            // 
            // btnClearMailbox
            // 
            btnClearMailbox.BackColor = Color.FromArgb(220, 100, 20);
            btnClearMailbox.Cursor = Cursors.Hand;
            btnClearMailbox.FlatAppearance.BorderSize = 0;
            btnClearMailbox.FlatStyle = FlatStyle.Flat;
            btnClearMailbox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearMailbox.ForeColor = Color.White;
            btnClearMailbox.Location = new Point(200, 340);
            btnClearMailbox.Name = "btnClearMailbox";
            btnClearMailbox.Size = new Size(175, 40);
            btnClearMailbox.TabIndex = 3;
            btnClearMailbox.Text = "Mailbox leeren";
            btnClearMailbox.UseVisualStyleBackColor = false;
            btnClearMailbox.Click += BtnClearMailbox_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(100, 100, 100);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(385, 340);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(180, 40);
            btnClose.TabIndex = 4;
            btnClose.Text = "Schließen";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += BtnClose_Click;
            // 
            // DiagnosticsForm
            // 
            ClientSize = new Size(615, 399);
            Controls.Add(lblTitle);
            Controls.Add(txtOutput);
            Controls.Add(btnTestConnection);
            Controls.Add(btnClearMailbox);
            Controls.Add(btnClose);
            Name = "DiagnosticsForm";
            Load += DiagnosticsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

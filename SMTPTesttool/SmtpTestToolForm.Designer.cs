namespace SMTPTesttool
{
    partial class SmtpTestToolForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Server Settings
        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private TextBox txtPort;
        private CheckBox chkEnableSsl;

        // Email Fields
        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblCC;
        private TextBox txtCC;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private TextBox txtBody;
        private Label lblAttachments;
        private ListBox lstAttachments;
        private Button btnAddAttachment;
        private Button btnRemoveAttachment;
        private Button btnSend;
        private Button btnClear;
        private Button btnDiagnostics;
        private Panel pnlProgress;
        private Label lblStatus;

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
            // Server Settings
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            chkEnableSsl = new CheckBox();

            // Email Labels
            lblFrom = new Label();
            lblTo = new Label();
            lblCC = new Label();
            lblSubject = new Label();
            lblBody = new Label();
            lblAttachments = new Label();

            // Email TextBoxes
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtCC = new TextBox();
            txtSubject = new TextBox();
            txtBody = new TextBox();

            // Attachments
            lstAttachments = new ListBox();
            btnAddAttachment = new Button();
            btnRemoveAttachment = new Button();

            // Buttons
            btnSend = new Button();
            btnClear = new Button();
            btnDiagnostics = new Button();

            // Progress
            pnlProgress = new Panel();
            lblStatus = new Label();

            // Configure Form
            this.Text = "SMTP Testtool";
            this.ClientSize = new Size(900, 810);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Configure Progress Panel
            pnlProgress.BackColor = Color.FromArgb(50, 50, 50);
            pnlProgress.Visible = false;
            pnlProgress.Dock = DockStyle.Fill;
            pnlProgress.BringToFront();

            lblStatus.AutoSize = false;
            lblStatus.Text = "E-Mail wird versendet...";
            lblStatus.ForeColor = Color.White;
            lblStatus.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Bounds = new Rectangle(0, 0, 900, 810);

            pnlProgress.Controls.Add(lblStatus);

            // ========== SERVER SETTINGS SECTION ==========
            // Host Label
            lblHost.Text = "SMTP Host:";
            lblHost.Location = new Point(20, 20);
            lblHost.Size = new Size(100, 20);
            lblHost.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Host TextBox
            txtHost.Location = new Point(20, 45);
            txtHost.Size = new Size(200, 30);
            txtHost.Font = new Font("Segoe UI", 10);
            txtHost.Text = "localhost";

            // Port Label
            lblPort.Text = "Port:";
            lblPort.Location = new Point(250, 20);
            lblPort.Size = new Size(100, 20);
            lblPort.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Port TextBox
            txtPort.Location = new Point(250, 45);
            txtPort.Size = new Size(100, 30);
            txtPort.Font = new Font("Segoe UI", 10);
            txtPort.Text = "1025";

            // SSL Checkbox
            chkEnableSsl.Text = "SSL/TLS aktivieren";
            chkEnableSsl.Location = new Point(380, 47);
            chkEnableSsl.Size = new Size(200, 25);
            chkEnableSsl.Font = new Font("Segoe UI", 10);
            chkEnableSsl.Checked = false;

            // Separator Line (Panel)
            var pnlSeparator = new Panel();
            pnlSeparator.BackColor = Color.FromArgb(200, 200, 200);
            pnlSeparator.Location = new Point(20, 85);
            pnlSeparator.Size = new Size(860, 1);
            this.Controls.Add(pnlSeparator);

            // ========== EMAIL SECTION ==========
            // Absender (From)
            lblFrom.Text = "Absender (Von):";
            lblFrom.Location = new Point(20, 100);
            lblFrom.Size = new Size(100, 20);
            lblFrom.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtFrom.Location = new Point(20, 125);
            txtFrom.Size = new Size(400, 30);
            txtFrom.Font = new Font("Segoe UI", 10);
            txtFrom.Multiline = false;

            // Empfänger (To)
            lblTo.Text = "Empfänger (An): (Semicolon oder Komma getrennt)";
            lblTo.Location = new Point(20, 165);
            lblTo.Size = new Size(500, 20);
            lblTo.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtTo.Location = new Point(20, 190);
            txtTo.Size = new Size(400, 60);
            txtTo.Font = new Font("Segoe UI", 10);
            txtTo.Multiline = true;
            txtTo.ScrollBars = ScrollBars.Vertical;

            // CC
            lblCC.Text = "CC: (Semicolon oder Komma getrennt)";
            lblCC.Location = new Point(450, 165);
            lblCC.Size = new Size(400, 20);
            lblCC.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtCC.Location = new Point(450, 190);
            txtCC.Size = new Size(400, 60);
            txtCC.Font = new Font("Segoe UI", 10);
            txtCC.Multiline = true;
            txtCC.ScrollBars = ScrollBars.Vertical;

            // Betreff (Subject)
            lblSubject.Text = "Betreff:";
            lblSubject.Location = new Point(20, 265);
            lblSubject.Size = new Size(100, 20);
            lblSubject.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtSubject.Location = new Point(20, 290);
            txtSubject.Size = new Size(830, 30);
            txtSubject.Font = new Font("Segoe UI", 10);
            txtSubject.Multiline = false;

            // Body/Content
            lblBody.Text = "Nachricht:";
            lblBody.Location = new Point(20, 330);
            lblBody.Size = new Size(100, 20);
            lblBody.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtBody.Location = new Point(20, 355);
            txtBody.Size = new Size(830, 130);
            txtBody.Font = new Font("Segoe UI", 10);
            txtBody.Multiline = true;
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.WordWrap = true;

            // Attachments Label
            lblAttachments.Text = "Anhänge:";
            lblAttachments.Location = new Point(20, 495);
            lblAttachments.Size = new Size(200, 20);
            lblAttachments.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Attachments List
            lstAttachments.Location = new Point(20, 520);
            lstAttachments.Size = new Size(600, 100);
            lstAttachments.Font = new Font("Segoe UI", 10);
            lstAttachments.BorderStyle = BorderStyle.Fixed3D;
            lstAttachments.SelectionMode = SelectionMode.MultiExtended;

            // Add Attachment Button
            btnAddAttachment.Text = "Anhang hinzufügen";
            btnAddAttachment.Location = new Point(630, 520);
            btnAddAttachment.Size = new Size(120, 35);
            btnAddAttachment.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAddAttachment.BackColor = Color.FromArgb(70, 130, 180);
            btnAddAttachment.ForeColor = Color.White;
            btnAddAttachment.FlatStyle = FlatStyle.Flat;
            btnAddAttachment.FlatAppearance.BorderSize = 0;
            btnAddAttachment.Cursor = Cursors.Hand;
            btnAddAttachment.Click += BtnAddAttachment_Click;

            // Remove Attachment Button
            btnRemoveAttachment.Text = "Entfernen";
            btnRemoveAttachment.Location = new Point(630, 565);
            btnRemoveAttachment.Size = new Size(120, 35);
            btnRemoveAttachment.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRemoveAttachment.BackColor = Color.FromArgb(220, 20, 60);
            btnRemoveAttachment.ForeColor = Color.White;
            btnRemoveAttachment.FlatStyle = FlatStyle.Flat;
            btnRemoveAttachment.FlatAppearance.BorderSize = 0;
            btnRemoveAttachment.Cursor = Cursors.Hand;
            btnRemoveAttachment.Click += BtnRemoveAttachment_Click;

            // Send Button
            btnSend.Text = "E-Mail Senden";
            btnSend.Location = new Point(630, 610);
            btnSend.Size = new Size(220, 40);
            btnSend.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSend.BackColor = Color.FromArgb(34, 139, 34);
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Cursor = Cursors.Hand;
            btnSend.Click += BtnSend_Click;

            // Clear Button
            btnClear.Text = "Formular löschen";
            btnClear.Location = new Point(20, 660);
            btnClear.Size = new Size(150, 35);
            btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClear.BackColor = Color.FromArgb(100, 100, 100);
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += BtnClear_Click;

            // Diagnostics Button
            btnDiagnostics.Text = "Server Diagnose";
            btnDiagnostics.Location = new Point(180, 660);
            btnDiagnostics.Size = new Size(150, 35);
            btnDiagnostics.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnDiagnostics.BackColor = Color.FromArgb(147, 112, 219);
            btnDiagnostics.ForeColor = Color.White;
            btnDiagnostics.FlatStyle = FlatStyle.Flat;
            btnDiagnostics.FlatAppearance.BorderSize = 0;
            btnDiagnostics.Cursor = Cursors.Hand;
            btnDiagnostics.Click += BtnDiagnostics_Click;

            // Add Controls
            this.Controls.Add(lblHost);
            this.Controls.Add(txtHost);
            this.Controls.Add(lblPort);
            this.Controls.Add(txtPort);
            this.Controls.Add(chkEnableSsl);

            this.Controls.Add(lblFrom);
            this.Controls.Add(txtFrom);
            this.Controls.Add(lblTo);
            this.Controls.Add(txtTo);
            this.Controls.Add(lblCC);
            this.Controls.Add(txtCC);
            this.Controls.Add(lblSubject);
            this.Controls.Add(txtSubject);
            this.Controls.Add(lblBody);
            this.Controls.Add(txtBody);
            this.Controls.Add(lblAttachments);
            this.Controls.Add(lstAttachments);
            this.Controls.Add(btnAddAttachment);
            this.Controls.Add(btnRemoveAttachment);
            this.Controls.Add(btnSend);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnDiagnostics);
            this.Controls.Add(pnlProgress);

            this.Load += SmtpTestToolForm_Load;
        }

        #endregion
    }
}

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
        private Label lblHostRequired;
        private Label lblPortRequired;
        private Label lblFromRequired;
        private Label lblToRequired;
        private Label lblSubjectRequired;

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
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            chkEnableSsl = new CheckBox();
            lblFrom = new Label();
            lblTo = new Label();
            lblCC = new Label();
            lblSubject = new Label();
            lblBody = new Label();
            lblAttachments = new Label();
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtCC = new TextBox();
            txtSubject = new TextBox();
            txtBody = new TextBox();
            lstAttachments = new ListBox();
            btnAddAttachment = new Button();
            btnRemoveAttachment = new Button();
            btnSend = new Button();
            btnClear = new Button();
            btnDiagnostics = new Button();
            pnlProgress = new Panel();
            lblStatus = new Label();
            lblHostRequired = new Label();
            lblFromRequired = new Label();
            lblToRequired = new Label();
            lblPortRequired = new Label();
            lblSubjectRequired = new Label();
            pnlSeparator = new Panel();
            pnlProgress.SuspendLayout();
            SuspendLayout();
            // 
            // lblHost
            // 
            lblHost.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHost.Location = new Point(20, 20);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(95, 20);
            lblHost.TabIndex = 1;
            lblHost.Text = "SMTP Host:";
            // 
            // txtHost
            // 
            txtHost.Font = new Font("Segoe UI", 10F);
            txtHost.Location = new Point(20, 45);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(200, 25);
            txtHost.TabIndex = 2;
            txtHost.TextChanged += RequiredField_TextChanged;
            // 
            // lblPort
            // 
            lblPort.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPort.Location = new Point(250, 20);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(100, 20);
            lblPort.TabIndex = 3;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Font = new Font("Segoe UI", 10F);
            txtPort.Location = new Point(250, 45);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 25);
            txtPort.TabIndex = 4;
            txtPort.TextChanged += RequiredField_TextChanged;
            // 
            // chkEnableSsl
            // 
            chkEnableSsl.Font = new Font("Segoe UI", 10F);
            chkEnableSsl.Location = new Point(380, 47);
            chkEnableSsl.Name = "chkEnableSsl";
            chkEnableSsl.Size = new Size(200, 25);
            chkEnableSsl.TabIndex = 5;
            chkEnableSsl.Text = "SSL/TLS aktivieren";
            // 
            // lblFrom
            // 
            lblFrom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFrom.Location = new Point(20, 100);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(120, 20);
            lblFrom.TabIndex = 6;
            lblFrom.Text = "Absender (Von):";
            // 
            // lblTo
            // 
            lblTo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTo.Location = new Point(20, 165);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(368, 20);
            lblTo.TabIndex = 8;
            lblTo.Text = "Empfänger (An): (Semicolon oder Komma getrennt)";
            lblTo.Click += lblTo_Click_1;
            // 
            // lblCC
            // 
            lblCC.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCC.Location = new Point(450, 165);
            lblCC.Name = "lblCC";
            lblCC.Size = new Size(400, 20);
            lblCC.TabIndex = 10;
            lblCC.Text = "CC: (Semicolon oder Komma getrennt)";
            // 
            // lblSubject
            // 
            lblSubject.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubject.Location = new Point(20, 265);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(100, 20);
            lblSubject.TabIndex = 12;
            lblSubject.Text = "Betreff:";
            // 
            // lblBody
            // 
            lblBody.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBody.Location = new Point(20, 330);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(100, 20);
            lblBody.TabIndex = 14;
            lblBody.Text = "Nachricht:";
            // 
            // lblAttachments
            // 
            lblAttachments.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAttachments.Location = new Point(20, 495);
            lblAttachments.Name = "lblAttachments";
            lblAttachments.Size = new Size(400, 20);
            lblAttachments.TabIndex = 16;
            lblAttachments.Text = "Anhänge:";
            // 
            // txtFrom
            // 
            txtFrom.Font = new Font("Segoe UI", 10F);
            txtFrom.Location = new Point(20, 125);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(400, 25);
            txtFrom.TabIndex = 7;
            txtFrom.TextChanged += RequiredField_TextChanged;
            // 
            // txtTo
            // 
            txtTo.Font = new Font("Segoe UI", 10F);
            txtTo.Location = new Point(20, 190);
            txtTo.Multiline = true;
            txtTo.Name = "txtTo";
            txtTo.ScrollBars = ScrollBars.Vertical;
            txtTo.Size = new Size(400, 60);
            txtTo.TabIndex = 9;
            txtTo.TextChanged += RequiredField_TextChanged;
            // 
            // txtCC
            // 
            txtCC.Font = new Font("Segoe UI", 10F);
            txtCC.Location = new Point(450, 190);
            txtCC.Multiline = true;
            txtCC.Name = "txtCC";
            txtCC.ScrollBars = ScrollBars.Vertical;
            txtCC.Size = new Size(400, 60);
            txtCC.TabIndex = 11;
            // 
            // txtSubject
            // 
            txtSubject.Font = new Font("Segoe UI", 10F);
            txtSubject.Location = new Point(20, 290);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(830, 25);
            txtSubject.TabIndex = 13;
            txtSubject.TextChanged += RequiredField_TextChanged;
            // 
            // txtBody
            // 
            txtBody.Font = new Font("Segoe UI", 10F);
            txtBody.Location = new Point(20, 355);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(830, 130);
            txtBody.TabIndex = 15;
            // 
            // lstAttachments
            // 
            lstAttachments.Font = new Font("Segoe UI", 10F);
            lstAttachments.Location = new Point(20, 520);
            lstAttachments.Name = "lstAttachments";
            lstAttachments.SelectionMode = SelectionMode.MultiExtended;
            lstAttachments.Size = new Size(600, 89);
            lstAttachments.TabIndex = 17;
            lstAttachments.SelectedIndexChanged += lstAttachments_SelectedIndexChanged;
            // 
            // btnAddAttachment
            // 
            btnAddAttachment.BackColor = Color.FromArgb(70, 130, 180);
            btnAddAttachment.Cursor = Cursors.Hand;
            btnAddAttachment.FlatAppearance.BorderSize = 0;
            btnAddAttachment.FlatStyle = FlatStyle.Flat;
            btnAddAttachment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddAttachment.ForeColor = Color.White;
            btnAddAttachment.Location = new Point(630, 520);
            btnAddAttachment.Name = "btnAddAttachment";
            btnAddAttachment.Size = new Size(120, 35);
            btnAddAttachment.TabIndex = 18;
            btnAddAttachment.Text = "Anhang hinzufügen";
            btnAddAttachment.UseVisualStyleBackColor = false;
            btnAddAttachment.Click += BtnAddAttachment_Click;
            // 
            // btnRemoveAttachment
            // 
            btnRemoveAttachment.BackColor = Color.FromArgb(220, 20, 60);
            btnRemoveAttachment.Cursor = Cursors.Hand;
            btnRemoveAttachment.FlatAppearance.BorderSize = 0;
            btnRemoveAttachment.FlatStyle = FlatStyle.Flat;
            btnRemoveAttachment.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRemoveAttachment.ForeColor = Color.White;
            btnRemoveAttachment.Location = new Point(630, 565);
            btnRemoveAttachment.Name = "btnRemoveAttachment";
            btnRemoveAttachment.Size = new Size(120, 35);
            btnRemoveAttachment.TabIndex = 19;
            btnRemoveAttachment.Text = "Entfernen";
            btnRemoveAttachment.UseVisualStyleBackColor = false;
            btnRemoveAttachment.Click += BtnRemoveAttachment_Click;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(34, 139, 34);
            btnSend.Cursor = Cursors.Hand;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(630, 610);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(220, 40);
            btnSend.TabIndex = 20;
            btnSend.Text = "E-Mail Senden";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += BtnSend_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(100, 100, 100);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(20, 660);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 35);
            btnClear.TabIndex = 21;
            btnClear.Text = "Formular löschen";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += BtnClear_Click;
            // 
            // btnDiagnostics
            // 
            btnDiagnostics.BackColor = Color.FromArgb(147, 112, 219);
            btnDiagnostics.Cursor = Cursors.Hand;
            btnDiagnostics.FlatAppearance.BorderSize = 0;
            btnDiagnostics.FlatStyle = FlatStyle.Flat;
            btnDiagnostics.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDiagnostics.ForeColor = Color.White;
            btnDiagnostics.Location = new Point(180, 660);
            btnDiagnostics.Name = "btnDiagnostics";
            btnDiagnostics.Size = new Size(150, 35);
            btnDiagnostics.TabIndex = 22;
            btnDiagnostics.Text = "Server Diagnose";
            btnDiagnostics.UseVisualStyleBackColor = false;
            btnDiagnostics.Click += BtnDiagnostics_Click;
            // 
            // pnlProgress
            // 
            pnlProgress.BackColor = Color.FromArgb(50, 50, 50);
            pnlProgress.Controls.Add(lblStatus);
            pnlProgress.Dock = DockStyle.Fill;
            pnlProgress.Location = new Point(0, 0);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new Size(900, 810);
            pnlProgress.TabIndex = 23;
            pnlProgress.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(900, 810);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "E-Mail wird versendet...";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Click += lblStatus_Click;
            // 
            // lblHostRequired
            // 
            lblHostRequired.AutoSize = true;
            lblHostRequired.BackColor = Color.Transparent;
            lblHostRequired.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHostRequired.ForeColor = Color.FromArgb(255, 120, 120);
            lblHostRequired.Location = new Point(99, 18);
            lblHostRequired.Name = "lblHostRequired";
            lblHostRequired.Size = new Size(16, 20);
            lblHostRequired.TabIndex = 40;
            lblHostRequired.Text = "*";
            // 
            // lblFromRequired
            // 
            lblFromRequired.AutoSize = true;
            lblFromRequired.BackColor = Color.Transparent;
            lblFromRequired.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFromRequired.ForeColor = Color.FromArgb(255, 120, 120);
            lblFromRequired.Location = new Point(136, 98);
            lblFromRequired.Name = "lblFromRequired";
            lblFromRequired.Size = new Size(16, 20);
            lblFromRequired.TabIndex = 42;
            lblFromRequired.Text = "*";
            // 
            // lblToRequired
            // 
            lblToRequired.AutoSize = true;
            lblToRequired.BackColor = Color.Transparent;
            lblToRequired.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblToRequired.ForeColor = Color.FromArgb(255, 120, 120);
            lblToRequired.Location = new Point(394, 163);
            lblToRequired.Name = "lblToRequired";
            lblToRequired.Size = new Size(16, 20);
            lblToRequired.TabIndex = 43;
            lblToRequired.Text = "*";
            // 
            // lblPortRequired
            // 
            lblPortRequired.AutoSize = true;
            lblPortRequired.BackColor = Color.Transparent;
            lblPortRequired.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPortRequired.ForeColor = Color.FromArgb(255, 120, 120);
            lblPortRequired.Location = new Point(287, 18);
            lblPortRequired.Name = "lblPortRequired";
            lblPortRequired.Size = new Size(16, 20);
            lblPortRequired.TabIndex = 41;
            lblPortRequired.Text = "*";
            // 
            // lblSubjectRequired
            // 
            lblSubjectRequired.AutoSize = true;
            lblSubjectRequired.BackColor = Color.Transparent;
            lblSubjectRequired.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubjectRequired.ForeColor = Color.FromArgb(255, 120, 120);
            lblSubjectRequired.Location = new Point(84, 263);
            lblSubjectRequired.Name = "lblSubjectRequired";
            lblSubjectRequired.Size = new Size(16, 20);
            lblSubjectRequired.TabIndex = 44;
            lblSubjectRequired.Text = "*";
            // 
            // pnlSeparator
            // 
            pnlSeparator.BackColor = Color.FromArgb(200, 200, 200);
            pnlSeparator.Location = new Point(20, 85);
            pnlSeparator.Name = "pnlSeparator";
            pnlSeparator.Size = new Size(860, 1);
            pnlSeparator.TabIndex = 0;
            // 
            // SmtpTestToolForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(900, 810);
            Controls.Add(pnlSeparator);
            Controls.Add(lblHost);
            Controls.Add(lblHostRequired);
            Controls.Add(txtHost);
            Controls.Add(lblPort);
            Controls.Add(lblPortRequired);
            Controls.Add(txtPort);
            Controls.Add(chkEnableSsl);
            Controls.Add(lblFrom);
            Controls.Add(lblFromRequired);
            Controls.Add(txtFrom);
            Controls.Add(lblTo);
            Controls.Add(lblToRequired);
            Controls.Add(txtTo);
            Controls.Add(lblCC);
            Controls.Add(txtCC);
            Controls.Add(lblSubject);
            Controls.Add(lblSubjectRequired);
            Controls.Add(txtSubject);
            Controls.Add(lblBody);
            Controls.Add(txtBody);
            Controls.Add(lblAttachments);
            Controls.Add(lstAttachments);
            Controls.Add(btnAddAttachment);
            Controls.Add(btnRemoveAttachment);
            Controls.Add(btnSend);
            Controls.Add(btnClear);
            Controls.Add(btnDiagnostics);
            Controls.Add(pnlProgress);
            MaximizeBox = false;
            Name = "SmtpTestToolForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SMTP Testtool";
            Load += SmtpTestToolForm_Load;
            pnlProgress.ResumeLayout(false);
            pnlProgress.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSeparator;
    }
}

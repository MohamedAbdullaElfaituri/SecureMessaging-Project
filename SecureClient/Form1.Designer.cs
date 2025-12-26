namespace SecureClient
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            btnStartListening = new Button();
            txtMyPort = new MaskedTextBox();
            label2 = new Label();
            txtMyName = new MaskedTextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            lblCertStatus = new Label();
            btnGetCert = new Button();
            txtCaIp = new MaskedTextBox();
            label4 = new Label();
            groupBox3 = new GroupBox();
            txtPeerPort = new MaskedTextBox();
            label3 = new Label();
            btnConnectPeer = new Button();
            txtPeerIp = new MaskedTextBox();
            label5 = new Label();
            txtLog = new RichTextBox();
            txtMessage = new MaskedTextBox();
            btnSend = new Button();
            openFileDialog1 = new OpenFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnStartListening);
            groupBox1.Controls.Add(txtMyPort);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtMyName);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(59, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(256, 165);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "1. My Identity Setup";
            // 
            // btnStartListening
            // 
            btnStartListening.BackColor = Color.LightGreen;
            btnStartListening.Location = new Point(14, 119);
            btnStartListening.Name = "btnStartListening";
            btnStartListening.Size = new Size(109, 23);
            btnStartListening.TabIndex = 4;
            btnStartListening.Text = "Start Listening";
            btnStartListening.UseVisualStyleBackColor = false;
            btnStartListening.Click += btnStartListening_Click;
            // 
            // txtMyPort
            // 
            txtMyPort.Location = new Point(109, 90);
            txtMyPort.Name = "txtMyPort";
            txtMyPort.Size = new Size(100, 23);
            txtMyPort.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 91);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 2;
            label2.Text = "Listening Port :";
            // 
            // txtMyName
            // 
            txtMyName.Location = new Point(109, 46);
            txtMyName.Name = "txtMyName";
            txtMyName.Size = new Size(100, 23);
            txtMyName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 46);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Username :";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblCertStatus);
            groupBox2.Controls.Add(btnGetCert);
            groupBox2.Controls.Add(txtCaIp);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(401, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(258, 165);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "2. Certificate Authority (CA)";
            // 
            // lblCertStatus
            // 
            lblCertStatus.AutoSize = true;
            lblCertStatus.ForeColor = Color.Red;
            lblCertStatus.Location = new Point(112, 91);
            lblCertStatus.Name = "lblCertStatus";
            lblCertStatus.Size = new Size(118, 15);
            lblCertStatus.TabIndex = 3;
            lblCertStatus.Text = "Status: No Certificate";
            // 
            // btnGetCert
            // 
            btnGetCert.Enabled = false;
            btnGetCert.Location = new Point(6, 87);
            btnGetCert.Name = "btnGetCert";
            btnGetCert.Size = new Size(97, 23);
            btnGetCert.TabIndex = 2;
            btnGetCert.Text = "Get Certificate";
            btnGetCert.UseVisualStyleBackColor = true;
            btnGetCert.Click += btnGetCert_Click;
            // 
            // txtCaIp
            // 
            txtCaIp.Location = new Point(99, 40);
            txtCaIp.Name = "txtCaIp";
            txtCaIp.Size = new Size(100, 23);
            txtCaIp.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 43);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 0;
            label4.Text = "CA IP Address :";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtPeerPort);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(btnConnectPeer);
            groupBox3.Controls.Add(txtPeerIp);
            groupBox3.Controls.Add(label5);
            groupBox3.Location = new Point(401, 196);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(258, 166);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "3. Connect to Friend (Peer)";
            // 
            // txtPeerPort
            // 
            txtPeerPort.Location = new Point(102, 64);
            txtPeerPort.Name = "txtPeerPort";
            txtPeerPort.Size = new Size(100, 23);
            txtPeerPort.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 64);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 3;
            label3.Text = "Friend's Port :";
            // 
            // btnConnectPeer
            // 
            btnConnectPeer.Enabled = false;
            btnConnectPeer.Location = new Point(17, 130);
            btnConnectPeer.Name = "btnConnectPeer";
            btnConnectPeer.Size = new Size(97, 23);
            btnConnectPeer.TabIndex = 2;
            btnConnectPeer.Text = "Connect";
            btnConnectPeer.UseVisualStyleBackColor = true;
            btnConnectPeer.Click += btnConnectPeer_Click;
            // 
            // txtPeerIp
            // 
            txtPeerIp.Location = new Point(102, 25);
            txtPeerIp.Name = "txtPeerIp";
            txtPeerIp.Size = new Size(100, 23);
            txtPeerIp.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 25);
            label5.Name = "label5";
            label5.Size = new Size(67, 15);
            label5.TabIndex = 0;
            label5.Text = "Friend's IP :";
            // 
            // txtLog
            // 
            txtLog.Location = new Point(26, 196);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(289, 222);
            txtLog.TabIndex = 7;
            txtLog.Text = "";
            txtLog.TextChanged += txtLog_TextChanged;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(390, 395);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(154, 23);
            txtMessage.TabIndex = 8;
            txtMessage.MaskInputRejected += txtMessage_MaskInputRejected;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(570, 415);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(102, 23);
            btnSend.TabIndex = 9;
            btnSend.Text = "Send Encrypted";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(txtLog);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private MaskedTextBox txtMyName;
        private Label label1;
        private MaskedTextBox txtMyPort;
        private Button btnStartListening;
        private GroupBox groupBox2;
        private Label lblCertStatus;
        private Button btnGetCert;
        private MaskedTextBox txtCaIp;
        private Label label4;
        private GroupBox groupBox3;
        private MaskedTextBox txtPeerPort;
        private Label label3;
        private Button btnConnectPeer;
        private MaskedTextBox txtPeerIp;
        private Label label5;
        private RichTextBox txtLog;
        private MaskedTextBox txtMessage;
        private Button btnSend;
        private OpenFileDialog openFileDialog1;
    }
}

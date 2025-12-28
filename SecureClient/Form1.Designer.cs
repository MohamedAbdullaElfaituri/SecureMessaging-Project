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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnStartListening = new System.Windows.Forms.Button();
            this.txtMyPort = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMyName = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblCertStatus = new System.Windows.Forms.Label();
            this.btnGetCert = new System.Windows.Forms.Button();
            this.txtCaIp = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtPeerPort = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnConnectPeer = new System.Windows.Forms.Button();
            this.txtPeerIp = new System.Windows.Forms.MaskedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.txtMessage = new System.Windows.Forms.MaskedTextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnStartListening);
            this.groupBox1.Controls.Add(this.txtMyPort);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtMyName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBox1.ForeColor = System.Drawing.Color.DimGray;
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(260, 180);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "1. My Identity Setup";
            // 
            // btnStartListening
            // 
            this.btnStartListening.BackColor = System.Drawing.Color.SeaGreen;
            this.btnStartListening.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartListening.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartListening.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnStartListening.ForeColor = System.Drawing.Color.White;
            this.btnStartListening.Location = new System.Drawing.Point(20, 130);
            this.btnStartListening.Name = "btnStartListening";
            this.btnStartListening.Size = new System.Drawing.Size(220, 35);
            this.btnStartListening.TabIndex = 4;
            this.btnStartListening.Text = "Start Listening";
            this.btnStartListening.UseVisualStyleBackColor = false;
            this.btnStartListening.Click += new System.EventHandler(this.btnStartListening_Click);
            // 
            // txtMyPort
            // 
            this.txtMyPort.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMyPort.Location = new System.Drawing.Point(110, 80);
            this.txtMyPort.Name = "txtMyPort";
            this.txtMyPort.Size = new System.Drawing.Size(130, 25);
            this.txtMyPort.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(17, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Listening Port :";
            // 
            // txtMyName
            // 
            this.txtMyName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMyName.Location = new System.Drawing.Point(110, 40);
            this.txtMyName.Name = "txtMyName";
            this.txtMyName.Size = new System.Drawing.Size(130, 25);
            this.txtMyName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(17, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Username :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblCertStatus);
            this.groupBox2.Controls.Add(this.btnGetCert);
            this.groupBox2.Controls.Add(this.txtCaIp);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBox2.ForeColor = System.Drawing.Color.DimGray;
            this.groupBox2.Location = new System.Drawing.Point(300, 20);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(260, 180);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "2. Certificate Authority (CA)";
            // 
            // lblCertStatus
            // 
            this.lblCertStatus.AutoSize = true;
            this.lblCertStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCertStatus.ForeColor = System.Drawing.Color.IndianRed;
            this.lblCertStatus.Location = new System.Drawing.Point(20, 90);
            this.lblCertStatus.Name = "lblCertStatus";
            this.lblCertStatus.Size = new System.Drawing.Size(126, 15);
            this.lblCertStatus.TabIndex = 3;
            this.lblCertStatus.Text = "Status: No Certificate";
            // 
            // btnGetCert
            // 
            this.btnGetCert.BackColor = System.Drawing.Color.SteelBlue;
            this.btnGetCert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetCert.Enabled = false;
            this.btnGetCert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetCert.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGetCert.ForeColor = System.Drawing.Color.White;
            this.btnGetCert.Location = new System.Drawing.Point(20, 130);
            this.btnGetCert.Name = "btnGetCert";
            this.btnGetCert.Size = new System.Drawing.Size(220, 35);
            this.btnGetCert.TabIndex = 2;
            this.btnGetCert.Text = "Get Certificate";
            this.btnGetCert.UseVisualStyleBackColor = false;
            this.btnGetCert.Click += new System.EventHandler(this.btnGetCert_Click);
            // 
            // txtCaIp
            // 
            this.txtCaIp.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtCaIp.Location = new System.Drawing.Point(110, 40);
            this.txtCaIp.Name = "txtCaIp";
            this.txtCaIp.Size = new System.Drawing.Size(130, 25);
            this.txtCaIp.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(17, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "CA IP Address :";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtPeerPort);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.btnConnectPeer);
            this.groupBox3.Controls.Add(this.txtPeerIp);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBox3.ForeColor = System.Drawing.Color.DimGray;
            this.groupBox3.Location = new System.Drawing.Point(580, 20);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(260, 180);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "3. Connect to Friend (Peer)";
            // 
            // txtPeerPort
            // 
            this.txtPeerPort.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPeerPort.Location = new System.Drawing.Point(110, 80);
            this.txtPeerPort.Name = "txtPeerPort";
            this.txtPeerPort.Size = new System.Drawing.Size(130, 25);
            this.txtPeerPort.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(17, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 15);
            this.label3.TabIndex = 3;
            this.label3.Text = "Friend's Port :";
            // 
            // btnConnectPeer
            // 
            this.btnConnectPeer.BackColor = System.Drawing.Color.SlateBlue;
            this.btnConnectPeer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnectPeer.Enabled = false;
            this.btnConnectPeer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnectPeer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnConnectPeer.ForeColor = System.Drawing.Color.White;
            this.btnConnectPeer.Location = new System.Drawing.Point(20, 130);
            this.btnConnectPeer.Name = "btnConnectPeer";
            this.btnConnectPeer.Size = new System.Drawing.Size(220, 35);
            this.btnConnectPeer.TabIndex = 2;
            this.btnConnectPeer.Text = "Connect";
            this.btnConnectPeer.UseVisualStyleBackColor = false;
            this.btnConnectPeer.Click += new System.EventHandler(this.btnConnectPeer_Click);
            // 
            // txtPeerIp
            // 
            this.txtPeerIp.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPeerIp.Location = new System.Drawing.Point(110, 40);
            this.txtPeerIp.Name = "txtPeerIp";
            this.txtPeerIp.Size = new System.Drawing.Size(130, 25);
            this.txtPeerIp.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(17, 43);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Friend's IP :";
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLog.ForeColor = System.Drawing.Color.LimeGreen;
            this.txtLog.Location = new System.Drawing.Point(20, 220);
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(820, 240);
            this.txtLog.TabIndex = 7;
            this.txtLog.Text = "";
            this.txtLog.TextChanged += new System.EventHandler(this.txtLog_TextChanged);
            // 
            // txtMessage
            // 
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtMessage.Location = new System.Drawing.Point(20, 480);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(660, 27);
            this.txtMessage.TabIndex = 8;
            this.txtMessage.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtMessage_MaskInputRejected);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(700, 478);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(140, 31);
            this.btnSend.TabIndex = 9;
            this.btnSend.Text = "Send Encrypted";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog1_FileOk);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(864, 531);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Secure Client - End-to-End Encryption";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox txtMyName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox txtMyPort;
        private System.Windows.Forms.Button btnStartListening;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblCertStatus;
        private System.Windows.Forms.Button btnGetCert;
        private System.Windows.Forms.MaskedTextBox txtCaIp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.MaskedTextBox txtPeerPort;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnConnectPeer;
        private System.Windows.Forms.MaskedTextBox txtPeerIp;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.MaskedTextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}
#nullable disable // Null hatalarını kapatır

using SecurityLibrary;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SecureClient
{
    public partial class Form1 : Form
    {
        // --- GLOBAL DEĞİŞKENLER ---
        private TcpListener _listener;
        private bool _isListening = false;

        // Kriptografik Veriler (RSA)
        private string _myPublicKey;
        private string _myPrivateKey;
        private CertificateModel _myCertificate;

        // Sohbet ve Şifreleme Verileri (AES - Master Key)
        private string _masterKey;
        private string _masterIV;

        // Açık olan bağlantıyı tutmak için (Mesajlaşma için gerekli)
        private TcpClient _activeClient;
        private NetworkStream _activeStream;

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false; // Arayüz donmalarını engellemek için pratik çözüm
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Form yüklenirken yapılacaklar
        }

        // --- 1. BÖLÜM: DİNLEMEYİ BAŞLAT ---
        private void btnStartListening_Click(object sender, EventArgs e)
        {
            try
            {
                // Boş port kontrolü
                if (string.IsNullOrWhiteSpace(txtMyPort.Text))
                {
                    MessageBox.Show("Lütfen bir Port numarası giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string name = txtMyName.Text;
                int port = int.Parse(txtMyPort.Text);

                Log($"Starting setup for {name}...");

                // A. RSA Anahtarlarını Oluştur
                Log("Generating RSA Key Pair...");
                RsaHelper.GenerateKeys(out _myPublicKey, out _myPrivateKey);
                Log("RSA Keys Generated.");

                // B. Sunucuyu Başlat
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                _isListening = true;

                // C. Arka Planda Dinle
                Thread serverThread = new Thread(ListenForIncomingConnection);
                serverThread.IsBackground = true;
                serverThread.Start();

                Log($"System is LISTENING on Port: {port}");

                // D. Arayüzü Kilitle
                btnStartListening.Enabled = false;
                txtMyName.Enabled = false;
                txtMyPort.Enabled = false;
                btnGetCert.Enabled = true;
            }
            catch (Exception ex)
            {
                Log("Error starting listener: " + ex.Message);
                MessageBox.Show("Dinleme hatası: " + ex.Message);
            }
        }

        // Arka Plandaki Sunucu Döngüsü
        private void ListenForIncomingConnection()
        {
            while (_isListening)
            {
                try
                {
                    TcpClient incomingClient = _listener.AcceptTcpClient();
                    string sourceIp = ((IPEndPoint)incomingClient.Client.RemoteEndPoint).Address.ToString();
                    Log($"Incoming connection from {sourceIp}!");

                    // Gelen kişiyi karşıla
                    Thread clientThread = new Thread(() => HandlePeerHandshake(incomingClient));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch { }
            }
        }

        // --- 2. BÖLÜM: CA'DAN SERTİFİKA AL ---
        private void btnGetCert_Click(object sender, EventArgs e)
        {
            string caIpAddress = txtCaIp.Text.Trim();
            int caPort = 5000;

            if (string.IsNullOrEmpty(caIpAddress))
            {
                MessageBox.Show("Lütfen CA IP adresini giriniz.", "Hata");
                return;
            }

            var request = new CertificateModel
            {
                SubjectName = txtMyName.Text,
                SubjectPublicKey = _myPublicKey
            };

            try
            {
                Log($"Connecting to CA at {caIpAddress}:{caPort}...");

                using (TcpClient client = new TcpClient(caIpAddress, caPort))
                using (NetworkStream stream = client.GetStream())
                {
                    // Gönder
                    string jsonRequest = JsonSerializer.Serialize(request);
                    byte[] dataToSend = Encoding.UTF8.GetBytes(jsonRequest);
                    stream.Write(dataToSend, 0, dataToSend.Length);
                    Log("Request sent to CA...");

                    // Al
                    byte[] buffer = new byte[8192];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string responseJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    var signedCert = JsonSerializer.Deserialize<CertificateModel>(responseJson);

                    if (signedCert != null && !string.IsNullOrEmpty(signedCert.DigitalSignature))
                    {
                        _myCertificate = signedCert;

                        lblCertStatus.Text = "SIGNED & VALID";
                        lblCertStatus.ForeColor = Color.Green;
                        Log($"Certificate Received! Serial: {_myCertificate.SerialNumber}");

                        btnGetCert.Enabled = false;
                        txtCaIp.Enabled = false;
                        btnConnectPeer.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"CA Error: {ex.Message}. Is CA running?");
                MessageBox.Show("CA'ya bağlanılamadı. IP adresini ve CA'nın açık olduğunu kontrol edin.");
            }
        }

        // --- 3. BÖLÜM: ARKADAŞA BAĞLAN (CLIENT 1 - INITIATOR) ---
        private void btnConnectPeer_Click(object sender, EventArgs e)
        {
            // 1. HATA KONTROLLERİ
            if (string.IsNullOrWhiteSpace(txtPeerIp.Text) || string.IsNullOrWhiteSpace(txtPeerPort.Text))
            {
                MessageBox.Show("Lütfen Arkadaşınızın IP adresini ve Port numarasını giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPeerPort.Text, out int peerPort))
            {
                MessageBox.Show("Port numarası sadece sayı olmalıdır!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_myCertificate == null)
            {
                Log("Error: Get a certificate first!");
                MessageBox.Show("Önce CA'dan sertifika almalısınız!", "Sertifika Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string peerIp = txtPeerIp.Text.Trim();

            try
            {
                Log($"Connecting to Peer at {peerIp}:{peerPort}...");
                _activeClient = new TcpClient(peerIp, peerPort);
                _activeStream = _activeClient.GetStream(); // Stream'i global değişkene ata

                Log("Connected! Starting Handshake...");

                // 2. Kendi Sertifikanı Gönder
                string myJson = JsonSerializer.Serialize(_myCertificate);
                byte[] certData = Encoding.UTF8.GetBytes(myJson);
                _activeStream.Write(certData, 0, certData.Length);
                Log("Step 1: Sent my Certificate.");

                // 3. Karşı Sertifikayı Al
                byte[] buffer = new byte[32000];
                int bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
                string peerCertJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                var peerCert = JsonSerializer.Deserialize<CertificateModel>(peerCertJson);
                Log($"Step 2: Received Peer Cert ({peerCert.SubjectName})");

                // 4. MASTER KEY ÜRET (AES)
                AesHelper.GenerateSessionKey(out _masterKey, out _masterIV);
                Log("Step 3: Generated AES Master Key.");

                // 5. Master Key'i Şifrele ve Gönder (RSA ile)
                string secretPayload = _masterKey + "|" + _masterIV;
                string encryptedMasterKey = RsaHelper.Encrypt(secretPayload, peerCert.SubjectPublicKey);

                byte[] keyData = Encoding.UTF8.GetBytes(encryptedMasterKey);
                _activeStream.Write(keyData, 0, keyData.Length);
                Log("Step 4: Sent Encrypted Master Key.");

                // SOHBETE HAZIRIZ
                Log("--- SECURE CHANNEL ESTABLISHED ---");
                btnSend.Enabled = true;

                // Mesaj dinleme döngüsünü başlat
                Thread chatThread = new Thread(ReceiveChatMessages);
                chatThread.IsBackground = true;
                chatThread.Start();
            }
            catch (Exception ex)
            {
                Log("Connection Error: " + ex.Message);
                MessageBox.Show("Bağlantı Hatası: " + ex.Message + "\nArkadaşının dinleme (Listening) modunda olduğundan emin ol.", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 4. BÖLÜM: GELEN BAĞLANTIYI KARŞILA (CLIENT 2 - RESPONDER) ---
        private void HandlePeerHandshake(TcpClient client)
        {
            try
            {
                _activeClient = client;
                _activeStream = client.GetStream();
                byte[] buffer = new byte[32000];

                // 1. Sertifika Al
                int bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
                string peerCertJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                var peerCert = JsonSerializer.Deserialize<CertificateModel>(peerCertJson);
                Log($"Handshake: Cert received from {peerCert.SubjectName}");

                // 2. Sertifika Gönder
                string myJson = JsonSerializer.Serialize(_myCertificate);
                byte[] certData = Encoding.UTF8.GetBytes(myJson);
                _activeStream.Write(certData, 0, certData.Length);
                Log("Handshake: Sent my Certificate.");

                // 3. Şifreli Master Key'i Al
                bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
                string encryptedMasterKey = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                // 4. Çöz (Decrypt)
                string decryptedPayload = RsaHelper.Decrypt(encryptedMasterKey, _myPrivateKey);
                string[] parts = decryptedPayload.Split('|');
                _masterKey = parts[0];
                _masterIV = parts[1];

                Log("Handshake: Master Key Decrypted successfully!");
                Log("--- SECURE CHANNEL ESTABLISHED ---");

                this.Invoke(new Action(() => btnSend.Enabled = true));

                // Mesaj dinlemeye başla
                ReceiveChatMessages();
            }
            catch (Exception ex)
            {
                Log("Handshake Error: " + ex.Message);
            }
        }

        // --- 5. BÖLÜM: SOHBET VE ŞİFRELEME (Chat) ---

        // Mesaj Gönderme Butonu
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMessage.Text) && !string.IsNullOrEmpty(_masterKey) && _activeStream != null)
            {
                try
                {
                    string plainText = txtMessage.Text;

                    // Şifrele (AES)
                    string encryptedMsg = AesHelper.Encrypt(plainText, _masterKey, _masterIV);

                    // Gönder
                    byte[] data = Encoding.UTF8.GetBytes(encryptedMsg);
                    _activeStream.Write(data, 0, data.Length);

                    Log($"ME: {plainText}");
                    Log($"[Encrypted sent]: {encryptedMsg}");

                    txtMessage.Clear();
                }
                catch (Exception ex)
                {
                    Log("Send Error: " + ex.Message);
                }
            }
            else
            {
                Log("Connection not ready.");
            }
        }

        // Mesajları Sürekli Dinleyen Metot
        private void ReceiveChatMessages()
        {
            try
            {
                byte[] buffer = new byte[4096];

                while (_activeClient.Connected)
                {
                    int bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string encryptedMsg = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    try
                    {
                        // Şifreyi Çöz (AES)
                        string plainText = AesHelper.Decrypt(encryptedMsg, _masterKey, _masterIV);

                        // Ekrana Bas

                        Log($"[Encrypted recv]: {encryptedMsg}");
                        Log($"FRIEND: {plainText}");
                    }
                    catch
                    {
                        Log($"FRIEND (Raw): {encryptedMsg}");
                    }
                }
            }
            catch
            {
                Log("Chat ended.");
            }
        }

        // --- YARDIMCI: Log Yazdırma ---
        private void Log(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action<string>(Log), msg);
            }
            else
            {
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        }

        // Gereksiz olaylar (Tasarımda yanlışlıkla tıkladıkların)
        private void txtLog_TextChanged(object sender, EventArgs e) { }
        private void txtMessage_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }

        private void btnSendFile_Click(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}

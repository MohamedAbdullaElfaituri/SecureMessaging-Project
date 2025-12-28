#nullable disable // Null hatalarını kapatır

using SecurityLibrary;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography; 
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

        // --- PROTOKOL DEĞİŞKENLERİ ---
        private string _myNonce;          // Benim ürettiğim rastgele sayı
        private string _peerNonce;        // Karşı taraftan gelen rastgele sayı
        private string _peerPublicKeyXml; // Arkadaşın Public Key'i
        private string _peerName;         // Arkadaşın ID'si

        // --- ANAHTARLAR ---
        private string _masterKey; // Km (Master Key) - Protokol şifrelemesi için
        private string _masterIV;

        private string _sessionKey; // Ks (Session Key) - Sohbet şifrelemesi için
        private string _sessionIV;

        // Bağlantı Nesneleri
        private TcpClient _activeClient;
        private NetworkStream _activeStream;

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // --- 1. BÖLÜM: DİNLEMEYİ BAŞLAT ---
        private void btnStartListening_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMyPort.Text))
                {
                    MessageBox.Show("Lütfen Port giriniz!", "Hata");
                    return;
                }

                string name = txtMyName.Text;
                int port = int.Parse(txtMyPort.Text);

                Log($"Setup for {name}...");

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

                Log($"System LISTENING on Port: {port}");

                btnStartListening.Enabled = false;
                txtMyName.Enabled = false;
                txtMyPort.Enabled = false;
                btnGetCert.Enabled = true;
            }
            catch (Exception ex)
            {
                Log("Error: " + ex.Message);
            }
        }

        private void ListenForIncomingConnection()
        {
            while (_isListening)
            {
                try
                {
                    TcpClient incomingClient = _listener.AcceptTcpClient();
                    string sourceIp = ((IPEndPoint)incomingClient.Client.RemoteEndPoint).Address.ToString();
                    Log($"Incoming connection from {sourceIp}!");

                    // Gelen kişiyi karşıla (RESPONDER ROLÜ)
                    Thread clientThread = new Thread(() => HandlePeerConnection_Responder(incomingClient));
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

            if (string.IsNullOrEmpty(caIpAddress)) { MessageBox.Show("CA IP giriniz.", "Hata"); return; }

            var request = new CertificateModel
            {
                SubjectName = txtMyName.Text,
                SubjectPublicKey = _myPublicKey
            };

            try
            {
                Log($"Connecting to CA at {caIpAddress}...");
                using (TcpClient client = new TcpClient(caIpAddress, caPort))
                using (NetworkStream stream = client.GetStream())
                {
                    string jsonRequest = JsonSerializer.Serialize(request);
                    byte[] dataToSend = Encoding.UTF8.GetBytes(jsonRequest);
                    stream.Write(dataToSend, 0, dataToSend.Length);
                    Log("Request sent to CA...");

                    byte[] buffer = new byte[8192];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string responseJson = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    var signedCert = JsonSerializer.Deserialize<CertificateModel>(responseJson);

                    if (signedCert != null && !string.IsNullOrEmpty(signedCert.DigitalSignature))
                    {
                        _myCertificate = signedCert;
                        lblCertStatus.Text = "SIGNED & VALID";
                        lblCertStatus.ForeColor = Color.Green;
                        Log($"Cert Received! Serial: {_myCertificate.SerialNumber}");

                        btnGetCert.Enabled = false;
                        txtCaIp.Enabled = false;
                        btnConnectPeer.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"CA Error: {ex.Message}");
            }
        }

        // --- 3. BÖLÜM: CLIENT 1 (INITIATOR) ---
        // Protokolü Başlatan Taraf (A)
        private void btnConnectPeer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPeerIp.Text) || string.IsNullOrWhiteSpace(txtPeerPort.Text))
            {
                MessageBox.Show("Arkadaş bilgileri eksik!", "Hata");
                return;
            }
            if (_myCertificate == null)
            {
                MessageBox.Show("Önce sertifika alın!", "Hata");
                return;
            }

            try
            {
                string peerIp = txtPeerIp.Text.Trim();
                int peerPort = int.Parse(txtPeerPort.Text);

                Log($"Connecting to Peer at {peerIp}:{peerPort}...");
                _activeClient = new TcpClient(peerIp, peerPort);
                _activeStream = _activeClient.GetStream();
                Log("Connected.");

                // --- FAZ 1: KIMLIK VE MASTER KEY (Km) PROTOKOLÜ ---
                PerformMasterKeyProtocol_Initiator();

                // --- FAZ 2: OTURUM ANAHTARI (Ks) PROTOKOLÜ ---
                PerformSessionKeyProtocol_Initiator();

                // --- FAZ 3: CHAT ---
                Log("--- SECURE CHAT READY (Using Session Key Ks) ---");
                btnSend.Enabled = true;
                Thread chatThread = new Thread(ReceiveChatMessages);
                chatThread.IsBackground = true;
                chatThread.Start();
            }
            catch (Exception ex)
            {
                Log("Connection Failed: " + ex.Message);
                MessageBox.Show(ex.Message);
            }
        }

        // --- 4. BÖLÜM: CLIENT 2 (RESPONDER) ---
        // Protokolü Karşılayan Taraf (B)
        private void HandlePeerConnection_Responder(TcpClient client)
        {
            try
            {
                _activeClient = client;
                _activeStream = client.GetStream();

                // --- FAZ 1: KIMLIK VE MASTER KEY (Km) ---
                PerformMasterKeyProtocol_Responder();

                // --- FAZ 2: OTURUM ANAHTARI (Ks) ---
                PerformSessionKeyProtocol_Responder();

                // --- FAZ 3: CHAT ---
                Log("--- SECURE CHAT READY (Using Session Key Ks) ---");
                this.Invoke(new Action(() => btnSend.Enabled = true));
                ReceiveChatMessages();
            }
            catch (Exception ex)
            {
                Log("Handshake Failed: " + ex.Message);
            }
        }

        // ==========================================================
        //        PROTOKOL FAZ 1: MASTER KEY ESTABLISHMENT
        // ==========================================================

        private void PerformMasterKeyProtocol_Initiator()
        {
            Log(">>> Starting Master Key Protocol (Phase 1)...");

            // 1. Sertifika Değişimi
            SendCertificate();
            var peerCert = ReceiveCertificate();
            _peerPublicKeyXml = peerCert.SubjectPublicKey;
            _peerName = peerCert.SubjectName;
            Log($"Cert exchanged with {_peerName}.");

            // 2. A -> B: E(PUb, [N1 || ID_A])
            _myNonce = GenerateNonce(); // N1
            string step1Payload = $"{_myNonce}||{txtMyName.Text}";
            string encryptedStep1 = RsaHelper.Encrypt(step1Payload, _peerPublicKeyXml);
            SendPacket("Step1_Auth", encryptedStep1);
            Log("Sent N1 || ID_A.");

            // 3. B -> A: E(PUa, [N1 || N2])
            var packet2 = ReceivePacket();
            string decryptedStep2 = RsaHelper.Decrypt(packet2.EncryptedPayload, _myPrivateKey);
            string[] parts = decryptedStep2.Split(new string[] { "||" }, StringSplitOptions.None);
            if (parts[0] != _myNonce) throw new Exception("Auth Failed: N1 mismatch!");
            _peerNonce = parts[1]; // N2
            Log("Verified N1. Received N2.");

            // 4. A -> B: E(PUb, N2)
            string encryptedStep3 = RsaHelper.Encrypt(_peerNonce, _peerPublicKeyXml);
            SendPacket("Step3_Auth", encryptedStep3);
            Log("Sent N2 back.");

            // 5. A -> B: Master Key (Encrypted) + Signature
            // Format: EncryptedKey ::: Signature

            AesHelper.GenerateSessionKey(out _masterKey, out _masterIV); // Master Key (Km) üret
            string kmPayload = $"{_masterKey}|{_masterIV}";

            // a) Anahtarı Şifrele (Gizlilik)
            string encryptedKm = RsaHelper.Encrypt(kmPayload, _peerPublicKeyXml);

            // b) Anahtarı İmzala (Kimlik)
            string signature = RsaHelper.SignData(kmPayload, _myPrivateKey);

            // c) Paketle
            string finalPayload = $"{encryptedKm}:::{signature}";

            SendPacket("Step4_Km", finalPayload);
            Log("Generated Master Key. Sent Encrypted Key & Signature.");
        }

        private void PerformMasterKeyProtocol_Responder()
        {
            Log(">>> Starting Master Key Protocol (Phase 1)...");

            // 1. Sertifika Değişimi
            var peerCert = ReceiveCertificate();
            _peerPublicKeyXml = peerCert.SubjectPublicKey;
            _peerName = peerCert.SubjectName;
            SendCertificate();
            Log($"Connection from {_peerName}.");

            // 2. Receive N1 || ID_A
            var packet1 = ReceivePacket();
            string decrypted1 = RsaHelper.Decrypt(packet1.EncryptedPayload, _myPrivateKey);
            string[] parts = decrypted1.Split(new string[] { "||" }, StringSplitOptions.None);
            _peerNonce = parts[0]; // N1
            Log($"Received N1 from {parts[1]}.");

            // 3. Send N1 || N2
            _myNonce = GenerateNonce(); // N2
            string step2Payload = $"{_peerNonce}||{_myNonce}";
            string encryptedStep2 = RsaHelper.Encrypt(step2Payload, _peerPublicKeyXml);
            SendPacket("Step2_Auth", encryptedStep2);
            Log("Sent N1 || N2.");

            // 4. Receive N2
            var packet3 = ReceivePacket();
            string decrypted3 = RsaHelper.Decrypt(packet3.EncryptedPayload, _myPrivateKey);
            if (decrypted3 != _myNonce) throw new Exception("Auth Failed: N2 mismatch!");
            Log("Verified N2.");

            // 5. Receive Master Key (Km)
            var packet4 = ReceivePacket();

            // Paketi ayır: [Şifreli Veri] ::: [İmza]
            string[] keyParts = packet4.EncryptedPayload.Split(new string[] { ":::" }, StringSplitOptions.None);
            if (keyParts.Length < 2) throw new Exception("Invalid Key Packet Format!");

            string encryptedKm = keyParts[0];
            string signature = keyParts[1];

            // a) Şifreyi Çöz (Decrypt)
            string decryptedKmPayload = RsaHelper.Decrypt(encryptedKm, _myPrivateKey);

            // b) İmzayı Doğrula (Verify)
            if (!RsaHelper.VerifyData(decryptedKmPayload, signature, _peerPublicKeyXml))
                throw new Exception("Digital Signature Invalid! Key might be tampered.");

            string[] kmIv = decryptedKmPayload.Split('|');
            _masterKey = kmIv[0];
            _masterIV = kmIv[1];
            Log("Master Key (Km) Decrypted & Signature Verified.");
        }

        // ==========================================================
        //        PROTOKOL FAZ 2: SESSION KEY ESTABLISHMENT
        // ==========================================================

        private void PerformSessionKeyProtocol_Initiator()
        {
            Log(">>> Starting Session Key Protocol (Phase 2)...");
            // 1. A -> B: ID_A || N1
            string n1 = GenerateNonce();
            string msg1 = $"{txtMyName.Text}||{n1}";
            SendPacket("S_Step1", msg1);
            Log("Sent ID_A || N1 (Session Req).");

            // 2. Receive E(Km, [Ks || ID_A || ID_B || f(N1) || N2])
            var packet2 = ReceivePacket();
            // Master Key ile çöz
            string decrypted2 = AesHelper.Decrypt(packet2.EncryptedPayload, _masterKey, _masterIV);
            string[] parts = decrypted2.Split(new string[] { "||" }, StringSplitOptions.None);

            string ks = parts[0];
            string ksIv = parts[1];
            string idA = parts[2];
            string idB = parts[3];
            string fN1 = parts[4];
            string n2 = parts[5];

            // Doğrulamalar
            if (idA != txtMyName.Text) throw new Exception("Session Proto: ID_A mismatch");
            if (idB != _peerName) throw new Exception("Session Proto: ID_B mismatch");
            if (fN1 != ComputeHash(n1)) throw new Exception("Session Proto: f(N1) mismatch");

            _sessionKey = ks;
            _sessionIV = ksIv;
            Log("Session Key (Ks) Received & Verified.");

            // 3. A -> B: E(Ks, f(N2))
            string fN2 = ComputeHash(n2);
            string encrypted3 = AesHelper.Encrypt(fN2, _sessionKey, _sessionIV);
            SendPacket("S_Step3", encrypted3);
            Log("Sent f(N2). Session Established.");
        }

        private void PerformSessionKeyProtocol_Responder()
        {
            Log(">>> Starting Session Key Protocol (Phase 2)...");

            // 1. Receive ID_A || N1
            var packet1 = ReceivePacket();
            string[] parts1 = packet1.EncryptedPayload.Split(new string[] { "||" }, StringSplitOptions.None);
            string idA = parts1[0];
            string n1 = parts1[1];
            Log($"Session Req from {idA}.");

            // 2. Generate Ks, N2. Send E(Km, [Ks || ID_A || ID_B || f(N1) || N2])
            AesHelper.GenerateSessionKey(out _sessionKey, out _sessionIV);
            string n2 = GenerateNonce();
            string fN1 = ComputeHash(n1);

            string payload2 = $"{_sessionKey}||{_sessionIV}||{idA}||{txtMyName.Text}||{fN1}||{n2}";
            string encrypted2 = AesHelper.Encrypt(payload2, _masterKey, _masterIV);
            SendPacket("S_Step2", encrypted2);
            Log("Generated Ks. Sent E(Km, Payload).");

            // 3. Receive E(Ks, f(N2))
            var packet3 = ReceivePacket();
            string decrypted3 = AesHelper.Decrypt(packet3.EncryptedPayload, _sessionKey, _sessionIV);

            if (decrypted3 != ComputeHash(n2)) throw new Exception("Session Proto: f(N2) Failed!");
            Log("Verified f(N2). Session Established.");
        }

        // --- CHAT ---
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMessage.Text) && !string.IsNullOrEmpty(_sessionKey))
            {
                try
                {
                    string plain = txtMessage.Text;
                    // Session Key (Ks) ile şifrele
                    string enc = AesHelper.Encrypt(plain, _sessionKey, _sessionIV);

                    // ÖNCE MESAJ (PLAIN), SONRA ŞİFRELİ (ENCRYPTED)
                    Log($"ME: {plain}");
                    Log($"[Encrypted sent]: {enc}");

                    byte[] data = Encoding.UTF8.GetBytes(enc);
                    _activeStream.Write(data, 0, data.Length);

                    txtMessage.Clear();
                }
                catch (Exception ex) { Log("Send Error: " + ex.Message); }
            }
        }

        private void ReceiveChatMessages()
        {
            try
            {
                byte[] buffer = new byte[4096];
                while (_activeClient.Connected)
                {
                    int bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;
                    string encMsg = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    if (encMsg.Contains("Step")) continue;

                    // ÖNCE ŞİFRELİ (ENCRYPTED), SONRA MESAJ (PLAIN)
                    Log($"[Encrypted recv]: {encMsg}");

                    try
                    {
                        // Session Key (Ks) ile çöz
                        string plain = AesHelper.Decrypt(encMsg, _sessionKey, _sessionIV);
                        Log($"FRIEND: {plain}");
                    }
                    catch
                    {
                        Log("Decryption failed for the message above.");
                    }
                }
            }
            catch { Log("Chat ended."); }
        }

        // --- HELPERS ---

        private void SendCertificate()
        {
            string json = JsonSerializer.Serialize(_myCertificate);
            byte[] data = Encoding.UTF8.GetBytes(json);
            _activeStream.Write(data, 0, data.Length);
            Thread.Sleep(50);
        }

        private CertificateModel ReceiveCertificate()
        {
            byte[] buffer = new byte[32000];
            int bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            return JsonSerializer.Deserialize<CertificateModel>(json);
        }

        private void SendPacket(string step, string payload)
        {
            var p = new HandshakePacket { Step = step, SenderId = txtMyName.Text, EncryptedPayload = payload };
            string json = JsonSerializer.Serialize(p);
            byte[] data = Encoding.UTF8.GetBytes(json);
            _activeStream.Write(data, 0, data.Length);
            Thread.Sleep(100);
        }

        private HandshakePacket ReceivePacket()
        {
            byte[] buffer = new byte[32000];
            int bytesRead = _activeStream.Read(buffer, 0, buffer.Length);
            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            return JsonSerializer.Deserialize<HandshakePacket>(json);
        }

        private string GenerateNonce()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] b = new byte[16];
                rng.GetBytes(b);
                return Convert.ToBase64String(b);
            }
        }

        private string ComputeHash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private void Log(string msg)
        {
            if (txtLog.InvokeRequired) txtLog.Invoke(new Action<string>(Log), msg);
            else
            {
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}{Environment.NewLine}");
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        }

        // Dummy handlers
        private void txtLog_TextChanged(object sender, EventArgs e) { }
        private void txtMessage_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void btnSendFile_Click(object sender, EventArgs e) { }
        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e) { }
    }

    [Serializable]
    public class HandshakePacket
    {
        public string Step { get; set; }
        public string SenderId { get; set; }
        public string EncryptedPayload { get; set; }
    }
}
using SecurityLibrary;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

namespace CertificateAuthority_CA
{
    public partial class Form1 : Form
    {
        private TcpListener _server;
        private Thread _listeningThread;
        private bool _isRunning = false;

        // CA RSA Keys
        private string _caPublicKey;
        private string _caPrivateKey;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (_isRunning) return;

            try
            {
                Log("Starting Certificate Authority...");
                Log("Generating CA RSA Key Pair...");

                RsaHelper.GenerateKeys(out _caPublicKey, out _caPrivateKey);

                Log("CA Public Key:");
                Log(_caPublicKey);
                Log("CA Keys are ready.");

                _server = new TcpListener(IPAddress.Any, 5000);
                _server.Start();
                _isRunning = true;

                _listeningThread = new Thread(ListenForClients)
                {
                    IsBackground = true
                };
                _listeningThread.Start();

                lblStatus.Text = "Status: Running (Port 5000)";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                btnStartServer.Enabled = false;

                Log("CA is listening for certificate requests...");
            }
            catch (Exception ex)
            {
                Log("Error: " + ex.Message);
            }
        }

        private void ListenForClients()
        {
            while (_isRunning)
            {
                try
                {
                    TcpClient client = _server.AcceptTcpClient();
                    new Thread(() => HandleClient(client)) { IsBackground = true }.Start();
                }
                catch { }
            }
        }

        private void HandleClient(TcpClient client)
        {
            string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
            Invoke(new Action(() => Log($"Client connected: {clientIp}")));

            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[4096];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                if (bytesRead == 0) return;

                string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                var certRequest = JsonSerializer.Deserialize<CertificateModel>(json);

                if (certRequest == null) return;

                certRequest.IssuerName = "IZU_Root_CA";
                certRequest.SerialNumber = Guid.NewGuid().ToString();
                certRequest.ValidFrom = DateTime.Now;
                certRequest.ValidTo = DateTime.Now.AddYears(1);
                certRequest.SignatureAlgorithm = "SHA256WithRSA";

                string dataToSign =
                    certRequest.SubjectName +
                    certRequest.SubjectPublicKey +
                    certRequest.ValidFrom +
                    certRequest.ValidTo;

                certRequest.DigitalSignature =
                    RsaHelper.SignData(dataToSign, _caPrivateKey);

                string signedCertJson = JsonSerializer.Serialize(certRequest);
                byte[] response = Encoding.UTF8.GetBytes(signedCertJson);
                stream.Write(response, 0, response.Length);

                Invoke(new Action(() =>
                    Log($"Certificate issued for {certRequest.SubjectName}")
                ));
            }
            catch (Exception ex)
            {
                Invoke(new Action(() => Log("Client error: " + ex.Message)));
            }
            finally
            {
                client.Close();
            }
        }

        private void Log(string message)
        {
            if (txtLog.InvokeRequired)
                txtLog.Invoke(new Action<string>(Log), message);
            else
            {
                txtLog.AppendText($"[{DateTime.Now:T}] {message}{Environment.NewLine}");
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        }
    }
}

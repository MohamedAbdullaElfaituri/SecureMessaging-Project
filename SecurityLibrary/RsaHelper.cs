using System;
using System.Security.Cryptography;
using System.Text;

namespace SecurityLibrary
{
    public static class RsaHelper
    {
        // Generates a new RSA Key Pair (Public + Private)
        public static string GenerateKeys(out string publicKey, out string privateKey)
        {
            using (RSA rsa = RSA.Create(2048))
            {
                try
                {
                    publicKey = rsa.ToXmlString(false); // Public Key
                    privateKey = rsa.ToXmlString(true); // Private + Public Key
                    return "Keys Generated Successfully";
                }
                catch (Exception ex)
                {
                    publicKey = null;
                    privateKey = null;
                    return "Error generating keys: " + ex.Message;
                }
            }
        }

        // Signs the data using SHA256 with RSA
        public static string SignData(string dataToSign, string privateKeyXml)
        {
            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(privateKeyXml);
                byte[] dataBytes = Encoding.UTF8.GetBytes(dataToSign);

                byte[] signatureBytes = rsa.SignData(
                    dataBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );

                return Convert.ToBase64String(signatureBytes);
            }
        }

        // Verifies RSA signature using public key
        public static bool VerifyData(string originalData, string signature, string publicKeyXml)
        {
            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(publicKeyXml);
                byte[] dataBytes = Encoding.UTF8.GetBytes(originalData);
                byte[] signatureBytes = Convert.FromBase64String(signature);

                return rsa.VerifyData(
                    dataBytes,
                    signatureBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1
                );
            }
        }

        // RSA Encryption using Public Key (OAEP Padding)
        public static string Encrypt(string plainText, string publicKeyXml)
        {
            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(publicKeyXml);
                byte[] dataBytes = Encoding.UTF8.GetBytes(plainText);

                byte[] encryptedBytes = rsa.Encrypt(
                    dataBytes,
                    RSAEncryptionPadding.OaepSHA256
                );

                return Convert.ToBase64String(encryptedBytes);
            }
        }

        // RSA Decryption using Private Key (OAEP Padding)
        public static string Decrypt(string cipherText, string privateKeyXml)
        {
            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(privateKeyXml);
                byte[] cipherBytes = Convert.FromBase64String(cipherText);

                byte[] decryptedBytes = rsa.Decrypt(
                    cipherBytes,
                    RSAEncryptionPadding.OaepSHA256
                );

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }
}

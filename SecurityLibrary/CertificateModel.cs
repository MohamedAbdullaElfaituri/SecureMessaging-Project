using System;
using System.Text;

namespace SecurityLibrary
{
    [Serializable]
    public class CertificateModel
    {
        // Unique identifier for the certificate
        public string SerialNumber { get; set; }

        // Identity of the certificate owner (e.g., Client1)
        public string SubjectName { get; set; }

        // Authority who issued the certificate (CA)
        public string IssuerName { get; set; }

        // Start date of validity
        public DateTime ValidFrom { get; set; }

        // End date of validity
        public DateTime ValidTo { get; set; }

        // Algorithm used for signing (e.g., SHA256WithRSA)
        public string SignatureAlgorithm { get; set; } = "SHA256WithRSA";

        // The owner's Public Key (Stored as XML string)
        public string SubjectPublicKey { get; set; }

        // Digital Signature of the CA (Encrypted Hash)
        public string DigitalSignature { get; set; }

        /// <summary>
        /// Returns the canonical string representation of the certificate
        /// This data is hashed and signed by the CA
        /// </summary>
        public string GetCertificateDataForSigning()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(SerialNumber);
            sb.Append(SubjectName);
            sb.Append(IssuerName);
            sb.Append(ValidFrom.ToUniversalTime().ToString("O"));
            sb.Append(ValidTo.ToUniversalTime().ToString("O"));
            sb.Append(SignatureAlgorithm);
            sb.Append(SubjectPublicKey);
            return sb.ToString();
        }

        /// <summary>
        /// Checks whether the certificate is within its validity period
        /// </summary>
        public bool IsValidByDate()
        {
            DateTime now = DateTime.UtcNow;
            return now >= ValidFrom && now <= ValidTo;
        }

        public override string ToString()
        {
            return $"Subject: {SubjectName}, Issuer: {IssuerName}, Serial: {SerialNumber}";
        }
    }
}

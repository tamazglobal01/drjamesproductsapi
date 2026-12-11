namespace drjamesapi.Model
{
    /// <summary>
    /// EMail settings
    /// </summary>
    public class EmailSettings
    {
        /// <summary>
        /// </summary>
        public string domain { get; set; } = string.Empty;
        /// <summary>
        /// This for email From Name (eg. SoWeRent)
        /// </summary>
        public string fromName { get; set; } = string.Empty;
        /// <summary>
        /// From email address (eg. info@sowerent.com)
        /// </summary>
        public string from { get; set; } = string.Empty;
        /// <summary>
        /// Mail sending user (eg. info@sowerent.com)
        /// </summary>
        public string userName { get; set; } = string.Empty;
        /// <summary>
        /// Mail sending user's password 
        /// </summary>
        public string password { get; set; } = string.Empty;
        /// <summary>
        /// Enable SSL 
        /// </summary>
        public bool enableSsl { get; set; }
        /// <summary>
        /// Mail sending server
        /// </summary>
        public string host { get; set; } = string.Empty;
        /// <summary>
        /// Mail sending port
        /// </summary>
        public int port { get; set; }
        /// <summary>
        /// Check whether the mail server's certificate was revoked. Keep true on the live server.
        /// Antivirus mail scanning (e.g. Avast) uses certificates that cannot be checked.
        /// </summary>
        public bool checkCertificateRevocation { get; set; } = true;
        /// <summary>
        /// To Email (admin)
        /// </summary>
        public string toEmail { get; set; } = string.Empty;
        /// <summary>
        /// To Email payment related (admin)
        /// </summary>
        public string toAdminPaymentEmail { get; set; } = string.Empty;
        /// <summary>
        /// To Email support/maintenance related (admin)
        /// </summary>
        public string toAdminSupportEmail { get; set; } = string.Empty;
        /// <summary>
        /// CC Email (admin)
        /// </summary>
        public string ccEmail { get; set; } = string.Empty;
        /// <summary>
        /// BCC Email (admin)
        /// </summary>
        public string bccEmail { get; set; } = string.Empty;
    }
}

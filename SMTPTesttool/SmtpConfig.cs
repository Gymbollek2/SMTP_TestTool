namespace SMTPTesttool
{
    public class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public bool EnableSsl { get; set; } = false;
        public int Timeout { get; set; } = 10000;
    }
}

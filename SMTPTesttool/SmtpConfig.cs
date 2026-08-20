namespace SMTPTesttool
{
    public class SmtpSettings
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 1025;
        public bool EnableSsl { get; set; } = false;
        public int Timeout { get; set; } = 10000;
    }
}

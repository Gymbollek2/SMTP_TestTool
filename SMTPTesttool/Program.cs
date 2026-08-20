using Microsoft.Extensions.Configuration;

namespace SMTPTesttool
{
    internal static class Program
    {
        public static SmtpSettings SmtpSettings { get; private set; } = new();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Load configuration
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            SmtpSettings = config.GetSection("SmtpSettings").Get<SmtpSettings>() ?? new SmtpSettings();

            Application.Run(new SmtpTestToolForm());
        }
    }
}
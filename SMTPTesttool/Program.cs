using Microsoft.Extensions.Configuration;
using System.Reflection;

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

            // Load embedded configuration
            var configBuilder = new ConfigurationBuilder();
            using var configStream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("SMTPTesttool.appsettings.json");

            if (configStream is not null)
            {
                configBuilder.AddJsonStream(configStream);
            }

            var config = configBuilder.Build();

            SmtpSettings = config.GetSection("SmtpSettings").Get<SmtpSettings>() ?? new SmtpSettings();

            Application.Run(new SmtpTestToolForm());
        }
    }
}
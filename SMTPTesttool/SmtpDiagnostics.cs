using System.Net;
using System.Net.Sockets;

namespace SMTPTesttool
{
    public class SmtpDiagnostics
    {
        private readonly SmtpSettings _settings;

        public SmtpDiagnostics(SmtpSettings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// Testet die Verbindung zum SMTP-Server und gibt Diagnose-Informationen zurück
        /// </summary>
        public async Task<(bool success, string message, string details)> TestConnectionAsync()
        {
            try
            {
                using (var client = new TcpClient())
                {
                    // Verbindungstimeout: 5 Sekunden
                    var cts = new System.Threading.CancellationTokenSource(5000);
                    await client.ConnectAsync(_settings.Host, _settings.Port, cts.Token);

                    // Verbindung erfolgreich
                    var message = $"✅ Erfolgreich verbunden mit {_settings.Host}:{_settings.Port}";
                    var details = "Der SMTP-Server antwortet. Wenn trotzdem E-Mails nicht versendet werden, " +
                                  "liegt das möglicherweise an einer vollen Mailbox des Test-Servers.\n\n" +
                                  "Lösung:\n" +
                                  "1. MailHog/Mailpit Web-UI aufrufen (http://localhost:1025 oder :8025)\n" +
                                  "2. Alle E-Mails löschen\n" +
                                  "3. Den Server neu starten";

                    return (true, message, details);
                }
            }
            catch (OperationCanceledException)
            {
                var message = "❌ Verbindungszeitüberschreitung";
                var details = $"Der Server {_settings.Host}:{_settings.Port} antwortet nicht innerhalb von 5 Sekunden.\n\n" +
                              "Überprüfe:\n" +
                              "1. Läuft MailHog/Mailpit auf dem angegebenen Port?\n" +
                              "2. Ist die Firewall aktiviert?\n" +
                              "3. Sind Host und Port korrekt konfiguriert?";
                return (false, message, details);
            }
            catch (SocketException ex)
            {
                var message = "❌ Verbindungsfehler";
                var details = $"Details: {ex.Message}\n\n" +
                              "Der Server antwortet nicht. Überprüfe:\n" +
                              "1. Läuft MailHog/Mailpit wirklich?\n" +
                              "2. Nutzt es Port {_settings.Port}?\n" +
                              "3. Ist der Host \"{_settings.Host}\" korrekt?";
                return (false, message, details);
            }
            catch (Exception ex)
            {
                return (false, "❌ Fehler", $"Unerwarteter Fehler: {ex.Message}");
            }
        }

        /// <summary>
        /// Versucht, den MailHog-Server über die API zu leeren
        /// </summary>
        public async Task<(bool success, string message)> ClearMailboxAsync()
        {
            try
            {
                // MailHog API zum Löschen aller E-Mails
                using (var httpClient = new HttpClient())
                {
                    httpClient.Timeout = TimeSpan.FromSeconds(5);
                    var response = await httpClient.DeleteAsync("http://localhost:8025/api/v1/messages");

                    if (response.IsSuccessStatusCode)
                    {
                        return (true, "✅ Mailbox geleert! Alle E-Mails wurden gelöscht.");
                    }
                    else
                    {
                        return (false, $"❌ Fehler beim Leeren: HTTP {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"❌ Fehler: {ex.Message}\n\nMailHog Web-UI möglicherweise nicht auf Port 8025 verfügbar.\n" +
                        "Versuche, den MailHog-Server manuell zu stoppen und neu zu starten.");
            }
        }
    }
}

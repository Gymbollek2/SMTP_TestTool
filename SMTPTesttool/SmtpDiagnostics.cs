using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;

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
            var endpoint = $"{_settings.Host}:{_settings.Port}";

            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(
                    _settings.Timeout > 0 ? _settings.Timeout : 10000));
                using var client = new TcpClient();

                await client.ConnectAsync(_settings.Host, _settings.Port, timeout.Token);
                var networkStream = client.GetStream();
                var response = await ReadResponseAsync(networkStream, timeout.Token);

                if (response.Code != 220)
                {
                    throw new InvalidOperationException(
                        $"Der Server hat keinen gültigen SMTP-Begrüßungsstatus geliefert: {response.Text}");
                }

                var banner = response.Text;
                var writer = new StreamWriter(networkStream, new UTF8Encoding(false), leaveOpen: true)
                {
                    AutoFlush = true,
                    NewLine = "\r\n"
                };

                await writer.WriteLineAsync($"EHLO {Environment.MachineName}".AsMemory(), timeout.Token);
                var ehloResponse = await ReadResponseAsync(networkStream, timeout.Token);
                if (ehloResponse.Code != 250)
                {
                    throw new InvalidOperationException($"EHLO wurde vom Server abgelehnt: {ehloResponse.Text}");
                }

                var capabilities = ehloResponse.Lines
                    .Select(line => line.Length > 4 ? line[4..].Trim() : line.Trim())
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .ToList();
                var tlsInfo = "nicht aktiviert (unverschlüsselte Diagnose)";

                if (_settings.EnableSsl)
                {
                    if (!capabilities.Any(capability => capability.StartsWith("STARTTLS", StringComparison.OrdinalIgnoreCase)))
                    {
                        throw new InvalidOperationException(
                            "SSL ist aktiviert, aber der SMTP-Server bietet STARTTLS nicht an.");
                    }

                    await writer.WriteLineAsync("STARTTLS".AsMemory(), timeout.Token);
                    var startTlsResponse = await ReadResponseAsync(networkStream, timeout.Token);
                    if (startTlsResponse.Code != 220)
                    {
                        throw new InvalidOperationException($"STARTTLS wurde abgelehnt: {startTlsResponse.Text}");
                    }

                    using var sslStream = new SslStream(networkStream, leaveInnerStreamOpen: false);
                    await sslStream.AuthenticateAsClientAsync(new SslClientAuthenticationOptions
                    {
                        TargetHost = _settings.Host,
                        EnabledSslProtocols = SslProtocols.None
                    }, timeout.Token);

                    tlsInfo = $"aktiviert ({sslStream.SslProtocol}, {sslStream.CipherAlgorithm} {sslStream.CipherStrength} Bit)";
                    using var secureWriter = new StreamWriter(sslStream, new UTF8Encoding(false), leaveOpen: true)
                    {
                        AutoFlush = true,
                        NewLine = "\r\n"
                    };
                    await secureWriter.WriteLineAsync($"EHLO {Environment.MachineName}".AsMemory(), timeout.Token);
                    var secureEhloResponse = await ReadResponseAsync(sslStream, timeout.Token);
                    if (secureEhloResponse.Code == 250)
                    {
                        capabilities = secureEhloResponse.Lines
                            .Select(line => line.Length > 4 ? line[4..].Trim() : line.Trim())
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .ToList();
                    }
                }

                var remoteEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "unbekannt";
                var capabilityText = capabilities.Count > 0
                    ? string.Join("\n", capabilities.Select(capability => $"  - {capability}"))
                    : "  (keine Erweiterungen gemeldet)";
                var sizeCapability = capabilities.FirstOrDefault(capability =>
                    capability.StartsWith("SIZE", StringComparison.OrdinalIgnoreCase));
                var maximumMessageSize = FormatMaximumMessageSize(sizeCapability);
                var message = $"✅ SMTP-Server erfolgreich geprüft: {endpoint}";
                var details = "VERBINDUNG\n" +
                              $" {endpoint}\n" +
                              $"Aufgelöster Remote-Endpunkt: {remoteEndpoint}\n\n" +
                              "SMTP-SERVER\n" +
                              $"SMTP-Banner:\n{banner}\n\n" +
                              $"Maximale Nachrichtengröße: {maximumMessageSize}\n\n" +
                              "SICHERHEIT\n" +
                              $"TLS: {tlsInfo}\n\n" +
                              $"EHLO-FÄHIGKEITEN ({capabilities.Count})\n{capabilityText}\n\n" +
                              "Die Diagnose hat nur gelesen.\n" +
                              "Es wurde keine E-Mail versendet und keine Anmeldung durchgeführt.";

                return (true, message, details);
            }
            catch (OperationCanceledException)
            {
                var message = $"❌ Zeitüberschreitung bei {endpoint}";
                var details = $"Der Server {endpoint} hat nicht innerhalb des konfigurierten Zeitlimits geantwortet.\n\n" +
                              "Mögliche Ursachen:\n" +
                              "1. Läuft der SMTP-Server auf dem angegebenen Port?\n" +
                              "2. Ist die Firewall aktiviert?\n" +
                              "3. Sind Host und Port korrekt konfiguriert?";
                return (false, message, details);
            }
            catch (SocketException ex)
            {
                var message = $"❌ Verbindungsfehler bei {endpoint}";
                var details = $"Fehlerdetails:\n{ex.Message}\n\n" +
                              "Mögliche Ursachen:\n" +
                              $"1. Läuft der SMTP-Server wirklich auf Port {_settings.Port}?\n" +
                              $"2. Ist der Host \"{_settings.Host}\" korrekt?";
                return (false, message, details);
            }
            catch (Exception ex)
            {
                return (false, $"❌ SMTP-Prüfung fehlgeschlagen: {endpoint}",
                    $"Geprüfter Host:Port: {endpoint}\n\nFehlerdetails:\n{ex.Message}");
            }
        }

        private static async Task<SmtpResponse> ReadResponseAsync(Stream stream, CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(stream, Encoding.ASCII, detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024, leaveOpen: true);
            var lines = new List<string>();
            int? code = null;

            while (true)
            {
                var line = await reader.ReadLineAsync(cancellationToken)
                    ?? throw new IOException("Die Verbindung wurde vom SMTP-Server geschlossen.");
                lines.Add(line);

                if (line.Length >= 3 && int.TryParse(line[..3], out var lineCode))
                {
                    code ??= lineCode;
                    if (lineCode != code.Value || line.Length < 4 || line[3] != '-')
                        break;
                }
                else
                {
                    break;
                }
            }

            return new SmtpResponse(code ?? 0, string.Join("\n", lines), lines);
        }

        private static string FormatMaximumMessageSize(string? sizeCapability)
        {
            if (string.IsNullOrWhiteSpace(sizeCapability))
                return "vom Server nicht angegeben";

            var sizeParts = sizeCapability.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (sizeParts.Length < 2 || !long.TryParse(sizeParts[1], out var sizeInBytes) || sizeInBytes <= 0)
                return "vom Server nicht angegeben";

            const double bytesPerMegabyte = 1024d * 1024d;
            const double bytesPerGigabyte = bytesPerMegabyte * 1024d;

            if (sizeInBytes >= bytesPerGigabyte)
                return $"{sizeInBytes / bytesPerGigabyte:0.##} GB ({sizeInBytes:N0} Bytes)";

            return $"{sizeInBytes / bytesPerMegabyte:0.##} MB ({sizeInBytes:N0} Bytes)";
        }

        private sealed record SmtpResponse(int Code, string Text, IReadOnlyList<string> Lines);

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

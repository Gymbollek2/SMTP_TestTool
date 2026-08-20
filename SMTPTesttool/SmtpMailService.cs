using System.Net;
using System.Net.Mail;

namespace SMTPTesttool
{
    public class SmtpMailService
    {
        private readonly SmtpSettings _settings;

        public SmtpMailService(SmtpSettings settings)
        {
            _settings = settings;
        }

        public async Task SendMailAsync(
            string from,
            List<string> to,
            List<string> cc,
            string subject,
            string body,
            List<string> attachmentPaths)
        {
            try
            {
                using (var mailMessage = new MailMessage())
                {
                    mailMessage.From = new MailAddress(from);

                    foreach (var recipient in to)
                    {
                        if (!string.IsNullOrWhiteSpace(recipient))
                        {
                            mailMessage.To.Add(recipient.Trim());
                        }
                    }

                    foreach (var ccRecipient in cc)
                    {
                        if (!string.IsNullOrWhiteSpace(ccRecipient))
                        {
                            mailMessage.CC.Add(ccRecipient.Trim());
                        }
                    }

                    foreach (var attachmentPath in attachmentPaths)
                    {
                        if (!string.IsNullOrWhiteSpace(attachmentPath) && File.Exists(attachmentPath))
                        {
                            mailMessage.Attachments.Add(new Attachment(attachmentPath));
                        }
                    }

                    mailMessage.Subject = subject;
                    mailMessage.Body = body;
                    mailMessage.IsBodyHtml = true;

                    using (var smtpClient = new SmtpClient(_settings.Host, _settings.Port))
                    {
                        smtpClient.Timeout = _settings.Timeout;
                        smtpClient.EnableSsl = _settings.EnableSsl;
                        smtpClient.Credentials = new NetworkCredential();

                        await smtpClient.SendMailAsync(mailMessage);
                    }
                }
            }
            catch (SmtpException ex) when (ex.Message.Contains("552"))
            {
                throw new Exception(
                    "Fehler 552: Der Test-SMTP-Server hat seine maximale Speicherkapazität erreicht.\n\n" +
                    "Lösung:\n" +
                    "1. Öffne die 'Server Diagnose' (lila Button)\n" +
                    "2. Klicke auf 'Mailbox leeren'\n" +
                    "3. Versuche erneut zu senden\n\n" +
                    "Alternative: Besuche http://localhost:8025 und lösche alle E-Mails manuell.",
                    ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Fehler beim Versenden der E-Mail: {ex.Message}", ex);
            }
        }
    }
}

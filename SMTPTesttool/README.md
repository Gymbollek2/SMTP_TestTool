# SMTP Testtool - Lösungsanleitung für Fehler 552

## Problem: "552 5.3.4 - exceeded storage allocation"

Dieser Fehler tritt auf, wenn der Test-SMTP-Server (MailHog/Mailpit) seine maximale Speicherkapazität erreicht hat.

## Ursachen

- **Zu viele E-Mails** gespeichert auf dem Server
- **Server nicht neu gestartet** nach vorherigen Tests
- **Speicherlimit** des Servers erreicht (Standard: ~50MB)

## Lösungen

### Option 1: Mit dem SMTP Testtool (empfohlen)

1. Starte die **SMTP Testtool**-Anwendung
2. Klicke auf den Button **"Server Diagnose"** (lila Button unter dem Formular)
3. Klicke auf **"Mailbox leeren"**
4. Folge den Anweisungen in der Diagnose-Form
5. Jetzt solltest du E-Mails wieder versenden können

### Option 2: MailHog/Mailpit Web-UI

1. Öffne deinen Browser
2. Navigiere zu: **http://localhost:8025** (für MailHog) oder **http://localhost:8080** (für Mailpit)
3. Klicke oben rechts auf die **Trash/Löschen-Schaltfläche**
4. Bestätige das Löschen aller E-Mails
5. Versuche erneut, E-Mails zu versenden

### Option 3: MailHog/Mailpit Server neu starten

Starte deinen MailHog/Mailpit-Server neu:

**MailHog:**
```powershell
# Terminal beenden (Strg+C)
# Neu starten
mailhog
```

**Mailpit:**
```powershell
# Terminal beenden (Strg+C)
# Neu starten
mailpit
```

## Diagnose-Funktion nutzen

Das SMTP Testtool hat eine eingebaute **Diagnose-Funktion**:

### "Verbindung testen"
- Prüft, ob der SMTP-Server erreichbar ist
- Zeigt Hinweise bei Verbindungsproblemen

### "Mailbox leeren"
- Löscht alle E-Mails auf dem Test-Server über die API
- Setzt den Server praktisch zurück
- Funktioniert mit MailHog und Mailpit

## Konfiguration (appsettings.json)

Falls du einen anderen SMTP-Server verwenden möchtest:

```json
{
  "SmtpSettings": {
	"Host": "localhost",
	"Port": 1025,
	"EnableSsl": false,
	"Timeout": 10000
  }
}
```

- **Host**: IP-Adresse oder Hostname des SMTP-Servers
- **Port**: SMTP-Port (Standard bei MailHog: 1025)
- **EnableSsl**: SSL/TLS aktivieren (für Test-Server meist false)
- **Timeout**: Verbindungszeitüberschreitung in Millisekunden

## Häufig gestellte Fragen

**F: Die Diagnose sagt, der Server ist unerreichbar**
A: Stelle sicher, dass MailHog/Mailpit laufen. Überprüfe auch, dass der Port (1025) korrekt ist.

**F: "Mailbox leeren" funktioniert nicht**
A: Das bedeutet wahrscheinlich, dass die MailHog/Mailpit Web-UI nicht auf Port 8025/8080 läuft. Versuche, den Server neu zu starten.

**F: Kann ich einen echten SMTP-Server verwenden?**
A: Ja! Ändere die `appsettings.json` mit den Daten deines echten Servers. Beachte aber, dass dann echte E-Mails versendet werden.

## MailHog/Mailpit Installation

Wenn MailHog/Mailpit noch nicht installiert ist:

**MailHog (Empfohlen):**
```powershell
# Mit Chocolatey
choco install mailhog

# Oder manuell von https://github.com/mailhog/MailHog
```

**Mailpit (Alternative):**
```powershell
# Mit Chocolatey
choco install mailpit

# Oder von https://github.com/axllent/mailpit
```

## Kontakt / Fehler melden

Falls das Testtool nicht funktioniert, überprüfe:

1. ✅ SMTP-Server (MailHog/Mailpit) läuft
2. ✅ Port ist korrekt konfiguriert
3. ✅ Firewall blockiert nicht
4. ✅ appsettings.json ist im gleichen Verzeichnis wie die EXE

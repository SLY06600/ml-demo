# Emailing en Java et C#

Ce projet inclut une implémentation SMTP simple dans les deux langages :

- C# : `src/CSharp/Services/EmailService.cs`
- Java : `src/Java/EmailingService.java`

## Variables d'environnement

Définir les variables suivantes avant l'exécution :

- `SMTP_HOST` (ex: `smtp.gmail.com`)
- `SMTP_PORT` (ex: `587` pour STARTTLS côté C#, `465` pour SSL implicite côté Java)
- `SMTP_SENDER_EMAIL`
- `SMTP_SENDER_NAME` (optionnel, C#)
- `SMTP_USERNAME`
- `SMTP_PASSWORD`
- `SMTP_SSL` (`true` ou `false`)

## Utilisation C#

La CLI supporte maintenant la commande `email` :

```bash
dotnet run -- email destinataire@example.com "Sujet" "Message de test"
```

## Utilisation Java

Compiler puis exécuter :

```bash
javac src/Java/EmailingService.java
java src.Java.EmailingService destinataire@example.com "Sujet" "Message de test"
```

## Notes importantes

- C# utilise `SmtpClient` avec SSL activable via `SMTP_SSL`.
- Java utilise une connexion SMTP socket (SSL implicite si `SMTP_SSL=true`).
- Pour un serveur SMTP en `587` avec STARTTLS obligatoire côté Java, utiliser un serveur en SSL implicite (`465`) ou ajouter une implémentation STARTTLS.
- Ne jamais committer vos identifiants SMTP dans le code.

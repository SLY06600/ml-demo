using System;
using System.Net;
using System.Net.Mail;

namespace MachineLearningApp.Services
{
    public sealed class EmailOptions
    {
        public string SmtpHost { get; init; } = string.Empty;
        public int SmtpPort { get; init; } = 587;
        public string SenderEmail { get; init; } = string.Empty;
        public string SenderName { get; init; } = "MachineLearningApp";
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public bool EnableSsl { get; init; } = true;

        public static EmailOptions FromEnvironment()
        {
            var host = Environment.GetEnvironmentVariable("SMTP_HOST") ?? string.Empty;
            var portValue = Environment.GetEnvironmentVariable("SMTP_PORT");
            var senderEmail = Environment.GetEnvironmentVariable("SMTP_SENDER_EMAIL") ?? string.Empty;
            var senderName = Environment.GetEnvironmentVariable("SMTP_SENDER_NAME") ?? "MachineLearningApp";
            var username = Environment.GetEnvironmentVariable("SMTP_USERNAME") ?? string.Empty;
            var password = Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? string.Empty;
            var sslValue = Environment.GetEnvironmentVariable("SMTP_SSL");

            var port = int.TryParse(portValue, out var parsedPort) ? parsedPort : 587;
            var enableSsl = !string.IsNullOrWhiteSpace(sslValue)
                ? sslValue.Equals("true", StringComparison.OrdinalIgnoreCase)
                : true;

            return new EmailOptions
            {
                SmtpHost = host,
                SmtpPort = port,
                SenderEmail = senderEmail,
                SenderName = senderName,
                Username = username,
                Password = password,
                EnableSsl = enableSsl
            };
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(SmtpHost))
                throw new InvalidOperationException("SMTP_HOST est requis.");
            if (SmtpPort <= 0)
                throw new InvalidOperationException("SMTP_PORT doit être supérieur à 0.");
            if (string.IsNullOrWhiteSpace(SenderEmail))
                throw new InvalidOperationException("SMTP_SENDER_EMAIL est requis.");
            if (string.IsNullOrWhiteSpace(Username))
                throw new InvalidOperationException("SMTP_USERNAME est requis.");
            if (string.IsNullOrWhiteSpace(Password))
                throw new InvalidOperationException("SMTP_PASSWORD est requis.");
        }
    }

    public sealed class EmailService
    {
        private readonly EmailOptions _options;

        public EmailService(EmailOptions options)
        {
            _options = options;
            _options.Validate();
        }

        public void SendEmail(string to, string subject, string body, bool isHtml = false)
        {
            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("Le destinataire est requis.", nameof(to));

            using var message = new MailMessage
            {
                From = new MailAddress(_options.SenderEmail, _options.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            message.To.Add(to);

            using var client = new SmtpClient(_options.SmtpHost, _options.SmtpPort)
            {
                EnableSsl = _options.EnableSsl,
                Credentials = new NetworkCredential(_options.Username, _options.Password)
            };

            client.Send(message);
        }
    }

    public static class EmailDemo
    {
        public static void RunFromEnvironment(string to, string subject, string body, bool isHtml = false)
        {
            var options = EmailOptions.FromEnvironment();
            var emailService = new EmailService(options);
            emailService.SendEmail(to, subject, body, isHtml);
            Console.WriteLine($"Email envoyé avec succès vers {to}.");
        }
    }
}

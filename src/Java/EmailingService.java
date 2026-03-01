
import javax.net.ssl.SSLSocket;
import javax.net.ssl.SSLSocketFactory;
import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.net.Socket;
import java.nio.charset.StandardCharsets;
import java.util.Base64;

public class EmailingService {

    public static final class EmailOptions {
        public final String smtpHost;
        public final int smtpPort;
        public final String senderEmail;
        public final String username;
        public final String password;
        public final boolean sslEnabled;

        public EmailOptions(String smtpHost, int smtpPort, String senderEmail, String username, String password, boolean sslEnabled) {
            this.smtpHost = smtpHost;
            this.smtpPort = smtpPort;
            this.senderEmail = senderEmail;
            this.username = username;
            this.password = password;
            this.sslEnabled = sslEnabled;
        }

        public static EmailOptions fromEnvironment() {
            String host = env("SMTP_HOST");
            int port = parseIntOrDefault(System.getenv("SMTP_PORT"), 465);
            String sender = env("SMTP_SENDER_EMAIL");
            String username = env("SMTP_USERNAME");
            String password = env("SMTP_PASSWORD");
            boolean ssl = parseBooleanOrDefault(System.getenv("SMTP_SSL"), true);
            return new EmailOptions(host, port, sender, username, password, ssl);
        }

        public void validate() {
            if (smtpHost == null || smtpHost.isBlank()) {
                throw new IllegalStateException("SMTP_HOST est requis.");
            }
            if (smtpPort <= 0) {
                throw new IllegalStateException("SMTP_PORT doit être supérieur à 0.");
            }
            if (senderEmail == null || senderEmail.isBlank()) {
                throw new IllegalStateException("SMTP_SENDER_EMAIL est requis.");
            }
            if (username == null || username.isBlank()) {
                throw new IllegalStateException("SMTP_USERNAME est requis.");
            }
            if (password == null || password.isBlank()) {
                throw new IllegalStateException("SMTP_PASSWORD est requis.");
            }
        }

        private static String env(String key) {
            String value = System.getenv(key);
            return value == null ? "" : value;
        }

        private static int parseIntOrDefault(String value, int defaultValue) {
            if (value == null || value.isBlank()) {
                return defaultValue;
            }
            try {
                return Integer.parseInt(value);
            } catch (NumberFormatException ex) {
                return defaultValue;
            }
        }

        private static boolean parseBooleanOrDefault(String value, boolean defaultValue) {
            if (value == null || value.isBlank()) {
                return defaultValue;
            }
            return Boolean.parseBoolean(value);
        }
    }

    public static void sendEmail(EmailOptions options, String to, String subject, String body) throws IOException {
        options.validate();
        if (to == null || to.isBlank()) {
            throw new IllegalArgumentException("Le destinataire est requis.");
        }

        try (Socket socket = createSocket(options);
             BufferedReader reader = new BufferedReader(new InputStreamReader(socket.getInputStream(), StandardCharsets.UTF_8));
             BufferedWriter writer = new BufferedWriter(new OutputStreamWriter(socket.getOutputStream(), StandardCharsets.UTF_8))) {

            readExpected(reader, "220");
            writeLine(writer, "EHLO localhost");
            readMultilineResponse(reader, "250");

            writeLine(writer, "AUTH LOGIN");
            readExpected(reader, "334");

            writeLine(writer, base64(options.username));
            readExpected(reader, "334");

            writeLine(writer, base64(options.password));
            readExpected(reader, "235");

            writeLine(writer, "MAIL FROM:<" + options.senderEmail + ">");
            readExpected(reader, "250");

            writeLine(writer, "RCPT TO:<" + to + ">");
            readExpected(reader, "250", "251");

            writeLine(writer, "DATA");
            readExpected(reader, "354");

            writeLine(writer, "From: " + options.senderEmail);
            writeLine(writer, "To: " + to);
            writeLine(writer, "Subject: " + subject);
            writeLine(writer, "MIME-Version: 1.0");
            writeLine(writer, "Content-Type: text/plain; charset=UTF-8");
            writeLine(writer, "");
            writeLine(writer, body);
            writeLine(writer, ".");
            readExpected(reader, "250");

            writeLine(writer, "QUIT");
            readExpected(reader, "221");
        }
    }

    public static void sendFromEnvironment(String to, String subject, String body) throws IOException {
        EmailOptions options = EmailOptions.fromEnvironment();
        sendEmail(options, to, subject, body);
        System.out.println("Email envoyé avec succès vers " + to + ".");
    }

    private static Socket createSocket(EmailOptions options) throws IOException {
        if (options.sslEnabled) {
            SSLSocketFactory sslSocketFactory = (SSLSocketFactory) SSLSocketFactory.getDefault();
            SSLSocket sslSocket = (SSLSocket) sslSocketFactory.createSocket(options.smtpHost, options.smtpPort);
            sslSocket.startHandshake();
            return sslSocket;
        }
        return new Socket(options.smtpHost, options.smtpPort);
    }

    private static String base64(String value) {
        return Base64.getEncoder().encodeToString(value.getBytes(StandardCharsets.UTF_8));
    }

    private static void writeLine(BufferedWriter writer, String line) throws IOException {
        writer.write(line);
        writer.write("\r\n");
        writer.flush();
    }

    private static void readExpected(BufferedReader reader, String... codes) throws IOException {
        String line = reader.readLine();
        if (line == null) {
            throw new IOException("Réponse SMTP vide.");
        }

        for (String code : codes) {
            if (line.startsWith(code)) {
                return;
            }
        }

        throw new IOException("Réponse SMTP inattendue: " + line);
    }

    private static void readMultilineResponse(BufferedReader reader, String expectedCode) throws IOException {
        String line;
        do {
            line = reader.readLine();
            if (line == null) {
                throw new IOException("Réponse SMTP vide.");
            }
            if (!line.startsWith(expectedCode)) {
                throw new IOException("Réponse SMTP inattendue: " + line);
            }
        } while (line.length() >= 4 && line.charAt(3) == '-');
    }

    public static void main(String[] args) {
        if (args.length < 3) {
            System.out.println("Usage: java src.Java.EmailingService <to> <subject> <message>");
            System.out.println("Variables d'environnement requises: SMTP_HOST, SMTP_PORT, SMTP_SENDER_EMAIL, SMTP_USERNAME, SMTP_PASSWORD, SMTP_SSL");
            return;
        }

        String to = args[0];
        String subject = args[1];
        String body = args[2];

        try {
            sendFromEnvironment(to, subject, body);
        } catch (Exception ex) {
            System.err.println("Erreur d'envoi email: " + ex.getMessage());
        }
    }
}

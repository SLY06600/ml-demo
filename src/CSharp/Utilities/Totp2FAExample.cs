// Pour utiliser la double authentification TOTP en C#, installez le package Otp.NET via NuGet.
// Exemple simple d'intégration dans un programme console.
using System;
// using OtpNet;  // Requires NuGet package OtpNet - install if needed

/*
class Totp2FAProgram
{
    static void Main(string[] args)
    {
        // 1. Générer un secret partagé (à stocker pour chaque utilisateur)
        var secretKey = KeyGeneration.GenerateRandomKey(20);
        var base32Secret = Base32Encoding.ToString(secretKey);
        Console.WriteLine($"Secret à enregistrer/scanner dans l'app: {base32Secret}");

        // 2. Générer un code TOTP (côté utilisateur, via Google Authenticator ou autre)
        var totp = new Totp(secretKey);
        var code = totp.ComputeTotp();
        Console.WriteLine($"Code actuel (pour test): {code}");

        // 3. Demander à l'utilisateur de saisir le code affiché dans son application
        Console.Write("Entrez le code de votre application d'authentification: ");
        var userCode = Console.ReadLine();

        // 4. Vérifier le code
        bool isValid = totp.VerifyTotp(userCode, out long timeStepMatched, VerificationWindow.RfcSpecifiedNetworkDelay);
        if (isValid)
            Console.WriteLine("Code valide. Authentification réussie.");
        else
            Console.WriteLine("Code invalide. Authentification échouée.");
    }
}
*/

using System;
using System.IO;

namespace MachineLearningApp
{
    public static class Fichier
    {
        public static void Main()
        {
            // Écriture dans le fichier
            using (var f = new StreamWriter("fichier.txt"))
            {
                f.WriteLine("Bonjour, ceci est une ligne dans le fichier.");
                f.WriteLine("Voici une autre ligne avec des données : " + Fonctions.Power(2, 3));
                f.WriteLine("Le résultat de la somme de 5 et 10 est : " + Fonctions.Sum(7, 10));

            }

            Console.WriteLine("Le fichier a été écrit avec succès.");

            // Lecture du fichier et affichage du contenu
            using (var reader = new StreamReader("fichier.txt"))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine("Contenu du fichier:");
                Console.WriteLine(content);
            }
        }
    }
}
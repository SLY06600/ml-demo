using System;
using MachineLearningApp;

namespace MachineLearningApp
{
    /// <summary>
    /// Programme de test pour générer les graphiques 3D de fonction coût
    /// </summary>
    public class TestGraphique3D
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Génération des Graphiques Machine Learning en C# ===\n");

            try
            {
                // Générer le graphique 3D de la fonction coût
                Console.WriteLine("Génération du graphique 3D de la fonction coût...");
                GraphiqueMachineLearning.CreerGraphiqueFonctionCout3D("graphique_fonction_cout_3d_csharp.html");

                Console.WriteLine("\n=== Génération terminée avec succès ===");
                Console.WriteLine("\nFichier créé : graphique_fonction_cout_3d_csharp.html");
                Console.WriteLine("Ouvrez ce fichier dans votre navigateur web pour voir la visualisation 3D interactive.");
                Console.WriteLine("\nLe graphique présente :");
                Console.WriteLine("  - Une surface 3D colorée avec l'échelle de couleurs Jet");
                Console.WriteLine("  - Des contours de niveau sur la surface");
                Console.WriteLine("  - Une visualisation interactive (rotation, zoom)");
                Console.WriteLine("  - Des minima et maxima locaux de la fonction coût");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErreur lors de la génération : {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine("\nAppuyez sur une touche pour quitter...");
            Console.ReadKey();
        }
    }
}

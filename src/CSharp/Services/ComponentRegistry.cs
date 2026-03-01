using System;
using System.Collections.Generic;
using MachineLearningApp.Graphics;

namespace MachineLearningApp.Services
{
    /// <summary>
    /// Registry centralisé pour gérer les graphiques et modèles ML disponibles
    /// </summary>
    public static class ComponentRegistry
    {
        private static Dictionary<string, Func<IGraphique>> _graphiques = new();
        private static Dictionary<string, Func<IModeleML>> _modeles = new();

        /// <summary>Enregistre un graphique</summary>
        public static void RegisterGraphique(string key, Func<IGraphique> factory)
        {
            _graphiques[key] = factory;
            Console.WriteLine($"✓ Graphique enregistré: {key}");
        }

        /// <summary>Enregistre un modèle ML</summary>
        public static void RegisterModele(string key, Func<IModeleML> factory)
        {
            _modeles[key] = factory;
            Console.WriteLine($"✓ Modèle ML enregistré: {key}");
        }

        /// <summary>Récupère tous les graphiques enregistrés</summary>
        public static IEnumerable<string> GetGraphiquesDisponibles()
            => _graphiques.Keys;

        /// <summary>Récupère tous les modèles ML enregistrés</summary>
        public static IEnumerable<string> GetModelesDisponibles()
            => _modeles.Keys;

        /// <summary>Crée une instance d'un graphique</summary>
        public static IGraphique? CreateGraphique(string key)
            => _graphiques.ContainsKey(key) ? _graphiques[key]() : null;

        /// <summary>Crée une instance d'un modèle ML</summary>
        public static IModeleML? CreateModele(string key)
            => _modeles.ContainsKey(key) ? _modeles[key]() : null;

        /// <summary>Affiche un rapport des composants enregistrés</summary>
        public static void AfficherRapport()
        {
            Console.WriteLine("\n=== Composants Enregistrés ===\n");

            if (_graphiques.Count > 0)
            {
                Console.WriteLine("📊 GRAPHIQUES:");
                foreach (var key in _graphiques.Keys)
                    Console.WriteLine($"  • {key}");
            }

            if (_modeles.Count > 0)
            {
                Console.WriteLine("\n🤖 MODÈLES ML:");
                foreach (var key in _modeles.Keys)
                    Console.WriteLine($"  • {key}");
            }

            Console.WriteLine();
        }

        /// <summary>Exécute tous les graphiques enregistrés</summary>
        public static void ExecuterTousLesGraphiques()
        {
            Console.WriteLine("\n🎨 GÉNÉRATION DE TOUS LES GRAPHIQUES...\n");
            foreach (var key in _graphiques.Keys)
            {
                try
                {
                    var graphique = CreateGraphique(key);
                    if (graphique != null)
                    {
                        var path = graphique.Generer();
                        Console.WriteLine($"✓ {graphique.Nom} généré: {path}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ Erreur lors de la génération de {key}: {ex.Message}");
                }
            }
        }

        /// <summary>Exécute tous les modèles ML enregistrés</summary>
        public static void ExecuterTousLesModeles()
        {
            Console.WriteLine("\n🤖 EXÉCUTION DE TOUS LES MODÈLES ML...\n");
            foreach (var key in _modeles.Keys)
            {
                try
                {
                    var modele = CreateModele(key);
                    if (modele != null)
                    {
                        Console.WriteLine($"\n--- {modele.Nom} ({modele.TypeProbleme}) ---");
                        modele.Executer();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ Erreur lors de l'exécution de {key}: {ex.Message}");
                }
            }
        }
    }
}

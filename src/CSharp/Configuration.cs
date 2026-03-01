using System;

namespace MachineLearningApp.Configuration
{
    /// <summary>
    /// Configuration centralisée du projet
    /// </summary>
    public static class AppConfig
    {
        /// <summary>Dossier racine du projet</summary>
        public static string RootPath { get; } = AppDomain.CurrentDomain.BaseDirectory;

        /// <summary>Dossier de sortie pour les fichiers générés</summary>
        public static string OutputPath { get; } = Path.Combine(RootPath, "outputs");

        /// <summary>Dossier pour les fichiers temporaires</summary>
        public static string TempPath { get; } = Path.Combine(RootPath, "temp");

        /// <summary>Initialise les répertoires nécessaires</summary>
        public static void InitializePaths()
        {
            try
            {
                if (!Directory.Exists(OutputPath))
                    Directory.CreateDirectory(OutputPath);

                if (!Directory.Exists(TempPath))
                    Directory.CreateDirectory(TempPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'initialisation des chemins: {ex.Message}");
            }
        }

        /// <summary>Résout le chemin de sortie pour un fichier</summary>
        public static string ResolvePath(string fileName, string? subfolder = null)
        {
            string basePath = subfolder != null
                ? Path.Combine(OutputPath, subfolder)
                : OutputPath;

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            return Path.Combine(basePath, fileName);
        }
    }
}

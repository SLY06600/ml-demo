namespace MachineLearningApp.Graphics
{
    /// <summary>
    /// Interface commune pour tous les générateurs de graphiques/visualisations
    /// </summary>
    public interface IGraphique
    {
        /// <summary>Nom du graphique</summary>
        string Nom { get; }

        /// <summary>Génère le graphique et retourne le chemin du fichier créé</summary>
        string Generer(string? outputPath = null);

        /// <summary>Description du contenu du graphique</summary>
        string Description { get; }
    }
}

namespace MachineLearningApp
{
    /// <summary>
    /// Interface commune pour les modèles de Machine Learning
    /// </summary>
    public interface IModeleML
    {
        /// <summary>Nom du modèle</summary>
        string Nom { get; }

        /// <summary>Description du modèle et ses capacités</summary>
        string Description { get; }

        /// <summary>Exécute la démo/test du modèle</summary>
        void Executer();

        /// <summary>Type de problème (Classification, Régression, Clustering, etc.)</summary>
        string TypeProbleme { get; }
    }
}

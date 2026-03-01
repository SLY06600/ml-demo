using System;
using System.Collections.Generic;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace MachineLearningApp
{
    public static class IAExemple
    {
        public sealed class SentimentInput
        {
            [LoadColumn(0)]
            public string Texte { get; set; } = string.Empty;

            [LoadColumn(1)]
            public bool Label { get; set; }
        }

        public sealed class SentimentPrediction
        {
            [ColumnName("PredictedLabel")]
            public bool Prediction { get; set; }

            public float Probability { get; set; }
            public float Score { get; set; }
        }

        public static void DemoClassificationBinaire()
        {
            var mlContext = new MLContext(seed: 42);

            // Dataset augmenté avec plus de variété et d'équilibre
            var donnees = new List<SentimentInput>
            {
                // Positif (0-14)
                new() { Texte = "Ce produit est excellent", Label = true },
                new() { Texte = "Très satisfait du service", Label = true },
                new() { Texte = "Expérience parfaite", Label = true },
                new() { Texte = "Incroyable qualité", Label = true },
                new() { Texte = "Je recommande vivement", Label = true },
                new() { Texte = "Service rapide et efficace", Label = true },
                new() { Texte = "Application simple et utile", Label = true },
                new() { Texte = "Très bon rapport qualité prix", Label = true },
                new() { Texte = "Support client au top", Label = true },
                new() { Texte = "Je suis content du résultat", Label = true },
                new() { Texte = "Vraiment impressionné", Label = true },
                new() { Texte = "Qualité exceptionnelle", Label = true },
                new() { Texte = "Service impeccable", Label = true },
                new() { Texte = "Je suis ravi", Label = true },
                new() { Texte = "Excellent rapport client", Label = true },
                // Négatif (15-29)
                new() { Texte = "C'est nul", Label = false },
                new() { Texte = "Très déçu", Label = false },
                new() { Texte = "Mauvaise expérience", Label = false },
                new() { Texte = "Je ne recommande pas", Label = false },
                new() { Texte = "Qualité médiocre", Label = false },
                new() { Texte = "Service lent et frustrant", Label = false },
                new() { Texte = "Application pleine de bugs", Label = false },
                new() { Texte = "Je regrette mon achat", Label = false },
                new() { Texte = "Support inexistant", Label = false },
                new() { Texte = "Très mauvaise qualité", Label = false },
                new() { Texte = "Complètement décevant", Label = false },
                new() { Texte = "Service désastreux", Label = false },
                new() { Texte = "Ne vaut pas le prix", Label = false },
                new() { Texte = "Catastrophique", Label = false },
                new() { Texte = "À éviter absolument", Label = false }
            };

            // Split 80/20: 24 train, 6 test (avec équilibre)
            var donneesTrain = new List<SentimentInput>();
            var donneesTest = new List<SentimentInput>();

            // 12 positifs en train, 3 en test
            for (int i = 0; i < 15; i++)
            {
                if (i % 5 != 4) donneesTrain.Add(donnees[i]);
                else donneesTest.Add(donnees[i]);
            }

            // 12 négatifs en train, 3 en test
            for (int i = 15; i < 30; i++)
            {
                if ((i - 15) % 5 != 4) donneesTrain.Add(donnees[i]);
                else donneesTest.Add(donnees[i]);
            }

            IDataView trainView = mlContext.Data.LoadFromEnumerable(donneesTrain);
            IDataView testView = mlContext.Data.LoadFromEnumerable(donneesTest);

            // Pipeline amélioré
            var pipeline = mlContext.Transforms.Text.FeaturizeText(
                    outputColumnName: "Features",
                    inputColumnName: nameof(SentimentInput.Texte))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                    labelColumnName: nameof(SentimentInput.Label),
                    featureColumnName: "Features")); // SdcaLogisticRegression with default settings

            var model = pipeline.Fit(trainView);
            var predictions = model.Transform(testView);

            var metrics = mlContext.BinaryClassification.Evaluate(
                predictions,
                labelColumnName: nameof(SentimentInput.Label));

            Console.WriteLine("=== Démo IA C# (Classification binaire) ===");
            Console.WriteLine($"Accuracy : {metrics.Accuracy:P2}");
            Console.WriteLine($"AUC      : {metrics.AreaUnderRocCurve:P2}");
            Console.WriteLine($"F1 Score : {metrics.F1Score:P2}");
            Console.WriteLine();

            var moteur = mlContext.Model.CreatePredictionEngine<SentimentInput, SentimentPrediction>(model);

            var exemples = new[]
            {
                "Le produit est fantastique",
                "Service vraiment mauvais",
                "Globalement satisfaisant",
                "Je suis très déçu"
            };

            foreach (var texte in exemples)
            {
                var resultat = moteur.Predict(new SentimentInput { Texte = texte });
                string etiquette = resultat.Prediction ? "Positif" : "Négatif";
                Console.WriteLine($"Texte: '{texte}'");
                Console.WriteLine($"=> Prédiction: {etiquette} (proba: {resultat.Probability:P2})");
                Console.WriteLine();
            }
        }
    }
}
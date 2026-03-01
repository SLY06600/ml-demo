using System;
using System.Security.Cryptography.X509Certificates;
using System.Collections.Generic;
using System.Linq;

namespace MachineLearningApp
{

    public class MachineLearningUtils
    {
        // Méthodes et fonctions de la classe MachineLearning

        // ...
        // // --- Fonctions utilitaires globales ---
        public static double[,] Initialisation_Impl(int m, int n, Random rnd)
        {
            double[,] X = new double[m, n + 1]; // +1 pour la colonne de 1s
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    X[i, j] = rnd.NextDouble(); // valeur entre 0 et 1
                }
                X[i, n] = 1; // dernière colonne = 1
            }
            return X;
        }

        // // Déplacé au niveau de la classe pour éviter l'accès à la variable locale 'rows'
        public static double[,] ravel(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[rows * cols, 1];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i * cols + j, 0] = mat[i, j];
            return result;
        }

        public static double Sum2D_Impl(int[,] mat)
        {
            double sum = 0;
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    sum += mat[i, j];
            return sum;
        }





        public static double Mean2D_Impl(int[,] mat) => Sum2D_Impl(mat) / (mat.GetLength(0) * mat.GetLength(1));
        // --- Fin fonctions utilitaires globales ---

        public static double[,] Initialisation(int m, int n, Random rnd) => Initialisation_Impl(m, n, rnd);
        public static double Sum2D(int[,] mat) => Sum2D_Impl(mat);
        public static double Mean2D(int[,] mat) => Mean2D_Impl(mat);

        // Méthode pour afficher une matrice
        public static void PrintMatrix2(double[,] mat)
        {
            int printRows = mat.GetLength(0);
            int printCols = mat.GetLength(1);
            for (int i = 0; i < printRows; i++)
            {
                for (int j = 0; j < printCols; j++)
                    Console.Write($"{mat[i, j]:F8} ");
                Console.WriteLine();
            }
        }

        Dictionary<string, string> Traduction = new Dictionary<string, string>
            {
                {"Hello", "Bonjour"},
                {"Goodbye", "Au revoir"},
                {"Thank you", "Merci"},
                {"Yes", "Oui"},
                {"No", "Non"},
                {"How are you?", "Comment ça va?"},
                {"I am fine", "Je vais bien"},
                {"What is your name?", "Comment tu t'appelles?"},
                {"My name is", "Je m'appelle"},
                {"Nice to meet you", "Enchanté"},

            };

        public static string Translate(string text, string targetLanguage)
        {
            // Pour simplifier, on suppose que targetLanguage est toujours "fr" pour français
            var machineLearning = new MachineLearningUtils();
            if (targetLanguage == "fr")
            {
                string translated = text;
                foreach (var entry in machineLearning.Traduction.OrderByDescending(e => e.Key.Length))
                {
                    // Recherche insensible à la casse
                    int index = translated.IndexOf(entry.Key, StringComparison.OrdinalIgnoreCase);
                    while (index != -1)
                    {
                        translated = translated.Remove(index, entry.Key.Length).Insert(index, entry.Value);
                        index = translated.IndexOf(entry.Key, StringComparison.OrdinalIgnoreCase);
                    }
                }
                if (translated != text)
                    return translated;
            }
            return $"Traduction de '{text}' en {targetLanguage} non disponible.";
        }

        Dictionary<string, int> Inventaire = new Dictionary<string, int>
        {
            {"Pomme", 10},
            {"Banane", 20},
            {"Orange", 15},
            {"Fraise", 5},
            {"Kiwi", 8},
            {"Mangue", 12}
        };


        Dictionary<string, object> Dictionnair_3;

        public MachineLearningUtils()
        {
            Dictionnair_3 = new Dictionary<string, object>
            {
                {"traduction", Traduction},
                {"inventaire", Inventaire }
            };
        }



        public void AfficherInventaire()
        {
            Console.WriteLine("Inventaire :");
            foreach (var item in Inventaire)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }
        }

        // Ajout de la fonction Arange
        public static double[] Arange(double start, double stop, double step)
        {
            if (step == 0)
                throw new ArgumentException("step ne peut pas être zéro.");
            List<double> result = new List<double>();
            if (step > 0)
            {
                for (double val = start; val < stop; val += step)
                    result.Add(val);
            }
            else
            {
                for (double val = start; val > stop; val += step)
                    result.Add(val);
            }
            return result.ToArray();
        }

        // // Fonction pour avoir le minimum d'une matrice et sa position
        static (int minVal, int minRow, int minCol) ArgMin2D(int[,] mat)
        {
            int minVal = mat[0, 0];
            int minRow = 0, minCol = 0;
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    if (mat[i, j] < minVal)
                    {
                        minVal = mat[i, j];
                        minRow = i;
                        minCol = j;
                    }
            return (minVal, minRow, minCol);
        }

        // // Fonction pour avoir le maximum d'une matrice et sa position
        static (int maxVal, int maxRow, int maxCol) ArgMax2D(int[,] mat)
        {
            int maxVal = mat[0, 0];
            int maxRow = 0, maxCol = 0;
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    if (mat[i, j] > maxVal)
                    {
                        maxVal = mat[i, j];
                        maxRow = i;
                        maxCol = j;
                    }
            return (maxVal, maxRow, maxCol);
        }

        // // Fonction pour avoir le maximum d'une matrice a 3D et sa position
        static (int maxVal, int maxX, int maxY, int maxZ) ArgMax3D(int[,,] mat)
        {
            int maxVal = mat[0, 0, 0];
            int maxX = 0, maxY = 0, maxZ = 0;
            for (int x = 0; x < mat.GetLength(0); x++)
                for (int y = 0; y < mat.GetLength(1); y++)
                    for (int z = 0; z < mat.GetLength(2); z++)
                        if (mat[x, y, z] > maxVal)
                        {
                            maxVal = mat[x, y, z];
                            maxX = x;
                            maxY = y;
                            maxZ = z;
                        }
            return (maxVal, maxX, maxY, maxZ);
        }

        // // Fonction pour avoir le maximum d'une matrice a n dimensions et sa position
        static (int maxVal, int[] maxIndices) ArgMaxND(int[] dimensions, int[] mat)
        {
            int maxVal = mat[0];
            int[] maxIndices = new int[dimensions.Length];
            for (int i = 0; i < mat.Length; i++)
            {
                if (mat[i] > maxVal)
                {
                    maxVal = mat[i];
                    int index = i;
                    for (int d = dimensions.Length - 1; d >= 0; d--)
                    {
                        maxIndices[d] = index % dimensions[d];
                        index /= dimensions[d];

                    }

                }
            }
            return (maxVal, maxIndices);
        }

        // // Fonction pour avoir le minimum d'une matrice a n dimensions et sa position
        static (int minVal, int[] minIndices) ArgMinND(int[] dimensions, int[] mat)
        {
            int minVal = mat[0];
            int[] minIndices = new int[dimensions.Length];
            for (int i = 0; i < mat.Length; i++)
            {
                if (mat[i] < minVal)
                {
                    minVal = mat[i];
                    int index = i;
                    for (int d = dimensions.Length - 1; d >= 0; d--)
                    {
                        minIndices[d] = index % dimensions[d];
                        index /= dimensions[d];
                    }
                }
            }
            return (minVal, minIndices);
        }

        // // fonction pour avoir la somme de tous les éléments d'une matrice a n dimensions avec NaN correction
        static double SumWithNaNCorrectionND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double sum = 0;
            for (int i = 0; i < mat.Length; i++)
            {
                if (!double.IsNaN(mat[i]))
                    sum += mat[i];
            }
            return sum;
        }

        // // fonction np.isnan(A).sum()/ A.size pour avoir le pourcentage de NaN dans une matrice a n dimensions
        static double PercentageNaNND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            int nanCount = 0;
            for (int i = 0; i < mat.Length; i++)
            {
                if (double.IsNaN(mat[i]))
                    nanCount++;
            }
            return (double)nanCount / mat.Length * 100;
        }

        // // fonction pour supprimer les NaN d'une matrice a N Dimensions avec Boolean Indexing
        static double[] RemoveNaNND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            List<double> result = new List<double>();
            for (int i = 0; i < mat.Length; i++)
            {
                if (!double.IsNaN(mat[i]))
                    result.Add(mat[i]);
            }
            return result.ToArray();
        }


        // Calcule le déterminant d'une matrice 3x3
        public static double Determinant3x3(double[,] mat)
        {
            if (mat.GetLength(0) != 3 || mat.GetLength(1) != 3)
                throw new ArgumentException("La matrice doit être de taille 3x3 pour calculer son déterminant.");
            return
                mat[0, 0] * (mat[1, 1] * mat[2, 2] - mat[1, 2] * mat[2, 1]) -
                mat[0, 1] * (mat[1, 0] * mat[2, 2] - mat[1, 2] * mat[2, 0]) +
                mat[0, 2] * (mat[1, 0] * mat[2, 1] - mat[1, 1] * mat[2, 0]);
        }

        // // Fonction pour avoir linalg.inv d'une matrice 3x3 avec pinv
        public static double[,] PseudoInverse3x3(double[,] mat)
        {
            if (mat.GetLength(0) != 3 || mat.GetLength(1) != 3)
                throw new ArgumentException("La matrice doit être de taille 3x3 pour calculer sa pseudo-inverse.");
            double[,] result = new double[3, 3];
            double det = Determinant3x3(mat);
            if (det != 0)
            {
                double invDet = 1 / det;
                result[0, 0] = (mat[1, 1] * mat[2, 2] - mat[1, 2] * mat[2, 1]) * invDet;
                result[0, 1] = (mat[0, 2] * mat[2, 1] - mat[0, 1] * mat[2, 2]) * invDet;
                result[0, 2] = (mat[0, 1] * mat[1, 2] - mat[0, 2] * mat[1, 1]) * invDet;
                result[1, 0] = (mat[1, 2] * mat[2, 0] - mat[1, 0] * mat[2, 2]) * invDet;
                result[1, 1] = (mat[0, 0] * mat[2, 2] - mat[0, 2] * mat[2, 0]) * invDet;
                result[1, 2] = (mat[0, 2] * mat[1, 0] - mat[0, 0] * mat[1, 2]) * invDet;
                result[2, 0] = (mat[1, 0] * mat[2, 1] - mat[1, 1] * mat[2, 0]) * invDet;
                result[2, 1] = (mat[0, 1] * mat[2, 0] - mat[0, 0] * mat[2, 1]) * invDet;
                result[2, 2] = (mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0]) * invDet;
            }
            else
            { // Si la matrice est singulière, on peut calculer la pseudo-inverse en utilisant la méthode de Moore-Penrose
              // Cependant, pour une matrice 3x3, cela peut être complexe à implémenter manuellement. Une approche simple est de retourner une matrice d'identité comme pseudo-inverse, mais cela n'est pas correct mathématiquement.
              // Pour une implémentation correcte, il serait préférable d'utiliser une bibliothèque de calcul numérique comme Math.NET Numerics qui fournit des fonctions pour calculer la pseudo-inverse de matrices de manière robuste.
                throw new InvalidOperationException("La matrice est singulière. Le calcul de la pseudo-inverse pour une matrice singulière n'est pas implémenté dans cette fonction.");
            }
            return result;
        }



        // // Fonction pour avoir linalg.inv d'une matrice 3x3 avec pinv
        public static double[,] PseudoInverse3x3D(double[,] mat)
        {
            if (mat.GetLength(0) != 3 || mat.GetLength(1) != 3)
                throw new ArgumentException("La matrice doit être de taille 3x3 pour calculer sa pseudo-inverse.");
            double[,] result = new double[3, 3];
            double det = Determinant3x3(mat);
            if (det != 0)
            {
                double invDet = 1 / det;
                result[0, 0] = (mat[1, 1] * mat[2, 2] - mat[1, 2] * mat[2, 1]) * invDet;
                result[0, 1] = (mat[0, 2] * mat[2, 1] - mat[0, 1] * mat[2, 2]) * invDet;
                result[0, 2] = (mat[0, 1] * mat[1, 2] - mat[0, 2] * mat[1, 1]) * invDet;
                result[1, 0] = (mat[1, 2] * mat[2, 0] - mat[1, 0] * mat[2, 2]) * invDet;
                result[1, 1] = (mat[0, 0] * mat[2, 2] - mat[0, 2] * mat[2, 0]) * invDet;
                result[1, 2] = (mat[0, 2] * mat[1, 0] - mat[0, 0] * mat[1, 2]) * invDet;
                result[2, 0] = (mat[1, 0] * mat[2, 1] - mat[1, 1] * mat[2, 0]) * invDet;
                result[2, 1] = (mat[0, 1] * mat[2, 0] - mat[0, 0] * mat[2, 1]) * invDet;
                result[2, 2] = (mat[0, 0] * mat[1, 1] - mat[0, 1] * mat[1, 0]) * invDet;
            }
            else
            { // Si la matrice est singulière, on peut calculer la pseudo-inverse en utilisant la méthode de Moore-Penrose
              // Cependant, pour une matrice 3x3, cela peut être complexe à implémenter manuellement. Une approche simple est de retourner une matrice d'identité comme pseudo-inverse, mais cela n'est pas correct mathématiquement.
              // Pour une implémentation correcte, il serait préférable d'utiliser une bibliothèque de calcul numérique comme Math.NET Numerics qui fournit des fonctions pour calculer la pseudo-inverse de matrices de manière robuste.
                throw new InvalidOperationException("La matrice est singulière. Le calcul de la pseudo-inverse pour une matrice singulière n'est pas implémenté dans cette fonction.");
            }
            return result;
        }

        // // --- Moved static local function to top-level ---
        public static double[,] StandardizeMatrix(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[rows, cols];
            for (int j = 0; j < cols; j++)
            {
                double sum = 0;
                for (int i = 0; i < rows; i++)
                    sum += mat[i, j];
                double mean = sum / rows;
                double varianceSum = 0;
                for (int i = 0; i < rows; i++)
                    varianceSum += (mat[i, j] - mean) * (mat[i, j] - mean);
                double stddev = Math.Sqrt(varianceSum / rows);
                for (int i = 0; i < rows; i++)
                    result[i, j] = stddev > 0 ? (mat[i, j] - mean) / stddev : 0;
            }
            return result;
        }


        // // Broadcasting d'une matrice 2D pour l'ajuster à une nouvelle forme

        public static double[,] BroadcastMatrix(double[,] mat, int newRows, int newCols)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[newRows, newCols];
            for (int i = 0; i < newRows; i++)
                for (int j = 0; j < newCols; j++)
                    result[i, j] = mat[i % rows, j % cols];
            return result;
        }


        // // fonction pour avoir une figure interactive avec OxyPlot : zoom, pan, tooltip
        public static void PlotInteractive()
        {
            int numPoints = 100;
            double[] x = new double[numPoints];
            for (int i = 0; i < numPoints; i++)
                x[i] = i * 0.1;
            var plotModel = new OxyPlot.PlotModel { Title = "Interactive Plot" };
            var lineSeries = new OxyPlot.Series.LineSeries
            {
                Color = OxyPlot.OxyColors.Green,
                StrokeThickness = 2,
                TrackerFormatString = "X: {2:0.00}\nY: {4:0.00}"
            };
            for (int i = 0; i < numPoints; i++)
                lineSeries.Points.Add(new OxyPlot.DataPoint(x[i], Math.Sin(x[i])));
            plotModel.Series.Add(lineSeries);
            plotModel.Axes.Add(new OxyPlot.Axes.LinearAxis { Position = OxyPlot.Axes.AxisPosition.Bottom, Title = "x" });
            plotModel.Axes.Add(new OxyPlot.Axes.LinearAxis { Position = OxyPlot.Axes.AxisPosition.Left, Title = "y" });

            // Bloc OxyPlot.WindowsForms et System.Windows.Forms supprimé pour compatibilité .NET 


            // Subplots removed: plotting UI/offscreen export disabled for this build


            // // cycle de vie d'une matrice 2D : création, modification, visualisation, suppression
            static void MatrixLifecycle()
            {
                // Création d'une matrice 2D
                double[,] mat = new double[,]
                {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
                };
                Console.WriteLine("Matrice créée :");
                for (int i = 0; i < mat.GetLength(0); i++)
                {
                    for (int j = 0; j < mat.GetLength(1); j++)
                        Console.Write(mat[i, j] + "\t");
                    Console.WriteLine();
                }
                // Modification de la matrice
                mat[1, 1] = 10;
                Console.WriteLine("\nMatrice modifiée :");
                for (int i = 0; i < mat.GetLength(0); i++)
                {
                    for (int j = 0; j < mat.GetLength(1); j++)
                        Console.Write(mat[i, j] + "\t");
                    Console.WriteLine();
                }


                // // fonction pour avoir OxyPlot : tracer une matrice 3D sous forme de heatmap avec des axes et une légende
                static void Plot3DHeatmap(double[,,] mat)
                {
                    int dim0 = mat.GetLength(0);
                    int dim1 = mat.GetLength(1);
                    int dim2 = mat.GetLength(2);
                    var plotModel = new OxyPlot.PlotModel { Title = "3D Heatmap" };
                    var heatMapSeries = new OxyPlot.Series.HeatMapSeries
                    {
                        X0 = 0,
                        X1 = dim1,
                        Y0 = 0,
                        Y1 = dim0,
                        Interpolate = false,
                        RenderMethod = OxyPlot.Series.HeatMapRenderMethod.Bitmap,
                        Data = new double[dim0, dim1] // On peut faire une projection ou une moyenne sur la troisième dimension pour visualiser en 2D
                    };
                    for (int i = 0; i < dim0; i++)
                        for (int j = 0; j < dim1; j++)
                        {
                            double sum = 0;
                            for (int k = 0; k < dim2; k++)
                                sum += mat[i, j, k];
                            heatMapSeries.Data[i, j] = sum / dim2; // Moyenne sur la troisième dimension
                        }
                    plotModel.Series.Add(heatMapSeries);
                    // Bloc Windows Forms supprimé pour compatibilité .NET 8.0
                }


                // // Méthode pour générer et afficher une matrice aléatoire
                static void GenerateAndDisplayRandomMatrix2()
                {
                    Random rnd1 = new Random();
                    double[,] X = Initialisation(5, 3, rnd1);
                    PrintMatrix2(X);
                }


                // Appel de la fonction pour éviter l'avertissement "déclarée mais jamais utilisée"
                GenerateAndDisplayRandomMatrix2();
                DisplaySeededRandomNumbers2();
                GenerateAndDisplayIntMatrix2();
                DisplayExampleMatrix2();
                MachineLearningMain2(new string[0]);


                // // Méthode pour seed et afficher des nombres aléatoires
                static void DisplaySeededRandomNumbers2()
                {
                    Random rnd2 = new Random(0); // seed pour reproductibilité
                    Console.WriteLine("Nombres aléatoires avec seed 0:");
                    for (int i = 0; i < 5; i++)
                    {
                        Console.WriteLine(rnd2.NextDouble());
                    }
                }


                // // Méthode pour générer une matrice d'entiers aléatoires et afficher
                static void GenerateAndDisplayIntMatrix2()
                {
                    int rowsA = 3;
                    int colsA = 4;
                    Random rnd1 = new Random();
                    int[,] A = new int[rowsA, colsA];
                    for (int i = 0; i < rowsA; i++)
                    {
                        for (int j = 0; j < colsA; j++)
                        {
                            A[i, j] = rnd1.Next(0, 10);
                        }
                    }
                    Console.WriteLine("Matrice A (3x4) avec des entiers aléatoires entre 0 et 9:");
                    for (int i = 0; i < rowsA; i++)
                    {
                        for (int j = 0; j < colsA; j++)
                        {
                            Console.Write(A[i, j] + " ");
                        }
                        Console.WriteLine();
                    }
                    double sumA = 0;
                    for (int i = 0; i < A.GetLength(0); i++)
                    {
                        for (int j = 0; j < A.GetLength(1); j++)
                        {
                            sumA += A[i, j];
                        }
                    }
                    Console.WriteLine($"La somme de tous les éléments de A est: {sumA}");
                    double meanA = sumA / (A.GetLength(0) * A.GetLength(1));
                    Console.WriteLine($"La moyenne de tous les éléments de A est: {meanA}");
                    double[] rowSumsA = new double[A.GetLength(0)];
                    for (int i = 0; i < A.GetLength(0); i++)
                    {
                        double sumRow = 0;
                        for (int j = 0; j < A.GetLength(1); j++)
                            sumRow += A[i, j];
                        rowSumsA[i] = sumRow;
                    }
                    Console.WriteLine("Sum sur les lignes: " + string.Join(", ", rowSumsA));
                    double[] colSumsA = new double[A.GetLength(1)];
                    for (int j = 0; j < A.GetLength(1); j++)
                    {
                        double sumCol = 0;
                        for (int i = 0; i < A.GetLength(0); i++)
                            sumCol += A[i, j];
                        colSumsA[j] = sumCol;
                    }
                    Console.WriteLine("Sum sur les colonnes: " + string.Join(", ", colSumsA));
                }


                // // Méthode pour afficher une matrice d'exemple
                static void DisplayExampleMatrix2()
                {
                    int[,] B = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
                    Console.WriteLine($"Sum: {Sum2D(B)}");
                    Console.WriteLine($"Mean: {Mean2D(B)}");
                }


                static void MachineLearningMain2(string[] args)
                {
                    List<string> names = new List<string> { "Alice", "Bob", "Charlie" };
                    foreach (string name in names)
                    {
                        Console.WriteLine(name);
                    }
                }
            }
        }



        public static void PrintMatrix(double[,] mat)
        {
            for (int i = 0; i < mat.GetLength(0); i++)
            {
                for (int j = 0; j < mat.GetLength(1); j++)
                    Console.Write($"{mat[i, j],6:F1} ");
                Console.WriteLine();
            }
        }

        // PrintMatrix(Initialisation(5, 3, new Random()));


        public static double[] Linspace2(double start, double stop, int num)
        {
            double[] result = new double[num];
            double step = (stop - start) / (num - 1);

            for (int i = 0; i < num; i++)
            {
                result[i] = start + step * i;
            }

            return result;
        }




        public static double[,] Linspace2D2(double start, double stop, int rows, int cols)
        {
            int num = rows * cols;
            double[] flat = Linspace3(start, stop, num);
            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = flat[i * cols + j];
                }
            }

            return result;
        }


        public static double[] Linspace3(double start, double stop, int num)
        {
            double[] result = new double[num];
            double step = (stop - start) / (num - 1);
            for (int i = 0; i < num; i++) result[i] = start + step * i;
            return result;
        }

        public static void PrintMatrix3(double[,] mat)
        {
            for (int i = 0; i < mat.GetLength(0); i++)
            {
                for (int j = 0; j < mat.GetLength(1); j++)
                    Console.Write($"{mat[i, j],6:F2} ");
                Console.WriteLine();
            }
        }

        // eXPONENTIELLE D'UNE MATRICE A N DIMENSIONS
        public static double[] ExpMatrixND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double[] result = new double[mat.Length];
            for (int i = 0; i < mat.Length; i++)
                result[i] = Math.Exp(mat[i]);
            return result;
        }




        // lOG D'UNE MATRICE A N DIMENSIONS
        public static double[] LogMatrixND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double[] result = new double[mat.Length];
            for (int i = 0; i < mat.Length; i++)
                result[i] = Math.Log(mat[i]);
            return result;
        }



        // fonction pour avoir l'ecart type d'une matrice a n dimensions
        public static double StdDevND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double mean = 0;
            for (int i = 0; i < mat.Length; i++)
                mean += mat[i];
            mean /= mat.Length;
            double variance = 0;
            for (int i = 0; i < mat.Length; i++)
                variance += (mat[i] - mean) * (mat[i] - mean);
            variance /= mat.Length;
            return Math.Sqrt(variance);
        }


        // fonction pour avoir la variance d'une matrice a n dimensions
        public static double VarianceND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double mean = 0;
            for (int i = 0; i < mat.Length; i++)
                mean += mat[i];
            mean /= mat.Length;
            double variance = 0;
            for (int i = 0; i < mat.Length; i++)
                variance += (mat[i] - mean) * (mat[i] - mean);
            variance /= mat.Length;
            return variance;
        }


        // Fonction pour avoir une matrice de correlation a partir de deux matrices a n dimensions
        // ...existing code...
        // (removed stray underscore line)
        // ...existing code...
        public static double CorrelationND(int[] dimensions, double[] mat1, double[] mat2)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat1.Length || totalSize != mat2.Length)
                throw new ArgumentException("Le nombre d'éléments dans les tableaux ne correspond pas à la taille spécifiée par les dimensions.");
            double mean1 = 0, mean2 = 0;
            for (int i = 0; i < mat1.Length; i++)
            {
                mean1 += mat1[i];
                mean2 += mat2[i];
            }
            mean1 /= mat1.Length;
            mean2 /= mat2.Length;
            double covariance = 0, variance1 = 0, variance2 = 0;
            for (int i = 0; i < mat1.Length; i++)
            {
                covariance += (mat1[i] - mean1) * (mat2[i] - mean2);
                variance1 += (mat1[i] - mean1) * (mat1[i] - mean1);
                variance2 += (mat2[i] - mean2) * (mat2[i] - mean2);
            }
            covariance /= mat1.Length;
            variance1 /= mat1.Length;
            variance2 /= mat1.Length;
            return covariance / (Math.Sqrt(variance1) * Math.Sqrt(variance2));
        }
        // ...existing code...



        // Fonction pour Algebre linéaire : Produit matriciel de deux matrices
        public static double[,] MatrixProduct(double[,] A, double[,] B)
        {
            if (A.GetLength(1) != B.GetLength(0))
                throw new ArgumentException("Le nombre de colonnes de A doit être égal au nombre de lignes de B pour le produit matriciel.");
            int rowsA = A.GetLength(0);
            int colsA = A.GetLength(1);
            int colsB = B.GetLength(1);
            double[,] result = new double[rowsA, colsB];
            for (int i = 0; i < rowsA; i++)
                for (int j = 0; j < colsB; j++)
                    for (int k = 0; k < colsA; k++)
                        result[i, j] += A[i, k] * B[k, j];
            return result;
        }




        // fonction pour avoir l'inverse d'une matrice 2x2
        public static double[,] Inverse2x2(double[,] mat)
        {
            if (mat.GetLength(0) != 2 || mat.GetLength(1) != 2)
                throw new ArgumentException("La matrice doit être de taille 2x2 pour calculer son inverse.");
            double a = mat[0, 0];
            double b = mat[0, 1];
            double c = mat[1, 0];
            double d = mat[1, 1];
            double det = a * d - b * c;
            if (det == 0)
                throw new InvalidOperationException("La matrice est singulière et n'a pas d'inverse.");
            double invDet = 1 / det;
            return new double[,]
            {
                { d * invDet, -b * invDet },
                { -c * invDet, a * invDet }
            };
        }



        // Matplotlib : tracer une matrice 2D sous forme de heatmap
        public static void PlotHeatmap(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double maxVal = double.MinValue;
            double minVal = double.MaxValue;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                {
                    if (mat[i, j] > maxVal)
                        maxVal = mat[i, j];
                    if (mat[i, j] < minVal)
                        minVal = mat[i, j];

                }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double normalizedValue = (mat[i, j] - minVal) / (maxVal - minVal);
                    Console.Write(normalizedValue >= 0.5 ? "██" : " ");
                }
                Console.WriteLine();
            }
        }

        // Overload accepting an output filename — filename is currently ignored in this build.
        public static void PlotHeatmap(double[,] mat, string filename)
        {
            // Delegate to existing console-based heatmap renderer.
            PlotHeatmap(mat);
            Console.WriteLine($"PlotHeatmap: output filename '{filename}' was ignored (offscreen export not implemented).");
        }



        // Pour une visualisation plus avancée, il serait préférable d'utiliser une bibliothèque graphique comme OxyPlot ou ScottPlot pour C#, qui permet de créer des heatmaps avec des couleurs et des axes.

        public static void PlotHeatmapAvance(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double maxVal = double.MinValue;
            double minVal = double.MaxValue;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                {
                    if (mat[i, j] > maxVal)
                        maxVal = mat[i, j];
                    if (mat[i, j] < minVal)
                        minVal = mat[i, j];

                }
            // OxyPlot/WindowsForms plotting code removed for .NET 8 compatibility

        }


        // Overload accepting an output filename — filename is currently ignored in this build.
        public static void PlotHeatmapAvance(double[,] mat, string filename)
        {
            // Delegate to existing console-based heatmap renderer.
            PlotHeatmap(mat);
            Console.WriteLine($"PlotHeatmap: output filename '{filename}' was ignored (offscreen export not implemented).");
        }


        // graphique en 3D d'une matrice 2D avec OxyPlot
        public static void Plot3DSurface(double[] xs, double[] ys, double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            // OxyPlot/WindowsForms plotting code removed for .NET 8 compatibility

        }

        // Overload accepting an output filename — filename is currently ignored in this build.
        public static void Plot3DSurface(double[,] mat, string filename)
        {
            // Delegate to existing console-based heatmap renderer.
            PlotHeatmap(mat);
            Console.WriteLine($"Plot3DSurface: output filename '{filename}' was ignored (offscreen export not implemented).");
        }



        // Fonction pour avoir linalg.det d'une matrice 2x2
        public static double Determinant2x2(double[,] mat)
        {
            if (mat.GetLength(0) != 2 || mat.GetLength(1) != 2)
                throw new ArgumentException("La matrice doit être de taille 2x2 pour calculer son déterminant.");
            double a = mat[0, 0];
            double b = mat[0, 1];
            double c = mat[1, 0];
            double d = mat[1, 1];
            return a * d - b * c;
        }

        // Fonction pour avoir linalg.inv d'une matrice 2x2
        public static double[,] Inverse2x2D(double[,] mat)
        {
            if (mat.GetLength(0) != 2 || mat.GetLength(1) != 2)
                throw new ArgumentException("La matrice doit être de taille 2x2 pour calculer son inverse.");
            double a = mat[0, 0];
            double b = mat[0, 1];
            double c = mat[1, 0];
            double d = mat[1, 1];
            double det = a * d - b * c;
            if (det == 0)
                throw new InvalidOperationException("La matrice est singulière et n'a pas d'inverse.");
            double invDet = 1 / det;
            return new double[,]
            {
                { d * invDet, -b * invDet },
                { -c * invDet, a * invDet }
            };

        }


        public static bool[,,] IsNaNND<T>(T[,,] mat)
        {
            bool[,,] result = new bool[mat.GetLength(0), mat.GetLength(1), mat.GetLength(2)];
            int[] dims = new int[] { mat.GetLength(0), mat.GetLength(1), mat.GetLength(2) };
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    for (int k = 0; k < mat.GetLength(2); k++)
                        result[i, j, k] = double.IsNaN(Convert.ToDouble(mat[i, j, k]));
            return result;
        }


        public static bool[] IsNaNND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            bool[] result = new bool[mat.Length];
            for (int i = 0; i < mat.Length; i++)
                result[i] = double.IsNaN(mat[i]);
            return result;
        }



        // amelioration de isnan d'une matrice a n dimensions
        public static bool[,] IsNaNND<T>(T[,] mat)
        {
            bool[,] result = new bool[mat.GetLength(0), mat.GetLength(1)];
            int[] dims = new int[] { mat.GetLength(0), mat.GetLength(1) };
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    result[i, j] = double.IsNaN(Convert.ToDouble(mat[i, j]));
            return result;
        }


        // --- Moved static local functions to top-level ---
        public static double MeanWithNaNCorrectionND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double sum = 0;
            int count = 0;
            for (int i = 0; i < mat.Length; i++)
            {
                if (!double.IsNaN(mat[i]))
                {
                    sum += mat[i];
                    count++;
                }
            }
            return count > 0 ? sum / count : double.NaN;
        }



        public static int[] CountsArgSortND<T>(T[,,] mat)
        {
            (double[] values, int[] counts) = UniqueWithCountsND(mat);
            int[] indices = Enumerable.Range(0, counts.Length).ToArray();
            Array.Sort(indices, (a, b) => counts[a].CompareTo(counts[b]));
            return indices;
        }

        // Returns unique values (as doubles) and their counts for a 3D array
        public static (double[] values, int[] counts) UniqueWithCountsND<T>(T[,,] mat)
        {
            var dict = new Dictionary<T, int>(EqualityComparer<T>.Default);
            for (int i = 0; i < mat.GetLength(0); i++)
            {
                for (int j = 0; j < mat.GetLength(1); j++)
                {
                    for (int k = 0; k < mat.GetLength(2); k++)
                    {
                        T key = mat[i, j, k];
                        if (dict.ContainsKey(key))
                            dict[key]++;
                        else
                            dict[key] = 1;
                    }
                }
            }

            var valuesList = new List<double>();
            var countsList = new List<int>();
            foreach (var kvp in dict)
            {
                try
                {
                    double val = Convert.ToDouble(kvp.Key);
                    valuesList.Add(val);
                    countsList.Add(kvp.Value);
                }
                catch (Exception)
                {
                    throw new InvalidOperationException("UniqueWithCountsND requires elements convertible to double.");
                }
            }

            return (valuesList.ToArray(), countsList.ToArray());
        }

        static IEnumerable<(double value, int count)> ZipValuesCountsND<T>(T[,,] mat)
        {
            (double[] values, int[] counts) = UniqueWithCountsND(mat);
            for (int i = 0; i < values.Length; i++)
                yield return (values[i], counts[i]);
        }

















    }

}










using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
namespace MachineLearningApp
{
    public static class MatrixUtils
    {

        static void InitializeMatrix(double[,] matrix)
        {
            matrix[0, 0] = 1.0;
            matrix[0, 1] = 2.0;
            matrix[1, 2] = 5.0;
        }

        static void PrintMatrix(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        static double[,] Transpose(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            double[,] transposed = new double[cols, rows];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    transposed[j, i] = matrix[i, j];
                }
            }
            return transposed;
        }


        static double[,] Multiply(double[,] A, double[,] B)
        {
            int rowsA = A.GetLength(0);
            int colsA = A.GetLength(1);
            int rowsB = B.GetLength(0);
            int colsB = B.GetLength(1);

            if (colsA != rowsB)
                throw new ArgumentException("Le nombre de colonnes de A doit être égal au nombre de lignes de B.");

            double[,] result = new double[rowsA, colsB];
            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < colsA; k++)
                    {
                        sum += A[i, k] * B[k, j];
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }


        static double[] Arange2(double start, double stop, double step = 1)
        {
            if (step == 0) throw new ArgumentException("Step cannot be zero.");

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


        // static double[,] Arange2D(double start, double stop, double step, int rows, int cols)
        static double[,] Arange2D(double start, double stop, double step, int rows, int cols)
        {
            int num = rows * cols;
            double[] flat = Arange(start, stop, step);
            if (flat.Length != num)
                throw new ArgumentException("Le nombre d'éléments ne correspond pas à la taille du tableau 2D.");

            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = flat[i * cols + j];

            return result;
        }

        // static double[] Arange(double start, double stop, double step = 1)
        static double[] Arange(double start, double stop, double step = 1)
        {
            var list = new System.Collections.Generic.List<double>();
            if (step > 0)
            {
                for (double val = start; val < stop; val += step)
                    list.Add(val);
            }
            else
            {
                for (double val = start; val > stop; val += step)
                    list.Add(val);
            }
            return list.ToArray();
        }

        // En 3D
        // static double[,,] Arange3D(double start, double stop, double step, int x, int y, int z)
        static double[,,] Arange3D(double start, double stop, double step, int x, int y, int z)
        {
            int num = x * y * z;
            double[] flat = Arange(start, stop, step);
            if (flat.Length != num)
                throw new ArgumentException("Le nombre d'éléments ne correspond pas à la taille du tableau 3D.");

            double[,,] result = new double[x, y, z];
            int index = 0;
            for (int i = 0; i < x; i++)
            {
                for (int j = 0; j < y; j++)
                {
                    for (int k = 0; k < z; k++)
                    {
                        result[i, j, k] = flat[index++];
                    }
                }
            }

            return result;
        }

        // Example usage moved to a method to avoid invalid code in class body
        static void ExampleFillAndPrintMatrix()
        {
            int rows = 3;
            int cols = 4;
            double fillValue = 7.0;
            double[,] D = new double[rows, cols];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    D[i, j] = fillValue;

            // Affichage
            PrintMatrix(D);
        }


        static double[,] VStack(double[,] A, double[,] B)
        {
            int cols = A.GetLength(1);
            int rowsA = A.GetLength(0);
            int rowsB = B.GetLength(0);

            if (B.GetLength(1) != cols)
                throw new ArgumentException("Les matrices doivent avoir le même nombre de colonnes pour VStack.");

            double[,] result = new double[rowsA + rowsB, cols];

            for (int i = 0; i < rowsA; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = A[i, j];

            for (int i = 0; i < rowsB; i++)
                for (int j = 0; j < cols; j++)
                    result[i + rowsA, j] = B[i, j];

            return result;
        }


        static double[,] squeeze(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            if (rows == 1)
            {
                double[,] result = new double[cols, 1];
                for (int i = 0; i < cols; i++)
                    result[i, 0] = mat[0, i];
                return result;
            }
            else if (cols == 1)
            {
                double[,] result = new double[rows, 1];
                for (int i = 0; i < rows; i++)
                    result[i, 0] = mat[i, 0];
                return result;
            }
            else
            {
                throw new ArgumentException("La matrice n'a pas de dimensions de taille 1 pour être squeezée.");
            }
        }

        static double[,] ravel(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[rows * cols, 1];
            int index = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[index++, 0] = mat[i, j];
            return result;
        }

        static void ExampleMatrixManipulations()
        {
            double[,] mat1D1 = new double[,] { { 1, 2, 3 } }; // Matrice 1x3
            double[,] squeezed = squeeze(mat1D1);
            Console.WriteLine("Matrice originale (1x3):");
            PrintMatrix(mat1D1);
            Console.WriteLine("Matrice squeezée (3x1):");
            PrintMatrix(squeezed);

            double[,] original2 = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
            double[,] raveled = ravel(original2);
            Console.WriteLine("Matrice originale:");
            PrintMatrix(original2);
            Console.WriteLine("Matrice ravelée (6x1):");
            PrintMatrix(raveled);

            double[,] A3 = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

            Console.WriteLine("Matrice originale:");
            PrintMatrix(A3);

            Console.WriteLine(A3[1, 1]); // Affiche 5
            Console.WriteLine(A3[0, 2]); // Affiche 3

            int rows2 = A3.GetLength(0); // 3
            int cols2 = A3.GetLength(1); // 3

            int[] firstCol = new int[rows2];
            for (int i = 0; i < rows2; i++)
                firstCol[i] = (int)A3[i, 0];

            Console.WriteLine("Première colonne:");
            Console.WriteLine(string.Join(", ", firstCol));

            int rowStart = 0, rowEnd = 2; // lignes 0 à 1
            int colStart2 = 1, colEnd2 = 3; // colonnes 1 à 2

            double[,] subMatrix = new double[rowEnd - rowStart, colEnd2 - colStart2];
            for (int i = rowStart; i < rowEnd; i++)
                for (int j = colStart2; j < colEnd2; j++)
                    subMatrix[i - rowStart, j - colStart2] = A3[i, j];
            Console.WriteLine("Sous-matrice (lignes 0-1, colonnes 1-2):");
            PrintMatrix(subMatrix);

            // Affichage de la matrice transposée
            for (int i = 0; i < cols2; i++)
            {
                for (int j = 0; j < rows2; j++)
                    Console.Write($"{A3[j, i],6:F1} ");
                Console.WriteLine();
            }
        }


        // --- Fonctions utilitaires globales ---
        static double[,] Initialisation_Impl(int m, int n, Random rnd)
        {
            double[,] X = new double[m, n + 1]; // +1 pour la colonne de 1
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

        static double Sum2D_Impl(int[,] mat)
        {
            double sum = 0;
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    sum += mat[i, j];
            return sum;
        }

        static double Mean2D_Impl(int[,] mat) => Sum2D_Impl(mat) / (mat.GetLength(0) * mat.GetLength(1));
        // --- Fin fonctions utilitaires globales ---


        // Removed duplicate PrintMatrix to avoid duplicate member definition; the earlier PrintMatrix(double[,] matrix) is used.

        // Fonction pour avoir argsort d'une matrice ND
        static int[] ArgSortND(int[] dimensions, int[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            int[] indices = new int[mat.Length];
            for (int i = 0; i < mat.Length; i++)
                indices[i] = i;
            Array.Sort(indices, (a, b) => mat[a].CompareTo(mat[b]));
            return indices;
        }

        // EXPONENTIELLE D'UNE MATRICE
        static double[,] ExpMatrix(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = Math.Exp(mat[i, j]);
            return result;
        }

        // lOG D'UNE MATRICE
        static double[,] LogMatrix(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = Math.Log(mat[i, j]);
            return result;
        }

        // fonction pour avoir np,unique d'une matrice a n dimensions
        static double[] UniqueND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            HashSet<double> uniqueSet = new HashSet<double>();
            for (int i = 0; i < mat.Length; i++)
                uniqueSet.Add(mat[i]);
            double[] uniqueArray = new double[uniqueSet.Count];
            uniqueSet.CopyTo(uniqueArray);
            return uniqueArray;
        }

        static double[] UniqueND2D<T>(T[,] mat)
        {
            HashSet<double> uniqueSet = new HashSet<double>();
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    uniqueSet.Add(Convert.ToDouble(mat[i, j]));
            double[] uniqueArray = new double[uniqueSet.Count];
            uniqueSet.CopyTo(uniqueArray);
            return uniqueArray;
        }

        static double[] UniqueND3D<T>(T[,,] mat)
        {
            HashSet<double> uniqueSet = new HashSet<double>();
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    for (int k = 0; k < mat.GetLength(2); k++)
                        uniqueSet.Add(Convert.ToDouble(mat[i, j, k]));
            double[] uniqueArray = new double[uniqueSet.Count];
            uniqueSet.CopyTo(uniqueArray);
            return uniqueArray;
        }



        // --- Moved static local functions to top-level ---
        static (double[] values, int[] counts) UniqueWithCountsND<T>(T[,] mat)
        {
            Dictionary<double, int> countDict = new Dictionary<double, int>();
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                {
                    double val = Convert.ToDouble(mat[i, j]);
                    if (countDict.ContainsKey(val))
                        countDict[val]++;
                    else
                        countDict[val] = 1;
                }

            double[] values = new double[countDict.Count];
            int[] counts = new int[countDict.Count];
            int index = 0;
            foreach (var kvp in countDict)
            {
                values[index] = kvp.Key;
                counts[index] = kvp.Value;
                index++;
            }
            return (values, counts);
        }

        static (double[] values, int[] counts) UniqueWithCountsND<T>(T[,,] mat)
        {
            Dictionary<double, int> countDict = new Dictionary<double, int>();
            for (int i = 0; i < mat.GetLength(0); i++)
                for (int j = 0; j < mat.GetLength(1); j++)
                    for (int k = 0; k < mat.GetLength(2); k++)
                    {
                        double val = Convert.ToDouble(mat[i, j, k]);
                        if (countDict.ContainsKey(val))
                            countDict[val]++;
                        else
                            countDict[val] = 1;
                    }

            double[] values = new double[countDict.Count];
            int[] counts = new int[countDict.Count];
            int index = 0;
            foreach (var kvp in countDict)
            {
                values[index] = kvp.Key;
                counts[index] = kvp.Value;
                index++;
            }
            return (values, counts);
        }


        static int[] CountsArgSortND<T>(T[,,] mat)
        {
            var (values, counts) = UniqueWithCountsND(mat);
            int[] indices = Enumerable.Range(0, counts.Length).ToArray();
            Array.Sort(indices, (a, b) => counts[a].CompareTo(counts[b]));
            return indices;
        }

        static IEnumerable<(double value, int count)> ZipValuesCountsND<T>(T[,,] mat)
        {
            var (values, counts) = UniqueWithCountsND(mat);
            for (int i = 0; i < values.Length; i++)
                yield return (values[i], counts[i]);
        }

        static double MeanWithNaNCorrectionND(int[] dimensions, double[] mat)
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

        static double VarianceWithNaNCorrectionND(int[] dimensions, double[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
            double mean = MeanWithNaNCorrectionND(dimensions, mat);
            double varianceSum = 0;
            int count = 0;
            for (int i = 0; i < mat.Length; i++)
            {
                if (!double.IsNaN(mat[i]))
                {
                    varianceSum += (mat[i] - mean) * (mat[i] - mean);
                    count++;
                }
            }
            return count > 0 ? varianceSum / count : double.NaN;
        }

        static double StdDevWithNaNCorrectionND(int[] dimensions, double[] mat)
        {
            double variance = VarianceWithNaNCorrectionND(dimensions, mat);
            return double.IsNaN(variance) ? double.NaN : Math.Sqrt(variance);
        }


        static double[,] StandardizeMatrix(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            double[,] result = new double[rows, cols];

            for (int j = 0; j < cols; j++)
            {
                // Calcul de la moyenne
                double sum = 0;
                for (int i = 0; i < rows; i++)
                    sum += mat[i, j];
                double mean = sum / rows;

                // Calcul de l'écart-type
                double varianceSum = 0;
                for (int i = 0; i < rows; i++)
                {
                    double diff = mat[i, j] - mean;
                    varianceSum += diff * diff;
                }
                double stddev = Math.Sqrt(varianceSum / rows);

                // Standardisation
                for (int i = 0; i < rows; i++)
                    result[i, j] = stddev > 0 ? (mat[i, j] - mean) / stddev : 0;
            }

            return result;
        }



        // face = face[::2, ::2] pour downsampling d'une matrice 2D
        static double[,] DownsampleMatrix(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            int newRows = (rows + 1) / 2;
            int newCols = (cols + 1) / 2;
            double[,] result = new double[newRows, newCols];
            for (int i = 0; i < newRows; i++)
                for (int j = 0; j < newCols; j++)
                    result[i, j] = mat[i * 2, j * 2];
            return result;
        }

        // fonction pour avoir un nuage de points 3D à partir d'une matrice 2D avec OxyPlot
        static void Plot3DScatter(double[,] mat)
        {
            int rows = mat.GetLength(0);
            int cols = mat.GetLength(1);
            // OxyPlot/WindowsForms plotting code removed for .NET 8 compatibility

        }

        // fonction pour avoir OxyPlot : tracer une matrice 2D sous forme de heatmap
        static void PlotHeatmap(double[,] mat)
        {
            // Windows Forms-based plotting removed to avoid dependency on System.Windows.Forms in this project.
            // If you need the original WinForms behavior, add a reference to System.Windows.Forms and OxyPlot.WindowsForms,
            // then restore the previous implementation that created a PlotView and a Form.
            throw new PlatformNotSupportedException("PlotHeatmap requires System.Windows.Forms and OxyPlot.WindowsForms which are not referenced; add the appropriate references or implement a different renderer.");
        }




        // Exemple d'utilisation
        static void ExampleUniqueNDUsage()
        {
            double[,] mat2D_example = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 1, 2, 3 } };
            double[] unique2D = UniqueND2D(mat2D_example);
            Console.WriteLine("Valeurs uniques dans la matrice 2D: " + string.Join(", ", unique2D));

            double[,,] mat3D_example = new double[,,]
            {
        { { 1, 2 }, { 3, 4 } },
        { { 5, 6 }, { 1, 2 } }
            };
            double[] unique3D_3D = UniqueND3D(mat3D_example);
            Console.WriteLine("Valeurs uniques dans la matrice 3D: " + string.Join(", ", unique3D_3D));
        }


        // En 3D
        static double[,,] Linspace3D(double start, double stop, int x, int y, int z)
        {
            // local linspace implementation
            double[] Linspace3(double s, double e, int n)
            {
                if (n <= 0) return new double[0];
                if (n == 1) return new double[] { s };
                double[] arr = new double[n];
                double step = (e - s) / (n - 1);
                for (int i = 0; i < n; i++)
                    arr[i] = s + step * i;
                return arr;
            }

            int num = x * y * z;
            double[] flat = Linspace3(start, stop, num);
            double[,,] result = new double[x, y, z];

            for (int i = 0; i < x; i++)
                for (int j = 0; j < y; j++)
                    for (int k = 0; k < z; k++)
                        result[i, j, k] = flat[i * (y * z) + j * z + k];

            // Affichage de la matrice 3D (optionnel)
            for (int i = 0; i < x; i++)
            {
                Console.WriteLine($"Couche {i}:");
                for (int j = 0; j < y; j++)
                {
                    for (int k = 0; k < z; k++)
                        Console.Write($"{result[i, j, k],6:F2} ");
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
            return result;
        }


        // fonction pour ameliorer pour trouver le maximum d'une matrice a n dimensions et sa position
        static (int maxVal, int[] maxIndices) ArgMaxND(int[] dimensions, int[] mat)
        {
            int totalSize = 1;
            foreach (var d in dimensions)
                totalSize *= d;
            if (totalSize != mat.Length)
                throw new ArgumentException("Le nombre d'éléments dans le tableau ne correspond pas à la taille spécifiée par les dimensions.");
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



        // // Glob
        static readonly string[] files = Directory.GetFiles(@"C:\MonDossier", "*.txt", SearchOption.AllDirectories)
            .Where(f => Path.GetFileName(f).StartsWith("data_"))
            .ToArray();


        // Appel de la fonction de démonstration
        static MatrixUtils()
        {
            DemoFileAndListOperations();
        }

        static void DemoFileAndListOperations()
        {
            // Appels des exemples de démonstration
            ExampleFillAndPrintMatrix();
            ExampleMatrixManipulations();
            ExampleUniqueNDUsage();
        }
    }
}
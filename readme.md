// Random rnd4 = new Random();

// // Exemple d'utilisation
// // double[,] arr2D = Arange2D(0, 10, 1, 2, 5);
// // PrintMatrix(arr2D);

// double[,,] result = new double[x, y, z];
// for (int i = 0; i < x; i++)
// for (int j = 0; j < y; j++)
// for (int k = 0; k < z; k++)
// result[i, j, k] = flat[i * (y * z) + j * z + k];
// // Affichage de la matrice 3D
// for (int i = 0; i < x; i++)
// {
// Console.WriteLine($"Couche {i}:");
//             for (int j = 0; j < y; j++)
//             {
//                 for (int k = 0; k < z; k++) Console.Write($"{result[i, j, k],6:F1} ");
// Console.WriteLine();
// }
// Console.WriteLine();
// }
// return result;
// }

// // Exemple d'utilisation
// // double[,,] arr3D = Arange3D(0, 27, 1, 3, 3, 3);
// // Console.WriteLine("Matrice 3D générée avec Arange3D:", arr3D);

// // static void PrintMatrix(double[,] mat)
// // {
// // for (int i = 0; i < mat.GetLength(0); i++)
// // {
// // for (int j = 0; j < mat.GetLength(1); j++)
// // Console.Write($"{mat[i, j],6:F1} ");
// // Console.WriteLine();
// // }
// // }

// // int rows = 3;
// // int cols = 4;
// // double fillValue = 7.0;
// //
// // double[,] D = new double[rows, cols];

// // Exemple d'utilisation
// // Exemple d'utilisation pour squeeze et ravel déplacé dans une méthode dédiée

// // int[,] A4 = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
// // int rows3 = A4.GetLength(0);
// // int cols3 = A4.GetLength(1);
// // int[,] lastTwoCols = new int[rows3, 2];
// //
// // for (int i = 0; i < rows3; i++)
// // {
// // lastTwoCols[i, 0] = A4[i, cols3 - 2];
// // lastTwoCols[i, 1] = A4[i, cols3 - 1];
// // }
// //
// // // Affichage
// // for (int i = 0; i < rows; i++)
// // {
// // for (int j = 0; j < 2; j++)
// // Console.Write(lastTwoCols[i, j] + " ");
// // Console.WriteLine();
// // }
// // Résultat :
// // 2 3
// // 5 6
// // 8 9

// // Example matrix block operations moved into a method for valid C# syntax
// static void ExampleMatrixBlocks()
// {
// double[,] B3 = new double[4, 4]; // par défaut rempli de 0

// // Remplir le bloc 1:3,1:3 avec 1
// for (int i = 1; i < 3; i++)
// {
// for (int j = 1; j < 3; j++)
// {
// B3[i, j] = 1;
// }
// }

// // Affichage
// for (int i = 0; i < 4; i++)
// {
// for (int j = 0; j < 4; j++)
// Console.Write(B3[i, j] + " ");
// Console.WriteLine();
// }
// // Résultat :
// // 0 0 0 0
// // 0 1 1 0
// // 0 1 1 0
// // 0 0 0 0

// // Place this code inside a method, e.g., MainExampleUsage
// static void MainExampleUsage()
// {
// Random rnd = new Random();
// double[,] X = Initialisation(5, 3, rnd);
// PrintMatrix(X);

// // np.random.seed(0) en C#
// Random rndSeeded = new Random(0); // seed pour reproductibilité

// // Générer des nombres aléatoires
// Console.WriteLine("Nombres aléatoires avec seed 0:");
// for (int i = 0; i < 5; i++)
// {
// Console.WriteLine(rndSeeded.NextDouble());
// }

// // A = np.random,randint(0, 10, [3, 4]) en C#
// int localRows = 3;
// int localCols = 4;
// int[,] A = new int[localRows, localCols];
// for (int i = 0; i < localRows; i++)
// {
// for (int j = 0; j < localCols; j++)
// {
// A[i, j] = rndSeeded.Next(0, 10); // génère un entier entre 0 et 9
// }
// }

// // Exemple d'utilisation
// // int[,] A = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
// // Console.WriteLine($"Sum: {Sum2D(A)}");
//     // Console.WriteLine($"Mean: {Mean2D(A)}");

// // Somme cumulée sur les lignes
// // double[,] rowCumSum = new double[A.GetLength(0), A.GetLength(1)];
// // for (int i = 0; i < A.GetLength(0); i++)
// // {
// // double cumSum = 0;
// // for (int j = 0; j < A.GetLength(1); j++)
// // {
// // cumSum += A[i, j];
// // rowCumSum[i, j] = cumSum;
// // }
// // }
// // Console.WriteLine("Somme cumulée sur les lignes:");
// // for (int i = 0; i < rowCumSum.GetLength(0); i++)
// // {
// // for (int j = 0; j < rowCumSum.GetLength(1); j++)
// // Console.Write($"{rowCumSum[i, j],6:F1} ");
// // Console.WriteLine();
// // }

// // Somme cumulée sur les colonnes
// // double[,] colCumSum = new double[A.GetLength(0), A.GetLength(1)];
// // for (int j = 0; j < A.GetLength(1); j++)
// // {
// // double cumSum = 0;
// // for (int i = 0; i < A.GetLength(0); i++)
// // {
// // cumSum += A[i, j];
// // colCumSum[i, j] = cumSum;
// // }
// // }
// // Console.WriteLine("Somme cumulée sur les colonnes:");
// // for (int i = 0; i < colCumSum.GetLength(0); i++)
// // {
// // for (int j = 0; j < colCumSum.GetLength(1); j++)
// // Console.Write($"{colCumSum[i, j],6:F1} ");
// // Console.WriteLine();
// // }

// // The following code should be inside a method, for example:
// static void ExampleMatrixCumulativeAndProduct(int[,] A)
// {
// // Somme cumulée totale
// double cumSumTotal = 0;
// double[,] totalCumSum = new double[A.GetLength(0), A.GetLength(1)];
// for (int i = 0; i < A.GetLength(0); i++)
// {
// for (int j = 0; j < A.GetLength(1); j++)
// {
// cumSumTotal += A[i, j];
// totalCumSum[i, j] = cumSumTotal;
// }
// }

// Console.WriteLine("Somme cumulée totale:");
// for (int i = 0; i < totalCumSum.GetLength(0); i++)
// {
// for (int j = 0; j < totalCumSum.GetLength(1); j++)
// Console.Write($"{totalCumSum[i, j],6:F1} ");
// Console.WriteLine();
// }

// // And call this method from your Main or another method, for example:
// // int[,] A = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
// // ExampleMatrixCumulativeAndProduct(A);

// // Exemple d'utilisation déplacé dans une méthode pour éviter les erreurs de déclaration de membre
// static void ExampleArgMinMaxND()
// {
// int[] dimensions = new int[] { 3, 3, 3 }; // dimensions de la matrice 3D
// int[] mat = new int[27]; // matrice 3D aplatie (3x3x3 = 27 éléments)
// for (int i = 0; i < mat.Length; i++)
// mat[i] = i + 1; // remplir avec des valeurs de 1 à 27

// var (maxVal, maxIndices) = ArgMaxND(dimensions, mat);
// Console.WriteLine($"Max value: {maxVal} at indices ({string.Join(", ", maxIndices)})");

// var (minVal, minIndices) = ArgMinND(dimensions, mat);
// Console.WriteLine($"Min value: {minVal} at indices ({string.Join(", ", minIndices)})");
// }

// // LENGTH D'UNE MATRICE A N DIMENSIONS
// static int LengthND(int[] dimensions)
// {
// int totalSize = 1;
// foreach (var d in dimensions)
// totalSize \*= d;
// return totalSize;
// }

// // Visualisation de la matrice
// PlotHeatmap(mat);
// // Suppression de la matrice
// mat = null;
// Console.WriteLine("\nMatrice supprimée.");
// }

// // //
// // plt.figure(figsize = (8, 6)) # Définit la taille de la figure
// // plt.plot(x, y) # Trace la courbe des points (x, y)
// // plt.plot(x, x \* _3) # Trace la courbe des points (x, x^3)
// // plt.title("Courbes de y et x^3") # Ajoute un titre à la figure
// // plt.xlabel("x") # Ajoute un label à l'axe x
// // plt.ylabel("y") # Ajoute un label à l'axe y
// // plt.legend(["y", "x^3"]) # Ajoute une légende pour les courbes
// // plt.grid() # Affiche une grille
// // plt.show() # Affiche la figure equivalente en C# avec OxyPlot
// // plt.savefig("courbes.png") # Enregistre la figure sous forme d'image
// static void PlotMultipleCurves()
// {
// int numPoints = 100;
// double[] x = new double[numPoints];
// double[] y = new double[numPoints];
// for (int i = 0; i < numPoints; i++)
// {
// x[i] = i _ 0.1;
// y[i] = Math.Sin(x[i]);

// }
// var plotModel = new OxyPlot.PlotModel { Title = "Courbes de y et x^3" };
// var lineSeries1 = new OxyPlot.Series.LineSeries
// {
// Title = "y",
// Color = OxyPlot.OxyColors.Blue,
// StrokeThickness = 2
// };
// var lineSeries2 = new OxyPlot.Series.LineSeries
// {
// Title = "x^3",
// Color = OxyPlot.OxyColors.Red,
// StrokeThickness = 2
// };
// for (int i = 0; i < numPoints; i++)
// {
// lineSeries1.Points.Add(new OxyPlot.DataPoint(x[i], y[i]));
// lineSeries2.Points.Add(new OxyPlot.DataPoint(x[i], Math.Pow(x[i], 3)));
// }
// plotModel.Series.Add(lineSeries1);
// plotModel.Series.Add(lineSeries2);
// plotModel.Axes.Add(new OxyPlot.Axes.LinearAxis { Position = OxyPlot.Axes.AxisPosition.Bottom, Title = "x" });
// plotModel.Axes.Add(new OxyPlot.Axes.LinearAxis { Position = OxyPlot.Axes.AxisPosition.Left, Title = "y" });
// // Propriétés LegendPlacement, LegendPosition, LegendBorderThickness, LegendBackground supprimées (non supportées en OxyPlot core)
// // Bloc Windows Forms supprimé pour compatibilité .NET 8.0

// // Enregistrer la figure sous forme d'image
// var pngExporter = new OxyPlot.SkiaSharp.PngExporter { Width = 800, Height = 600, Background = OxyPlot.OxyColors.White };
// pngExporter.Export(plotModel, "courbes.png");

// }

// // Enregistrer la figure sous forme d'image (non compatible OxyPlot.WindowsForms)
// // var pngExporter = new OxyPlot.WindowsForms.PngExporter { Width = 800, Height = 600, Background = OxyPlot.OxyColors.White };
// // pngExporter.ExportToFile(plotModel, "interactive_plot.png");

// }
"# ml-demo" 
"# ml-demo" 
"# ml-demo" 
"# ml-demo" 
"# mldemo" 
"# ml" 

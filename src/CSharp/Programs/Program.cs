using MachineLearningApp;
using System;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using OxyPlot;
using OxyPlot.Series;
using System.Collections.Generic;
using System.Numerics;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Xml.Serialization;
using System.Security.AccessControl;
using System.Diagnostics;
using System.Runtime.Remoting;
using System.Diagnostics.CodeAnalysis;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Reflection.Metadata;
using System.Data;
using System.Reflection.PortableExecutable;
using System.Reflection.Emit;
using Emgu.CV;

// using System.Windows.Forms; // supprimé pour compatibilité .NET 8


// // Charger le dataset Iris
// var mlContext = new MLContext();
// var data = mlContext.Data.LoadFromTextFile<IrisData>("iris.data", separatorChar: ',', hasHeader: false);
// var dataEnumerable = mlContext.Data.CreateEnumerable<IrisData>(data, reuseRowObject: false).ToList();

// // Extraire les caractéristiques et les étiquettes
// var X = dataEnumerable.Select(d => new double[] { d.SepalLength, d.SepalWidth, d.PetalLength, d.PetalWidth }).ToArray();
// var y = dataEnumerable.Select(d => d.Label).ToArray();
// var names = dataEnumerable.Select(d => d.Label).Distinct().ToArray();

// Console.WriteLine($"x contient {X.Length} échantillons et {X[0].Length} caractéristiques.");
// Console.WriteLine($"y contient {y.Length} échantillons.");
// Console.WriteLine($"Les classes sont : {string.Join(", ", names)}.");
// Console.WriteLine($"il y a {names.Length} classes.");

// Helper function to handle output directory
static string GetOutputPath(string filename)
{
    string outputDir = "outputs";
    if (!Directory.Exists(outputDir))
        Directory.CreateDirectory(outputDir);
    return Path.Combine(outputDir, filename);
}

static void InvokeStaticMethod(string typeFullName, string methodName, params object[] args)
{
    var assembly = typeof(MachineLearningApp.GraphiqueMachineLearning).Assembly;
    var targetType = assembly.GetType(typeFullName);
    if (targetType == null)
    {
        Console.WriteLine($"Type introuvable : {typeFullName}");
        return;
    }

    var method = targetType
        .GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
        .FirstOrDefault(m =>
        {
            if (m.Name != methodName)
            {
                return false;
            }

            var parameters = m.GetParameters();
            if (args.Length > parameters.Length)
            {
                return false;
            }

            return parameters
                .Skip(args.Length)
                .All(p => p.IsOptional);
        });

    if (method == null)
    {
        Console.WriteLine($"Méthode introuvable : {typeFullName}.{methodName}");
        return;
    }

    var methodParameters = method.GetParameters();
    var invokeArgs = new object[methodParameters.Length];

    for (int i = 0; i < methodParameters.Length; i++)
    {
        if (i < args.Length)
        {
            invokeArgs[i] = args[i];
        }
        else
        {
            var defaultValue = methodParameters[i].DefaultValue;
            invokeArgs[i] = defaultValue == DBNull.Value ? Type.Missing : defaultValue!;
        }
    }

    method.Invoke(null, invokeArgs);
}

GraphiqueMachineLearning.CreerGraphiqueEntrainement(GetOutputPath("graphique_ml_csharp.png"));
Console.WriteLine("Graphique C# généré : outputs/graphique_ml_csharp.png");
GraphiqueMachineLearning.CreerNuageDePoints(GetOutputPath("graphique_nuage_de_points.png"), 700);
Console.WriteLine("Nuage de points C# généré : outputs/graphique_nuage_de_points.png");
GraphiqueMachineLearning.CreerNuageDePointsKMeans(GetOutputPath("graphique_kmeans_frontiere.png"), 1800, 3);
Console.WriteLine("Nuage de points + K-Means généré : outputs/graphique_kmeans_frontiere.png");
GraphiqueMachineLearning.CreerGraphiqueVentesRegression(GetOutputPath("graphique_ventes_regression.png"), 220);
Console.WriteLine("Graphique ventes (linéaire + quadratique) généré : outputs/graphique_ventes_regression.png");
// GraphiqueProbabilites.CreerInfographieLoisProbabilite(GetOutputPath("lois_probabilite_datascience.png"));
// Console.WriteLine("Infographie des lois de probabilité générée : outputs/lois_probabilite_datascience.png");
InvokeStaticMethod("MachineLearningApp.GraphiquePro", "CreerGraphique", GetOutputPath("graphique_pro_detection.png"), GetOutputPath("graphique_pro_detection.html"));
Console.WriteLine("Graphique pro généré : outputs/graphique_pro_detection.png");
Console.WriteLine("Dashboard web généré : outputs/graphique_pro_detection.html");
InvokeStaticMethod("MachineLearningApp.GraphiquePro", "CreerGraphiqueReseauCommunautes", GetOutputPath("graphique_reseau_clusters.html"));
Console.WriteLine("Graphe réseau clusters généré : outputs/graphique_reseau_clusters.html");
GraphiqueMachineLearning.CreerGraphiqueLogLog(GetOutputPath("graphique_loglog_detection.png"));
GraphiqueMachineLearning.CreerGraphiqueRadar(GetOutputPath("graphique_radar.png"));
GraphiqueMachineLearning.CreerGraphiqueFonctionCout3D(GetOutputPath("graphique_fonction_cout_3d_csharp.html"));
InvokeStaticMethod("MachineLearningApp.DashboardML", "CreerDashboardChurnAnalysis", GetOutputPath("dashboard_churn_ml_csharp.html"));
InvokeStaticMethod("MachineLearningApp.IAExemple", "DemoClassificationBinaire");

// Appel de la fonction Fibonacci depuis la classe Fonctions

int fibCent = Fonctions.Fibonacci(100);
Console.WriteLine($"Le 100ème nombre de Fibonacci est : {fibCent}.");


int factCinq = Fonctions.Factorial(5);
Console.WriteLine($"5! = {factCinq}.");

int power = Fonctions.Power(2, 8);
Console.WriteLine($"2^8 = {power}.");

int gcd = Fonctions.GCD(36, 60);
Console.WriteLine($"PGCD(36, 60) = {gcd}.");

int sum = Fonctions.Sum(10, 20);
Console.WriteLine($"La somme de 10 et 20 est : {sum}.");

double average = Fonctions.Average(10, 20);
Console.WriteLine($"La moyenne de 10 et 20 est : {average}.");

int a = 48, b = 18;
int gcdResult = Fonctions.GCD(a, b);
Console.WriteLine($"Le PGCD de {a} et {b} est : {gcdResult}.");

int revNub = Fonctions.ReverseNumber(12345);
Console.WriteLine($"Le nombre 12345 inversé est : {revNub}.");

bool prime = Fonctions.IsPrime(29);
Console.WriteLine($"29 est-il un nombre premier ? {prime}.");

int lcn = Fonctions.LCM(12, 15);
Console.WriteLine($"Le PPCM de 12 et 15 est : {lcn}.");

int countDigits = Fonctions.CountDigits(123456);
Console.WriteLine($"Le nombre de chiffres dans 123456 est : {countDigits}.");

double[,] matrix = MachineLearningUtils.Initialisation_Impl(3, 4, new Random());
Console.WriteLine("Matrice initialisée :");
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write($"{matrix[i, j]:F2} ");
    }
    Console.WriteLine();
}

double[,] raveled = MachineLearningUtils.ravel(matrix);
Console.WriteLine("Matrice ravelée :");
for (int i = 0; i < raveled.GetLength(0); i++)
{
    Console.WriteLine($"{raveled[i, 0]:F2}");
}

int[,] mat2D = new int[,] { { 1, 2 }, { 3, 4 } };
double sum2D = MachineLearningUtils.Sum2D_Impl(mat2D);
Console.WriteLine($"La somme de la matrice 2D est : {sum2D}.");

int[,] mat2D2 = new int[,] { { 1, 2 }, { 3, 4 } };
double mean2D = MachineLearningUtils.Mean2D_Impl(mat2D2);

Console.WriteLine($"La moyenne de la matrice 2D est : {mean2D}.");

int[,] mat2D3 = new int[,] { { 1, 2 }, { 3, 4 } };
MachineLearningUtils.PrintMatrix2(MachineLearningUtils.Initialisation_Impl(2, 3, new Random()));


var trad = MachineLearningUtils.Translate("Hello, how are you?", "fr");
Console.WriteLine($"Traduction de 'Hello, how are you?' en français : {trad}.");


int aMod = 10, bMod = 3;
Console.Write($"Le résultat de {aMod} modulo {bMod} est : ");
Fonctions.modulo(aMod, bMod);

var racine = 16;
Console.Write($"La racine carrée de {racine} est : ");
Fonctions.racineCarree(racine);

var racineNeg = -4;
Console.Write($"La racine carrée de {racineNeg} est : ");
Fonctions.racineCarree(racineNeg);

double prix = Fonctions.prixTTC(100, 20);
Console.WriteLine($"Le prix TTC pour un prix HT de 100 et une TVA de 20% est : {prix}.");

// Correction: Appel de conversionDistance avec 2 arguments (valeur et unité source)
double milles = Fonctions.conversionDistance(5, "km");
Console.WriteLine($"5 kilomètres équivalent à {milles} miles.");


// // Convertir en hexadécimal
int b3 = 243;
string hex = b3.ToString("X"); // "X" pour majuscule, "x" pour minuscule

Console.WriteLine("0x" + hex); // affiche : 0xF

byte[] bytes2 = { 1, 8, 15, 255 };

foreach (byte b4 in bytes2)
{
    Console.WriteLine($"Byte {b4} → Hex 0x{b4:X}");
}

// // Convertir un nombre en binaire
int number = 15;
string binary = Convert.ToString(number, 2);
Console.WriteLine($"Décimal {number} → Binaire 0b{binary}");


// // Exemple correct de génération et affichage d'une matrice aléatoire
int rows = 3;
int cols = 4;
double[,] mat = new double[rows, cols];
Random rnd = new Random();
for (int i = 0; i < rows; i++)
    for (int j = 0; j < cols; j++)
        mat[i, j] = rnd.NextDouble(); // valeur entre 0 et 1

Console.WriteLine("Matrice générée aléatoirement :");
for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
        Console.Write(mat[i, j].ToString("F4") + "\t");
    Console.WriteLine();
}


int x3 = 25;
string y3 = "Clermont-Ferrand";
string message_formate = String.Format(
"La température est de {0} degrés Celsius aujourd'hui à {1}", x3, y3
);
Console.WriteLine(message_formate);
// Même résultat : La température est de 25 degrés Celsius aujourd'hui à Clermont-Ferrand.


// // Crée une liste de 1 à 100
List<int> numbers1 = Enumerable.Range(1, 100).ToList();

// // Mélange la liste
Random rnd4 = new Random();
numbers1 = numbers1.OrderBy(x => rnd4.Next()).ToList();

// // Prends les 5 premiers éléments
List<int> sample1 = numbers1.Take(5).ToList();

// // Affiche
Console.WriteLine(string.Join(", ", sample1));


double[] arr = MachineLearningUtils.Arange(0, 10, 2);
Console.WriteLine(string.Join(", ", arr)); // 0, 2, 4, 6, 8



double[,] C2 = new double[5, 5]; // rempli de 0

for (int i = 0; i < 5; i += 2) // pas 2 sur les lignes
{
    for (int j = 0; j < 5; j += 2) // pas 2 sur les colonnes
    {
        C2[i, j] = 1;
    }
}

// // Affichage
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
        Console.Write(C2[i, j] + " ");
    Console.WriteLine();
}
// // Résultat :
// // 1 0 1 0 1
// // 0 0 0 0 0
// // 1 0 1 0 1
// // 0 0 0 0 0
// // 1 0 1 0 1

// // boolean indexing
double[,] D2 = new double[4, 4]; // rempli de 0
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
    {
        if ((i + j) % 2 == 0) // condition pour les indices pairs
        {
            D2[i, j] = 1;
        }
    }
}

// // Affichage
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
        Console.Write(D2[i, j] + " ");
    Console.WriteLine();
}

double[,] E2 = new double[5, 5]; // rempli de 0
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (i == j || i + j == 4) // condition pour la diagonale principale et secondaire
        {
            E2[i, j] = 1;
        }
    }
}
int[,] A5 = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

// // Remplacer tous les éléments inférieurs à 5 par 10
for (int i = 0; i < A5.GetLength(0); i++)
{
    for (int j = 0; j < A5.GetLength(1); j++)
    {
        if (A5[i, j] < 5)
            A5[i, j] = 10;
    }
}

// // Affichage
for (int i = 0; i < A5.GetLength(0); i++)
{
    for (int j = 0; j < A5.GetLength(1); j++)
        Console.Write(A5[i, j] + " ");
    Console.WriteLine();
}


// // // Créer un tableau 2D pour stocker le grayscale
int width1 = 100; // exemple de largeur
int height1 = 100; // exemple de hauteur
Bitmap face1 = new Bitmap(width1, height1);

byte[,] grayFace1 = new byte[height1, width1];

for (int y4 = 0; y4 < height1; y4++)
{
    for (int x4 = 0; x4 < width1; x4++)
    {
        Color pixel2 = face1.GetPixel(x4, y4);
        // conversion en gris : moyenne simple (ou formule plus précise)
        grayFace1[y4, x4] = (byte)((pixel2.R + pixel2.G + pixel2.B) / 3);
    }
}

// // sum sur les lignes
int[,] A = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
double[] rowSums = new double[A.GetLength(0)];
for (int i = 0; i < A.GetLength(0); i++)
{

    double rowSum = 0;
    for (int j = 0; j < A.GetLength(1); j++)
        sum += A[i, j];
    rowSums[i] = sum;
}
Console.WriteLine("Sum sur les lignes: " + string.Join(", ", rowSums));

// // sum sur les colonnes
double[] colSums = new double[A.GetLength(1)];
for (int j = 0; j < A.GetLength(1); j++)
{
    double colSum = 0;
    for (int i = 0; i < A.GetLength(0); i++)
        sum += A[i, j];
    colSums[j] = sum;
}

Console.WriteLine("Sum sur les colonnes: " + string.Join(", ", colSums));


// // Produit d'une matrice
double product = 1;
for (int i = 0; i < A.GetLength(0); i++)
{
    for (int j = 0; j < A.GetLength(1); j++)
        product *= A[i, j];
}
Console.WriteLine($"Le produit de tous les éléments de A est: {product}");

// // Affichage de la matrice A
Console.WriteLine("Matrice A:");
for (int i = 0; i < A.GetLength(0); i++)
{
    for (int j = 0; j < A.GetLength(1); j++)
        Console.Write(A[i, j] + " ");
    Console.WriteLine();
}

// // A.argmin() en C#
int minValLocal = A[0, 0];
int minRowLocal = 0, minColLocal = 0;
for (int i = 0; i < A.GetLength(0); i++)
{
    for (int j = 0; j < A.GetLength(1); j++)
    {
        if (A[i, j] < minValLocal)
        {
            minValLocal = A[i, j];
            minRowLocal = i;
            minColLocal = j;
        }
    }
}
Console.WriteLine($"Minimum value: {minValLocal} at position ({minRowLocal}, {minColLocal})");


int maxValLocal = A[0, 0];
int maxRowLocal = 0, maxColLocal = 0;
for (int i = 0; i < A.GetLength(0); i++)
{
    for (int j = 0; j < A.GetLength(1); j++)
    {
        if (A[i, j] > maxValLocal)
        {
            maxValLocal = A[i, j];
            maxRowLocal = i;
            maxColLocal = j;
        }
    }
}
Console.WriteLine($"Maximum value: {maxValLocal} at position ({maxRowLocal}, {maxColLocal})");


double Broadcasting(double[,] A, double[] b)
{
    int rows = A.GetLength(0);
    int cols = A.GetLength(1);
    double[,] result = new double[rows, cols];
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            result[i, j] = A[i, j] + b[j]; // broadcasting de b sur les colonnes de A
        }
    }
    return result[0, 0]; // juste pour démonstration
}

// Conversion de A (int[,]) en double[,]
double[,] A_double = new double[A.GetLength(0), A.GetLength(1)];
for (int i = 0; i < A.GetLength(0); i++)
    for (int j = 0; j < A.GetLength(1); j++)
        A_double[i, j] = A[i, j];

Console.WriteLine($"Résultat du broadcasting: {Broadcasting(A_double, new double[] { 1, 2, 3 })}");

// Exemple d'utilisation de Reshape : convertir la matrice aléatoire 3x4 en 4x3
var reshaped = ArrayUtils.Reshape(mat, 4, 3);
Console.WriteLine("Matrice reshaped 4x3 :");
for (int i = 0; i < reshaped.GetLength(0); i++)
{
    for (int j = 0; j < reshaped.GetLength(1); j++)
        Console.Write(reshaped[i, j].ToString("F4") + "\t");
    Console.WriteLine();
}

// `ArrayUtils` moved to ArrayUtils.cs to satisfy top-level statements rules

int[,] A6 = new int[,] { { 1, 2 }, { 3, 4 } };
int[,] B6 = new int[,] { { 5, 6 }, { 7, 8 } };
int[,] C6 = new int[A6.GetLength(0), A6.GetLength(1)];
for (int i = 0; i < A6.GetLength(0); i++)
{
    for (int j = 0; j < A6.GetLength(1); j++)
    {
        C6[i, j] = A6[i, j] + B6[i, j];
    }
}
Console.WriteLine("Résultat de A + B :");
for (int i = 0; i < C6.GetLength(0); i++)
{
    for (int j = 0; j < C6.GetLength(1); j++)
        Console.Write(C6[i, j] + " ");
    Console.WriteLine();
}


// Sample the sinus function locally since MachineLearningUtils.PlotFunction is not available
int GRAPHE = 1000;
double xMin = -10.0, xMax = 10.0;
double[] xs = Enumerable.Range(0, GRAPHE).Select(i => xMin + i * (xMax - xMin) / (GRAPHE - 1)).ToArray();
double[] ys = xs.Select(x => Math.Sin(x)).ToArray();
// ...existing code...
var sampleYs = ys.Take(5).Select(v => v.ToString("F3"));
Console.WriteLine($"Graphe 'Sinus' échantillonné en {GRAPHE} points. Exemples: {string.Join(", ", sampleYs)}");
/// ...existing code...
/// 

// Console.WriteLine(^1..^0); // Invalid C# slicing, commented out
Console.WriteLine("Hello, World!");

var tuple = Tuple.Create(1, "One");
Console.WriteLine(tuple);

// slicing example
string[] fruits = { "Apple", "Banana", "Cherry", "Date", "Elderberry" };
string[] slicedFruits = fruits[1..4]; // Not supported in all C# versions, comment out if error
Console.WriteLine(string.Join(", ", slicedFruits));

// slicing avec un pas de 2 (not valid C# syntax, commented out)
string[] slicedFruitsWithStep = fruits[0..^0]; // Not supported in C#, this is Python-like syntax

Console.WriteLine(string.Join(", ", slicedFruitsWithStep));

var step2 = fruits
.Where((item, index) => index % 2 == 0)
.ToArray();

List<string> result = new List<string>();
for (int i = 0; i < fruits.Length; i += 2)
{
    result.Add(fruits[i]);
}
// Removed duplicate declaration of step2

List<string> fruitsList = fruits.ToList();
fruitsList.Add("Figue");

fruitsList.Insert(2, "poire");

fruitsList.AddRange(new List<string> { "Melon", "Pastèque", "Ananas", "Mangue", "Papaye", "Kiwi", "Framboise", "Myrtille", "Groseille", "Cassis" });

Console.WriteLine(string.Join(", ", fruitsList));

// int tailleFruits = fruitsList.Length; // List<T> has no Length, use Count
int tailleFruits = fruitsList.Count;
Console.WriteLine($"Taille du tableau fruits: {tailleFruits}");

int tailleFruitsList = fruitsList.Count;
Console.WriteLine($"Taille de la liste fruitsList: {tailleFruitsList}");

// sort the list
fruitsList.Sort();
Console.WriteLine(string.Join(", ", fruitsList));

fruitsList.Reverse();
Console.WriteLine(string.Join(", ", fruitsList));

fruitsList.Sort((a, b) => a.Length.CompareTo(b.Length));
Console.WriteLine(string.Join(", ", fruitsList));

fruitsList.Contains("Banana"); // true

int nombreDeFruits = fruitsList.Count(x => x == "Banana"); // 1
Console.WriteLine($"Nombre de 'Banana' dans la liste: {nombreDeFruits}");

if (fruitsList.Contains("Banana"))
{
    Console.WriteLine("Banana est dans la liste.");
}
else
{
    Console.WriteLine("Banana n'est pas dans la liste.");
}

foreach (string fruit in fruitsList)
{
    Console.WriteLine(fruit);
}

for (int i = 0; i < fruitsList.Count; i++)
{
    Console.WriteLine(fruitsList[i]);
}

foreach (var i in fruitsList.Select((value, index) => new { value, index }))
{

    Console.WriteLine($"Index: {i.index}, Value: {i.value}");

}


Random rnd2 = new Random();

// // Crée une matrice 3x300
double[,] w1 = new double[3, 300];
double[,] w2 = new double[10, 10];
double[,] b1 = new double[30, 10];
double[,] b2 = new double[10, 1];

// // Dictionnaire pour stocker les paramètres
Dictionary<string, double[,]> parametres = new Dictionary<string, double[,]>
{
{ "w1", w1 },
{ "w2", w2 },
{ "b1", b1 },
{ "b2", b2 }
};

// // Exemple d'accès
Console.WriteLine(parametres["w1"][0, 0]); // affiche le premier élément
Console.WriteLine(parametres["b2"][0, 0]); // affiche le premier élément de b2
Console.WriteLine(parametres["w2"][0, 0]); // affiche le premier élément de w2
Console.WriteLine(parametres["b1"][0, 0]); // affiche le premier élément de b1

// // Usage
double[,] W1 = MachineLearningUtils.Initialisation_Impl(3, 300, rnd); // Duplicate declaration, commented out
double[,] B2 = MachineLearningUtils.Initialisation_Impl(10, 1, rnd); // Duplicate declaration, commented out



// // Créer un vecteur
var v = MathNet.Numerics.LinearAlgebra.Vector<double>.Build.DenseOfArray(new double[] { 1, 2, 3, 4 });
Console.WriteLine(v);
var m = MathNet.Numerics.LinearAlgebra.Matrix<double>.Build.DenseOfArray(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
Console.WriteLine(m);
var m2 = m.TransposeThisAndMultiply(m);
Console.WriteLine(m2);


// // Affichage de la matrice A
Console.WriteLine("Matrice A (3x4) avec des entiers aléatoires entre 0 et 9:");

int localRows = A.GetLength(0);
int localCols = A.GetLength(1);

for (int i = 0; i < localRows; i++)
{
    for (int j = 0; j < localCols; j++)
    {
        Console.Write(A[i, j] + " ");
    }
    Console.WriteLine();
}



// // Sum d'une matrice
double sumMat = 0;
for (int i = 0; i < A.GetLength(0); i++)
{
    for (int j = 0; j < A.GetLength(1); j++)
    {
        sum += A[i, j];
    }
}
Console.WriteLine($"La somme de tous les éléments de A est: {sum}");

// // Moyenne d'une matrice
double mean = sum / (A.GetLength(0) * A.GetLength(1));
Console.WriteLine($"La moyenne de tous les éléments de A est: {mean}");


// // Exemple : matrice 3x3
double[,] data = new double[,]
{
{ 1, 2, 3 },
{ 4, 5, 6 },
{ 7, 8, 10 } // légèrement modifiée pour non-singulière
};

// // Créer une matrice Math.NET
var matrixA = MathNet.Numerics.LinearAlgebra.Matrix<double>.Build.DenseOfArray(data);


// // Calculer la pseudo-inverse via SVD
var A_pinv = matrixA.PseudoInverse();

Console.WriteLine("Pseudo-inverse de A :");
Console.WriteLine(A_pinv);

// np,linealg.eig pour une matrice 4x4
// Décomposition en valeurs propres pour une matrice 4x4
static (Complex[] eigenvalues, Complex[,] eigenvectors) EigenDecomposition4x4(double[,] mat)
{
    if (mat.GetLength(0) != 4 || mat.GetLength(1) != 4)
        throw new ArgumentException("La matrice doit être de taille 4x4.");

    // Construire la matrice Math.NET à partir du tableau double[,]
    var md = MathNet.Numerics.LinearAlgebra.Matrix<double>.Build.DenseOfArray(mat);

    // Décomposition en valeurs propres (EVD)
    var evd = md.Evd();

    // Récupérer les valeurs propres et vecteurs propres (types Complex)
    var eigenValuesVec = evd.EigenValues;      // Vector<Complex>
    var eigenVectorsMat = evd.EigenVectors;    // Matrix<Complex>

    // Convertir en tableaux natifs
    var eigenValues = eigenValuesVec.ToArray();
    var eigenVectors = new Complex[4, 4];
    for (int i = 0; i < 4; i++)
    {
        for (int j = 0; j < 4; j++)
        {
            eigenVectors[i, j] = eigenVectorsMat[i, j];
        }
    }

    return (eigenValues, eigenVectors);
}

// Exemple d'utilisation pour éviter l'avertissement "never used" et vérifier le fonctionnement
double[,] example4x4 = new double[,]
{
    { 1.0, 2.0, 3.0, 4.0 },
    { 5.0, 6.0, 7.0, 8.0 },
    { 9.0, 10.0, 11.0, 12.0 },
    { 13.0, 14.0, 15.0, 16.0 }
};

var (vals4, vecs4) = EigenDecomposition4x4(example4x4);
Console.WriteLine("Eigenvalues (4x4): " + string.Join(", ", vals4.Select(c => c.ToString())));


int n = 1000;
Console.WriteLine($"Fibonacci(n) = {Fonctions.Fibonacci(n)}");

int x1 = -2;
Fonctions.valeurAbsolue(x1); // Affiche 2


double y1 = 3.14;
Console.WriteLine(Math.Round(y1)); // Affiche 3

int[] nums1 = { 8, 9, 10, 15 };
foreach (int n1 in nums1)
{
    Console.WriteLine($"Décimal {n1} → Octal 0o{Convert.ToString(n1, 8)}");
}


byte by1 = 15;

// Convertir en base 8
string octal = Convert.ToString(by1, 8);

Console.WriteLine("0o" + octal); // affiche : 0o17

byte[] bytes1 = { 1, 8, 15, 255 };

foreach (byte by2 in bytes1)
{
    Console.WriteLine($"Byte {b2} → Octal 0o{Convert.ToString(by2, 8)}");
}

byte by3 = 15;

// Convertir en hexadécimal
string hexa = by3.ToString("X"); // "X" pour majuscule, "x" pour minuscule

Console.WriteLine("0x" + hexa); // affiche : 0xF

using (StreamWriter fw = new StreamWriter(GetOutputPath("csharp_output.txt")))
{
    fw.WriteLine("=====================================");
    fw.WriteLine("          C# OUTPUT");
    fw.WriteLine("=====================================");
    fw.WriteLine();

    for (int i2 = 1; i2 <= 10; i2++)
    {
        fw.WriteLine($"Ligne {i2} , math.pow({i2}, 2) = {Math.Pow(i2, 2)}");
    }
    fw.WriteLine();
    fw.WriteLine("=====================================");
    fw.Close();
}


static double[,] HStack(double[,] A, double[,] B)
{
    int rows = A.GetLength(0);
    int colsA = A.GetLength(1);
    int colsB = B.GetLength(1);

    if (B.GetLength(0) != rows)
        throw new ArgumentException("Les matrices doivent avoir le même nombre de lignes pour HStack.");

    double[,] result = new double[rows, colsA + colsB];

    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < colsA; j++)
            result[i, j] = A[i, j];
        for (int j = 0; j < colsB; j++)
            result[i, j + colsA] = B[i, j];
    }

    return result;
}


// Example usage to avoid "declared but never used"
double[,] _hA = new double[,] { { 1, 2 }, { 3, 4 } };
double[,] _hB = new double[,] { { 5 }, { 6 } };
double[,] _hC = HStack(_hA, _hB);
Console.WriteLine("HStack result:");
for (int _i = 0; _i < _hC.GetLength(0); _i++)
{
    for (int _j = 0; _j < _hC.GetLength(1); _j++)
        Console.Write(_hC[_i, _j] + " ");
    Console.WriteLine();
}


static double[,] VStack(double[,] A, double[,] B)
{
    int rowsA = A.GetLength(0);
    int rowsB = B.GetLength(0);
    int cols = A.GetLength(1);

    if (B.GetLength(1) != cols)
        throw new ArgumentException("Les matrices doivent avoir le même nombre de colonnes pour VStack.");

    double[,] result = new double[rowsA + rowsB, cols];

    for (int i = 0; i < rowsA; i++)
    {
        for (int j = 0; j < cols; j++)
            result[i, j] = A[i, j];
    }

    for (int i = 0; i < rowsB; i++)
    {
        for (int j = 0; j < cols; j++)
            result[i + rowsA, j] = B[i, j];
    }

    return result;
}

static double[,] concatenate(double[,] A, double[,] B, int axis)
{
    if (axis == 0) // concaténer verticalement
        return VStack(A, B);
    else if (axis == 1) // concaténer horizontalement
        return HStack(A, B);
    else
        throw new ArgumentException("Axis must be 0 (vertical) or 1 (horizontal).");
}


// Example usage to avoid "declared but never used"
double[,] concatHoriz = concatenate(_hA, _hB, 1);
Console.WriteLine("Concatenate axis=1 result:");
for (int i = 0; i < concatHoriz.GetLength(0); i++)
{
    for (int j = 0; j < concatHoriz.GetLength(1); j++)
        Console.Write(concatHoriz[i, j] + " ");
    Console.WriteLine();
}

// Prepare a matrix with the same number of columns as `_hA` for vertical concatenation
double[,] _vB = new double[,] { { 5, 6 }, { 7, 8 } };
double[,] concatVert = concatenate(_hA, _vB, 0);
Console.WriteLine("Concatenate axis=0 result:");
for (int i = 0; i < concatVert.GetLength(0); i++)
{
    for (int j = 0; j < concatVert.GetLength(1); j++)
        Console.Write(concatVert[i, j] + " ");
    Console.WriteLine();
}


static double[,] reshape(double[,] mat, int newRows, int newCols)
{
    int totalElements = mat.GetLength(0) * mat.GetLength(1);
    if (newRows * newCols != totalElements)
        throw new ArgumentException("Le nombre d'éléments doit rester constant lors du reshape.");

    double[,] result = new double[newRows, newCols];
    for (int i = 0; i < totalElements; i++)
    {
        int oldRow = i / mat.GetLength(1);
        int oldCol = i % mat.GetLength(1);
        int newRow = i / newCols;
        int newCol = i % newCols;
        result[newRow, newCol] = mat[oldRow, oldCol];
    }
    return result;
}

// Exemple d'utilisation
static void ExampleReshapeUsage()
{
    double[,] original1 = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
    double[,] reshaped = reshape(original1, 3, 2);
    Console.WriteLine("Matrice originale:");
    MachineLearningUtils.PrintMatrix2(original1);
    Console.WriteLine("Matrice reshaped (3x2):");
    MachineLearningUtils.PrintMatrix2(reshaped);
}

ExampleReshapeUsage();


// Exemple d'utilisation
static void DemoMatrixStacking()
{
    double[,] A1 = new double[,] { { 1, 2 }, { 3, 4 } };
    double[,] B1 = new double[,] { { 5, 6 }, { 7, 8 } };

    double[,] hStacked = HStack(A1, B1);
    Console.WriteLine("HStack(A, B):");
    MachineLearningUtils.PrintMatrix(hStacked);

    double[,] vStacked = VStack(A1, B1);
    Console.WriteLine("VStack(A, B):");
    MachineLearningUtils.PrintMatrix(vStacked);

    double[,] A2 = new double[,] { { 1, 2 }, { 3, 4 } };
    double[,] B2 = new double[,] { { 5, 6 }, { 7, 8 } };

    double[,] concatenatedVertical = concatenate(A2, B2, 0);
    Console.WriteLine("Concatenation verticale (axis=0):");
    MachineLearningUtils.PrintMatrix(concatenatedVertical);
    double[,] concatenatedHorizontal = concatenate(A2, B2, 1);
    Console.WriteLine("Concatenation horizontale (axis=1):");
    MachineLearningUtils.PrintMatrix(concatenatedHorizontal);
}
DemoMatrixStacking();



// double[] linspaceResult = MachineLearningUtils.Linspace(0, 10, 5);
// Console.WriteLine(string.Join(", ", linspaceResult)); // Affiche : 0, 2.5, 5, 7.5, 10

object exponentialResult = MachineLearningUtils.ExpMatrixND(new int[] { 2, 2 }, new double[] { 0, 1, 2, 3 });
Console.WriteLine("Exponential of the matrix:");

// Handle possible return shapes (jagged array, 2D array, or flat array)
if (exponentialResult is double[][] jagged)
{
    for (int i = 0; i < jagged.Length; i++)
    {
        for (int j = 0; j < jagged[i].Length; j++)
            Console.Write(jagged[i][j].ToString("F4") + "\t");
        Console.WriteLine();
    }
}
else if (exponentialResult is double[,] matrix2D)
{
    int matrixRows = matrix2D.GetLength(0);
    int matrixCols = matrix2D.GetLength(1);
    for (int i = 0; i < matrixRows; i++)
    {
        for (int j = 0; j < matrixCols; j++)
            Console.Write(matrix2D[i, j].ToString("F4") + "\t");
        Console.WriteLine();
    }
}
else if (exponentialResult is double[] flat)
{
    for (int i = 0; i < flat.Length; i++)
        Console.Write(flat[i].ToString("F4") + "\t");
    Console.WriteLine();
}
else
{
    Console.WriteLine("Unexpected exponentialResult type: " + (exponentialResult?.GetType().ToString() ?? "null"));
}


//  Exemple d'utilisation Logmatrix
// Normalize the return of LogMatrixND to a double[,] (it may return a double[] or a double[,])
object logResultObj = MachineLearningUtils.LogMatrixND(new int[] { 2, 2 }, new double[] { 1, Math.E, Math.E * Math.E, Math.E * Math.E * Math.E });
double[,] logMatrixResult;
if (logResultObj is double[,] logMat2D)
{
    logMatrixResult = logMat2D;
}
else if (logResultObj is double[] flat)
{
    int rowsLog = 2, colsLog = 2;
    if (flat.Length != rowsLog * colsLog) throw new InvalidOperationException("Unexpected length from LogMatrixND");
    logMatrixResult = new double[rowsLog, colsLog];
    for (int i = 0; i < rowsLog; i++)
        for (int j = 0; j < colsLog; j++)
            logMatrixResult[i, j] = flat[i * colsLog + j];
}
else
{
    throw new InvalidOperationException("Unexpected return type from LogMatrixND");
}
Console.WriteLine("Logarithm of the matrix:");
for (int i = 0; i < logMatrixResult.GetLength(0); i++)
{
    for (int j = 0; j < logMatrixResult.GetLength(1); j++)
        Console.Write(logMatrixResult[i, j].ToString("F4") + "\t");
    Console.WriteLine();
}

//  exemple d'utilisation l'ecart type d'une matrice

double[,] matEcartType = new double[,] { { 1, 2 }, { 3, 4 } };
int[] matShape = new int[] { matEcartType.GetLength(0), matEcartType.GetLength(1) };
double[] matFlat = new double[matEcartType.Length];
for (int i = 0; i < matEcartType.GetLength(0); i++)
{
    for (int j = 0; j < matEcartType.GetLength(1); j++)
    {
        matFlat[i * matEcartType.GetLength(1) + j] = matEcartType[i, j];
    }
}
double ecartType = MachineLearningUtils.StdDevND(matShape, matFlat);
Console.WriteLine($"L'écart type de la matrice est : {ecartType}.");

//  exemple d'utilisation de la variance d'une matrice
double variance = MachineLearningUtils.VarianceND(matShape, matFlat);
Console.WriteLine($"La variance de la matrice est : {variance}.");

//  exemple d'utilisation de la correlation d'une matrice
double correlation = MachineLearningUtils.CorrelationND(matShape, matFlat, matFlat);
Console.WriteLine($"La corrélation de la matrice est : {correlation}.");

// Exemple d'utilisation de l'algebre linéaire : produit matriciel
double[,] A3 = new double[,] { { 1, 2 }, { 3, 4 } };
double[,] B3 = new double[,] { { 5, 6 }, { 7, 8 } };
double[,] productMat = MachineLearningUtils.MatrixProduct(A3, B3);
Console.WriteLine("Produit matriciel A3 x B3 :");
for (int i = 0; i < productMat.GetLength(0); i++)
{
    for (int j = 0; j < productMat.GetLength(1); j++)
        Console.Write(productMat[i, j].ToString("F4") + "\t");
    Console.WriteLine();
}

//  Exemple d'utilisation pour avoir l'inverse d'une matrice
double[,] A4 = new double[,] { { 1, 2 }, { 3, 4 } };
double[,] A4_inv = MachineLearningUtils.Inverse2x2(A4);
Console.WriteLine("Inverse de A4 :");
for (int i = 0; i < A4_inv.GetLength(0); i++)
{
    for (int j = 0; j < A4_inv.GetLength(1); j++)
        Console.Write(A4_inv[i, j].ToString("F4") + "\t");
    Console.WriteLine();
}

//  Exemple d'utilisation plotHeatmap
double[,] heatmapData = new double[,]
{
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};

// MachineLearningUtils.PlotHeatmap(heatmapData, "heatmap.png");
MachineLearningUtils.PlotHeatmap(heatmapData, GetOutputPath("heatmap.png"));
Console.WriteLine("Heatmap saved as 'outputs/heatmap.png'.");

MachineLearningUtils.PlotHeatmapAvance(heatmapData, GetOutputPath("heatmap_avance.png"));
Console.WriteLine("Advanced heatmap saved as 'outputs/heatmap_avance.png'.");

//  exemple d'utikisation de Plot3DSurface
// MachineLearningUtils.Plot3DSurface(xs, ys, "surface.png");
// Construire une matrice Z (surface) à partir des vecteurs xs et ys
double[,] surfaceZ = new double[xs.Length, ys.Length];
for (int i = 0; i < xs.Length; i++)
{
    for (int j = 0; j < ys.Length; j++)
    {
        // Exemple : surface z = sin(x) * cos(y)
        surfaceZ[i, j] = Math.Sin(xs[i]) * Math.Cos(ys[j]);
    }
}
MachineLearningUtils.Plot3DSurface(xs, ys, surfaceZ);
Console.WriteLine("3D surface plot saved as 'surface.png'.");



// courbe de tendance d'une matrice 2D avec OxyPlot
static void PlotTrendLine(double[,] mat)
{
    int rows = mat.GetLength(0);
    int cols = mat.GetLength(1);

    // Calcul d'une droite de tendance simple en considérant x = colonne, y = valeur mat[i,j]
    double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
    int n = rows * cols;
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            double y = mat[i, j];
            sumX += j;
            sumY += y;
            sumXY += j * y;
            sumX2 += j * j;
        }
    }

    double denom = n * sumX2 - sumX * sumX;
    double slope = denom == 0 ? 0.0 : (n * sumXY - sumX * sumY) / denom;
    double intercept = n == 0 ? 0.0 : (sumY - slope * sumX) / n;

    Console.WriteLine($"Trend line: y = {slope:F4} * x + {intercept:F4}");
}

// Utilisation pour supprimer l'avertissement "declared but never used"
PlotTrendLine(heatmapData);


static void PlotMultipleCurves()
{
    int numPoints = 100;
    double[] x = new double[numPoints];
    double[] y = new double[numPoints];
    for (int i = 0; i < numPoints; i++)
    {
        x[i] = i * 0.1;
        y[i] = Math.Sin(x[i]);

    }
    var plotModel = new OxyPlot.PlotModel { Title = "Courbes de y et x^3" };
    var lineSeries1 = new OxyPlot.Series.LineSeries
    {
        Title = "y",
        Color = OxyPlot.OxyColors.Blue,
        StrokeThickness = 2
    };
    var lineSeries2 = new OxyPlot.Series.LineSeries
    {
        Title = "x^3",
        Color = OxyPlot.OxyColors.Red,
        StrokeThickness = 2
    };
    for (int i = 0; i < numPoints; i++)
    {
        lineSeries1.Points.Add(new OxyPlot.DataPoint(x[i], y[i]));
        lineSeries2.Points.Add(new OxyPlot.DataPoint(x[i], Math.Pow(x[i], 3)));
    }
    plotModel.Series.Add(lineSeries1);
    plotModel.Series.Add(lineSeries2);
    plotModel.Axes.Add(new OxyPlot.Axes.LinearAxis { Position = OxyPlot.Axes.AxisPosition.Bottom, Title = "x" });
    plotModel.Axes.Add(new OxyPlot.Axes.LinearAxis { Position = OxyPlot.Axes.AxisPosition.Left, Title = "y" });
    // Propriétés LegendPlacement, LegendPosition, LegendBorderThickness, LegendBackground supprimées (non supportées en OxyPlot core)
    // Bloc Windows Forms supprimé pour compatibilité .NET 8.0

    // Enregistrer la figure sous forme d'image
    // Skipping SkiaSharp exporter because the OxyPlot.SkiaSharp package is not referenced.
    // To enable PNG export, add the OxyPlot.SkiaSharp (or OxyPlot.ImageSharp) NuGet package and restore packages,
    // then restore this exporter line or use the corresponding exporter type.
    Console.WriteLine("PNG export skipped (OxyPlot.SkiaSharp not referenced).");

    // pngExporter.Export(plotModel, "courbes.png");

}
PlotMultipleCurves();


double[,] matrixlLocal = new double[2, 3];

// double[,] mat2D = Linspace2D2(0, 10, 2, 3);
// Convert the existing int[,] mat2D to a double[,] before using PrintMatrix3
double[,] mat2D_double = new double[mat2D.GetLength(0), mat2D.GetLength(1)];
for (int _i = 0; _i < mat2D.GetLength(0); _i++)
{
    for (int _j = 0; _j < mat2D.GetLength(1); _j++)
    {
        mat2D_double[_i, _j] = mat2D[_i, _j];
    }
}

mat2D_double[0, 0] = 42; // Just to modify the matrix and show it in the printout


MachineLearningUtils.PrintMatrix3(mat2D_double);


// Convertir double[,] en Complex[,]
// Complex[,] complexMat = new Complex[4, 4];
// for (int i = 0; i < 4; i++)
// for (int j = 0; j < 4; j++)
// complexMat[i, j] = new Complex(mat[i, j], 0);
// var matrix = Matrix<Complex>.Build.DenseOfArray(complexMat);
// var evd = matrix.Evd();
// Complex[] eigenvalues = evd.EigenValues.ToArray();
// Complex[,] eigenvectors = evd.EigenVectors.ToArray();
// return (eigenvalues, eigenvectors);
// throw new NotImplementedException("EigenDecomposition4x4 n'est pas disponible sans Complex/Matrix support.");
// }

double[,] A4x4 = new double[,]
{
{ 1, 2, 3, 4 },
{ 5, 6, 7, 8 },
{ 9, 10, 11, 12 },
{ 13, 14, 15, 16 }
};

var (vals, vecs) = EigenDecomposition4x4(A4x4);

Console.WriteLine("Valeurs propres :");
foreach (var v4x4 in vals)
    Console.WriteLine(v4x4);

Console.WriteLine("\nVecteurs propres :");
for (int i = 0; i < 4; i++)
{
    for (int j = 0; j < 4; j++)
        Console.Write(vecs[i, j] + "\t");
    Console.WriteLine();
}

Mat pic = new Mat();

// Image file doesn't exist - skipping optional image loading
// pic = CvInvoke.Imread("./../../../logs/3759927.jpg", Emgu.CV.CvEnum.ImreadModes.Color);






















































// var machineLearning = new MachineLearning();
// foreach (var item in machineLearning.AfficherInventaire())
// {
//     Console.WriteLine($"{item.Key} : {item.Value}");
// }








Console.WriteLine("Fin du programme.");












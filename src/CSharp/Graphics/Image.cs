using System;
using System.Collections.Generic;
using System.Drawing;
namespace MachineLearningApp
{
    public static class ImageSharpUtils
    {


        public static void InspectImage()
        {
            if (!OperatingSystem.IsWindows())
            {
                Console.WriteLine("Image inspection requires Windows (System.Drawing) and is not supported on this platform.");
                return;
            }

            // Charger une image en tant que matrice
            using (Bitmap image1 = new Bitmap("image.jpg"))
            {
                Console.WriteLine($"Dimensions de l'image: {image1.Width}x{image1.Height}");
                Console.WriteLine($"Type de pixel: {image1.PixelFormat}");
                Console.WriteLine("Premiers pixels (R, G, B):");
                Console.WriteLine("Type: " + image1.GetType());
                Color pixel1 = image1.GetPixel(0, 0); // pixel en haut à gauche
                Console.WriteLine($"Pixel (0,0) - R: {pixel1.R}, G: {pixel1.G}, B: {pixel1.B}");
            }

            // Parcourir tous les pixels
            // Bloc Windows Forms supprimé pour compatibilité .NET 8.0

            // Charger l'image
            using (Bitmap face1 = new Bitmap("chemin_vers_image.jpg")) // remplace par ton chemin
            {
                int height1 = face1.Height;
                int width1 = face1.Width;

                // Convertir en niveaux de gris dans un tableau 2D
                byte[,] grayFace1 = new byte[height1, width1];
                for (int y = 0; y < height1; y++)
                {
                    for (int x = 0; x < width1; x++)
                    {
                        Color pixel2 = face1.GetPixel(x, y);
                        grayFace1[y, x] = (byte)(0.299 * pixel2.R + 0.587 * pixel2.G + 0.114 * pixel2.B);
                    }
                }

                // Dimensions et type
                Console.WriteLine("Type : " + grayFace1.GetType()); // type tableau 2D
                Console.WriteLine("Dimensions : " + grayFace1.GetLength(0) + " x " + grayFace1.GetLength(1));

                // Exemple : pixel en haut à gauche
                Console.WriteLine($"Pixel[0,0] = {grayFace1[0, 0]}");
            }
        }

        static void ZoomFaceExample(byte[,] grayFace1)
        {
        int startRow1 = 192, endRow1 = 576;
        int startCol1 = 256, endCol1 = 768;

        int zoomHeight1 = endRow1 - startRow1;
        int zoomWidth1 = endCol1 - startCol1;

        byte[,] faceZoom1 = new byte[zoomHeight1, zoomWidth1];

        for (int i5 = 0; i5 < zoomHeight1; i5++)
        {
        for (int j5 = 0; j5 < zoomWidth1; j5++)
        {
        faceZoom1[i5, j5] = grayFace1[startRow1 + i5, startCol1 + j5];
        }
        }

        // Affichage console (juste pour vérifier)
        Console.WriteLine($"faceZoom dimensions: {faceZoom1.GetLength(0)} x {faceZoom1.GetLength(1)}");
        }


    }
}
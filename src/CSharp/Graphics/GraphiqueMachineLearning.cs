using System;
using System.Collections.Generic;
using System.IO;
using OxyPlot;
using OxyPlot.Annotations;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot.SkiaSharp;

namespace MachineLearningApp
{
    public static class GraphiqueMachineLearning
    {
        public static void CreerGraphiqueEntrainement(string outputPath = "graphique_ml_csharp.png")
        {
            var model = new PlotModel
            {
                Title = "Machine Learning - Courbe d'entraînement",
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White
            };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Époque",
                Minimum = 1,
                Maximum = 30
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Score",
                Minimum = 0,
                Maximum = 1.05
            });

            var lossSeries = new LineSeries
            {
                Title = "Loss (entraînement)",
                Color = OxyColors.IndianRed,
                StrokeThickness = 2
            };

            var accuracySeries = new LineSeries
            {
                Title = "Accuracy (validation)",
                Color = OxyColors.SeaGreen,
                StrokeThickness = 2
            };

            for (int epoch = 1; epoch <= 30; epoch++)
            {
                double loss = 0.85 * Math.Exp(-epoch / 11.0) + 0.06;
                double accuracy = 0.52 + 0.46 * (1.0 - Math.Exp(-epoch / 9.0));

                lossSeries.Points.Add(new DataPoint(epoch, loss));
                accuracySeries.Points.Add(new DataPoint(epoch, accuracy));
            }

            model.Series.Add(lossSeries);
            model.Series.Add(accuracySeries);

            string fullPath = Path.GetFullPath(outputPath);
            string? folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            using var stream = File.Create(fullPath);
            PngExporter.Export(model, stream, 1100, 650);
        }

        public static void CreerNuageDePoints(string outputPath = "graphique_nuage_de_points.png", int pointsParGroupe = 350)
        {
            var model = new PlotModel
            {
                Title = "Machine Learning - Nuage de points",
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White
            };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Feature X"
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Feature Y"
            });

            var random = new Random(42);
            var groupes = new[]
            {
                (cx: -2.5, cy: 2.0, color: OxyColors.SteelBlue, title: "Groupe A"),
                (cx: 2.0, cy: 1.8, color: OxyColors.IndianRed, title: "Groupe B"),
                (cx: 0.2, cy: -2.4, color: OxyColors.SeaGreen, title: "Groupe C")
            };

            foreach (var groupe in groupes)
            {
                var series = new ScatterSeries
                {
                    Title = groupe.title,
                    MarkerType = MarkerType.Circle,
                    MarkerSize = 2.2,
                    MarkerFill = groupe.color,
                    MarkerStroke = groupe.color,
                    MarkerStrokeThickness = 0.4
                };

                for (int index = 0; index < pointsParGroupe; index++)
                {
                    double x = groupe.cx + (random.NextDouble() - 0.5) * 2.6;
                    double y = groupe.cy + (random.NextDouble() - 0.5) * 2.6;
                    series.Points.Add(new ScatterPoint(x, y));
                }

                model.Series.Add(series);
            }

            string fullPath = Path.GetFullPath(outputPath);
            string? folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            using var stream = File.Create(fullPath);
            PngExporter.Export(model, stream, 1100, 650);
        }

        public static void CreerNuageDePointsKMeans(string outputPath = "graphique_kmeans_frontiere.png", int nombrePoints = 1800, int k = 3)
        {
            if (k < 2)
            {
                k = 2;
            }

            var random = new Random(77);
            var centresCaches = new[]
            {
                (x: -2.6, y: 2.1),
                (x: 2.2, y: 1.6),
                (x: 0.1, y: -2.5)
            };

            var data = new List<double[]>();
            int pointsParCentre = Math.Max(1, nombrePoints / centresCaches.Length);
            foreach (var centre in centresCaches)
            {
                for (int index = 0; index < pointsParCentre; index++)
                {
                    double x = centre.x + (random.NextDouble() - 0.5) * 3.0;
                    double y = centre.y + (random.NextDouble() - 0.5) * 3.0;
                    data.Add(new[] { x, y });
                }
            }

            var (centroids, assignments) = KMeans(data.ToArray(), k, 80);

            double xMin = double.MaxValue;
            double xMax = double.MinValue;
            double yMin = double.MaxValue;
            double yMax = double.MinValue;
            foreach (var point in data)
            {
                if (point[0] < xMin) xMin = point[0];
                if (point[0] > xMax) xMax = point[0];
                if (point[1] < yMin) yMin = point[1];
                if (point[1] > yMax) yMax = point[1];
            }
            xMin -= 0.8;
            xMax += 0.8;
            yMin -= 0.8;
            yMax += 0.8;

            var model = new PlotModel
            {
                Title = "Machine Learning - K-Means + frontières",
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White
            };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Feature X",
                Minimum = xMin,
                Maximum = xMax
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Feature Y",
                Minimum = yMin,
                Maximum = yMax
            });

            var palette = new[]
            {
                OxyColors.SteelBlue,
                OxyColors.IndianRed,
                OxyColors.SeaGreen,
                OxyColors.DarkViolet,
                OxyColors.DarkOrange
            };

            var seriesParCluster = new ScatterSeries[k];
            for (int cluster = 0; cluster < k; cluster++)
            {
                var color = palette[cluster % palette.Length];
                seriesParCluster[cluster] = new ScatterSeries
                {
                    Title = $"Cluster {cluster + 1}",
                    MarkerType = MarkerType.Circle,
                    MarkerSize = 2.0,
                    MarkerFill = color,
                    MarkerStroke = color,
                    MarkerStrokeThickness = 0.3
                };
                model.Series.Add(seriesParCluster[cluster]);
            }

            for (int index = 0; index < data.Count; index++)
            {
                int cluster = assignments[index];
                seriesParCluster[cluster].Points.Add(new ScatterPoint(data[index][0], data[index][1]));
            }

            var centroidSeries = new ScatterSeries
            {
                Title = "Centroïdes K-Means",
                MarkerType = MarkerType.Diamond,
                MarkerSize = 6,
                MarkerFill = OxyColors.Gold,
                MarkerStroke = OxyColors.Black,
                MarkerStrokeThickness = 1.2
            };
            foreach (var centroid in centroids)
            {
                centroidSeries.Points.Add(new ScatterPoint(centroid[0], centroid[1]));
            }
            model.Series.Add(centroidSeries);

            bool boundaryTitleUsed = false;
            for (int i = 0; i < centroids.Length; i++)
            {
                for (int j = i + 1; j < centroids.Length; j++)
                {
                    var segment = GetBisectorSegment(centroids[i], centroids[j], xMin, xMax, yMin, yMax);
                    if (segment is null)
                    {
                        continue;
                    }

                    var line = new LineSeries
                    {
                        Title = boundaryTitleUsed ? string.Empty : "Frontières de décision",
                        Color = OxyColors.Black,
                        StrokeThickness = 1.4,
                        LineStyle = LineStyle.Dash
                    };
                    line.Points.Add(segment.Value.p1);
                    line.Points.Add(segment.Value.p2);
                    model.Series.Add(line);
                    boundaryTitleUsed = true;
                }
            }

            string fullPath = Path.GetFullPath(outputPath);
            string? folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            using var stream = File.Create(fullPath);
            PngExporter.Export(model, stream, 1200, 750);
        }

        public static void CreerGraphiqueVentesRegression(string outputPath = "graphique_ventes_regression.png", int nombrePoints = 220)
        {
            var random = new Random(2026);
            var points = new List<DataPoint>(nombrePoints);

            for (int i = 0; i < nombrePoints; i++)
            {
                double x = 10 + i * (290.0 / Math.Max(1, nombrePoints - 1));
                double signal = 4.5 + 0.045 * x + 0.00007 * x * x;
                double noise = (random.NextDouble() - 0.5) * 8.5;
                double y = Math.Max(0.3, signal + noise);
                points.Add(new DataPoint(x, y));
            }

            var (aLinear, bLinear) = FitLinear(points);
            var (a0, a1, a2) = FitQuadratic(points);

            var model = new PlotModel
            {
                Title = "ventes = a * t + b",
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White
            };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "temps",
                Minimum = 0,
                Maximum = 310,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                MinorGridlineColor = OxyColor.FromRgb(240, 240, 240)
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "ventes",
                Minimum = 0,
                Maximum = 30,
                MajorGridlineStyle = LineStyle.Solid,
                MinorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                MinorGridlineColor = OxyColor.FromRgb(240, 240, 240)
            });

            var scatter = new ScatterSeries
            {
                MarkerType = MarkerType.Circle,
                MarkerFill = OxyColor.FromRgb(36, 137, 203),
                MarkerStroke = OxyColor.FromRgb(36, 137, 203),
                MarkerSize = 2.1,
                MarkerStrokeThickness = 0.4,
                Title = "Observations"
            };
            foreach (var point in points)
            {
                scatter.Points.Add(new ScatterPoint(point.X, point.Y));
            }
            model.Series.Add(scatter);

            var lineaire = new LineSeries
            {
                Color = OxyColor.FromRgb(30, 76, 140),
                StrokeThickness = 2.2,
                Title = "Régression linéaire"
            };

            var quadratique = new LineSeries
            {
                Color = OxyColor.FromRgb(0, 188, 212),
                StrokeThickness = 2.2,
                LineStyle = LineStyle.Dash,
                Title = "Régression quadratique"
            };

            for (double x = 0; x <= 310; x += 1.0)
            {
                double yLinear = aLinear * x + bLinear;
                double yQuadratic = a0 + a1 * x + a2 * x * x;
                lineaire.Points.Add(new DataPoint(x, yLinear));
                quadratique.Points.Add(new DataPoint(x, yQuadratic));
            }

            model.Series.Add(lineaire);
            model.Series.Add(quadratique);

            model.Annotations.Add(new EllipseAnnotation
            {
                X = 35,
                Y = 5,
                Width = 70,
                Height = 10,
                Stroke = OxyColors.Red,
                StrokeThickness = 2,
                Fill = OxyColors.Undefined
            });

            model.Annotations.Add(new TextAnnotation
            {
                Text = "Plutôt quadratique",
                TextColor = OxyColors.Red,
                Stroke = OxyColors.Undefined,
                TextPosition = new DataPoint(115, 6)
            });

            string fullPath = Path.GetFullPath(outputPath);
            string? folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            using var stream = File.Create(fullPath);
            PngExporter.Export(model, stream, 900, 620);
        }

        private static (double[][] centroids, int[] assignments) KMeans(double[][] data, int k, int maxIterations)
        {
            int n = data.Length;
            int dimensions = data[0].Length;

            var centroids = new double[k][];
            for (int cluster = 0; cluster < k; cluster++)
            {
                int seedIndex = cluster * n / k;
                centroids[cluster] = (double[])data[seedIndex].Clone();
            }

            var assignments = new int[n];
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                bool changed = false;

                for (int index = 0; index < n; index++)
                {
                    int bestCluster = 0;
                    double bestDistance = DistanceSquared(data[index], centroids[0]);
                    for (int cluster = 1; cluster < k; cluster++)
                    {
                        double distance = DistanceSquared(data[index], centroids[cluster]);
                        if (distance < bestDistance)
                        {
                            bestDistance = distance;
                            bestCluster = cluster;
                        }
                    }

                    if (assignments[index] != bestCluster)
                    {
                        assignments[index] = bestCluster;
                        changed = true;
                    }
                }

                var sums = new double[k][];
                var counts = new int[k];
                for (int cluster = 0; cluster < k; cluster++)
                {
                    sums[cluster] = new double[dimensions];
                }

                for (int index = 0; index < n; index++)
                {
                    int cluster = assignments[index];
                    counts[cluster]++;
                    for (int dim = 0; dim < dimensions; dim++)
                    {
                        sums[cluster][dim] += data[index][dim];
                    }
                }

                for (int cluster = 0; cluster < k; cluster++)
                {
                    if (counts[cluster] == 0)
                    {
                        continue;
                    }

                    for (int dim = 0; dim < dimensions; dim++)
                    {
                        centroids[cluster][dim] = sums[cluster][dim] / counts[cluster];
                    }
                }

                if (!changed)
                {
                    break;
                }
            }

            return (centroids, assignments);
        }

        private static double DistanceSquared(double[] a, double[] b)
        {
            double dx = a[0] - b[0];
            double dy = a[1] - b[1];
            return dx * dx + dy * dy;
        }

        private static (DataPoint p1, DataPoint p2)? GetBisectorSegment(double[] c1, double[] c2, double xMin, double xMax, double yMin, double yMax)
        {
            const double eps = 1e-9;
            double a = c2[0] - c1[0];
            double b = c2[1] - c1[1];
            double rhs = (c2[0] * c2[0] + c2[1] * c2[1] - c1[0] * c1[0] - c1[1] * c1[1]) / 2.0;

            var intersections = new List<DataPoint>();

            void AddUnique(double x, double y)
            {
                foreach (var p in intersections)
                {
                    if (Math.Abs(p.X - x) < 1e-6 && Math.Abs(p.Y - y) < 1e-6)
                    {
                        return;
                    }
                }
                intersections.Add(new DataPoint(x, y));
            }

            if (Math.Abs(b) > eps)
            {
                double yAtXMin = (rhs - a * xMin) / b;
                if (yAtXMin >= yMin && yAtXMin <= yMax) AddUnique(xMin, yAtXMin);

                double yAtXMax = (rhs - a * xMax) / b;
                if (yAtXMax >= yMin && yAtXMax <= yMax) AddUnique(xMax, yAtXMax);
            }

            if (Math.Abs(a) > eps)
            {
                double xAtYMin = (rhs - b * yMin) / a;
                if (xAtYMin >= xMin && xAtYMin <= xMax) AddUnique(xAtYMin, yMin);

                double xAtYMax = (rhs - b * yMax) / a;
                if (xAtYMax >= xMin && xAtYMax <= xMax) AddUnique(xAtYMax, yMax);
            }

            if (intersections.Count < 2)
            {
                return null;
            }

            double bestDist = -1;
            DataPoint p1 = intersections[0];
            DataPoint p2 = intersections[1];

            for (int i = 0; i < intersections.Count; i++)
            {
                for (int j = i + 1; j < intersections.Count; j++)
                {
                    double dx = intersections[i].X - intersections[j].X;
                    double dy = intersections[i].Y - intersections[j].Y;
                    double dist = dx * dx + dy * dy;
                    if (dist > bestDist)
                    {
                        bestDist = dist;
                        p1 = intersections[i];
                        p2 = intersections[j];
                    }
                }
            }

            return (p1, p2);
        }

        private static (double a, double b) FitLinear(List<DataPoint> points)
        {
            double sumX = 0;
            double sumY = 0;
            double sumXY = 0;
            double sumX2 = 0;
            int n = points.Count;

            foreach (var point in points)
            {
                sumX += point.X;
                sumY += point.Y;
                sumXY += point.X * point.Y;
                sumX2 += point.X * point.X;
            }

            double denom = n * sumX2 - sumX * sumX;
            if (Math.Abs(denom) < 1e-12)
            {
                return (0, 0);
            }

            double a = (n * sumXY - sumX * sumY) / denom;
            double b = (sumY - a * sumX) / n;
            return (a, b);
        }

        private static (double a0, double a1, double a2) FitQuadratic(List<DataPoint> points)
        {
            double s0 = points.Count;
            double s1 = 0;
            double s2 = 0;
            double s3 = 0;
            double s4 = 0;
            double t0 = 0;
            double t1 = 0;
            double t2 = 0;

            foreach (var point in points)
            {
                double x = point.X;
                double y = point.Y;
                double x2 = x * x;

                s1 += x;
                s2 += x2;
                s3 += x2 * x;
                s4 += x2 * x2;

                t0 += y;
                t1 += x * y;
                t2 += x2 * y;
            }

            var matrix = new double[3, 4]
            {
                { s0, s1, s2, t0 },
                { s1, s2, s3, t1 },
                { s2, s3, s4, t2 }
            };

            SolveGaussJordan3x3(matrix);
            return (matrix[0, 3], matrix[1, 3], matrix[2, 3]);
        }

        private static void SolveGaussJordan3x3(double[,] matrix)
        {
            for (int pivot = 0; pivot < 3; pivot++)
            {
                int best = pivot;
                for (int row = pivot + 1; row < 3; row++)
                {
                    if (Math.Abs(matrix[row, pivot]) > Math.Abs(matrix[best, pivot]))
                    {
                        best = row;
                    }
                }

                if (best != pivot)
                {
                    for (int col = pivot; col < 4; col++)
                    {
                        (matrix[pivot, col], matrix[best, col]) = (matrix[best, col], matrix[pivot, col]);
                    }
                }

                double pivotValue = matrix[pivot, pivot];
                if (Math.Abs(pivotValue) < 1e-12)
                {
                    continue;
                }

                for (int col = pivot; col < 4; col++)
                {
                    matrix[pivot, col] /= pivotValue;
                }

                for (int row = 0; row < 3; row++)
                {
                    if (row == pivot)
                    {
                        continue;
                    }

                    double factor = matrix[row, pivot];
                    if (Math.Abs(factor) < 1e-12)
                    {
                        continue;
                    }

                    for (int col = pivot; col < 4; col++)
                    {
                        matrix[row, col] -= factor * matrix[pivot, col];
                    }
                }
            }
        }

        public static void CreerGraphiqueLogLog(string outputPath = "graphique_loglog_detection.png")
        {
            int width = 1400;
            int height = 900;
            var bitmap = new System.Drawing.Bitmap(width, height);

            using (var g = System.Drawing.Graphics.FromImage(bitmap))
            {
                g.Clear(System.Drawing.Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                int plotX = 60;
                int plotY = 40;
                int plotWidth = 900;
                int plotHeight = 700;

                // Draw axes
                var axisPen = new System.Drawing.Pen(System.Drawing.Color.Black, 2);
                g.DrawLine(axisPen, plotX, plotY + plotHeight, plotX + plotWidth, plotY + plotHeight); // X-axis
                g.DrawLine(axisPen, plotX, plotY, plotX, plotY + plotHeight); // Y-axis

                // Helper function to convert data to pixel coordinates
                System.Func<double, double, System.Drawing.PointF> DataToPixel = (x, y) =>
                {
                    double logX = Math.Log10(x);
                    double logY = Math.Log10(y);
                    float px = plotX + (float)((logX + 1) / 4 * plotWidth);
                    float py = plotY + plotHeight - (float)((logY + 1) / 8 * plotHeight);
                    return new System.Drawing.PointF(px, py);
                };

                // Draw grid
                var gridPen = new System.Drawing.Pen(System.Drawing.Color.LightGray, 1);
                var axisFont = new System.Drawing.Font("Arial", 9);
                var labelFont = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
                var methodFont = new System.Drawing.Font("Arial", 8);

                // X-axis ticks and labels
                for (int i = 0; i <= 40; i += 10)
                {
                    double x = Math.Pow(10, -1 + i / 10.0);
                    var pt = DataToPixel(x, 1);
                    g.DrawLine(gridPen, pt.X, pt.Y - 5, pt.X, pt.Y + 5);
                    string label = $"{x:F1}";
                    g.DrawString(label, axisFont, System.Drawing.Brushes.Black, (float)(pt.X - 15), (float)(pt.Y + 10));
                }

                // Y-axis ticks and labels
                for (int i = 0; i <= 80; i += 10)
                {
                    double y = Math.Pow(10, -1 + i / 10.0);
                    var pt = DataToPixel(1, y);
                    g.DrawLine(gridPen, pt.X - 5, pt.Y, pt.X + 5, pt.Y);
                    string label = $"10^{i / 10 - 1}";
                    g.DrawString(label, axisFont, System.Drawing.Brushes.Black, (float)(pt.X - 35), (float)(pt.Y - 5));
                }

                // Axis labels
                g.DrawString("Durée d'analyse (h)", labelFont, System.Drawing.Brushes.Black, (float)(plotX + plotWidth / 2 - 80), (float)(plotY + plotHeight + 50));
                g.TranslateTransform(15, plotY + plotHeight / 2 + 80);
                g.RotateTransform(-90);
                g.DrawString("Limite de détection (CFU/mL)", labelFont, System.Drawing.Brushes.Black, 0, 0);
                g.ResetTransform();

                // Define detection methods - enhanced with shapes
                var methodsData = new Dictionary<string, (double x, double y, string category, char marker)>
                {
                    { "Ampérométrie", (2, 500, "Electrochemical", '■') },
                    { "Conductimétrie", (5, 100, "Electrochemical", '●') },
                    { "Impédimétrie", (8, 1000, "Electrochemical", '▲') },
                    { "Potentiométrie", (12, 500, "Electrochemical", '▼') },

                    { "Magnétoélastique", (2.5, 200, "Mechanical", '●') },
                    { "QCM", (4, 100, "Mechanical", '■') },
                    { "SH-SAW", (6, 150, "Mechanical", '▲') },

                    { "LW", (6, 2000, "Optical", '▼') },
                    { "Bio-Chemi-luminescence", (7, 500, "Optical", '●') },
                    { "SPR", (10, 1000, "Optical", '■') },

                    { "ELISA", (2, 0.5, "Immunological", '▲') },
                    { "LFIA", (1.5, 1, "Immunological", '●') },

                    { "LAMP", (0.5, 0.1, "PCR", '■') },
                    { "PCR multiplex", (1, 0.05, "PCR", '▼') },
                    { "NASBA", (1.5, 0.08, "PCR", '●') },
                    { "PCR-électrophérèse", (2, 0.1, "PCR", '▲') },
                    { "PCR temps réel", (2, 0.02, "PCR", '●') },

                    { "Culture", (50, 1, "Culture", '■') },
                    { "Culture enrichie", (60, 0.5, "Culture", '●') }
                };

                // Draw ellipse regions with hatching
                var ellipses = new (string, System.Drawing.Color, double[])[]
                {
                    ("Electrochemical", System.Drawing.Color.FromArgb(100, 0, 0, 255), new[] { 1.5, 0.01, 15.0, 2000.0 }),
                    ("Mechanical", System.Drawing.Color.FromArgb(100, 255, 0, 0), new[] { 2.0, 50.0, 8.0, 300.0 }),
                    ("Optical", System.Drawing.Color.FromArgb(100, 0, 0, 0), new[] { 5.0, 200.0, 12.0, 3000.0 }),
                    ("Immunological", System.Drawing.Color.FromArgb(100, 128, 0, 128), new[] { 0.8, 0.2, 3.0, 50.0 }),
                    ("PCR", System.Drawing.Color.FromArgb(100, 0, 128, 0), new[] { 0.3, 0.01, 3.0, 500.0 }),
                    ("Culture", System.Drawing.Color.FromArgb(100, 255, 128, 0), new[] { 40.0, 0.3, 80.0, 5.0 })
                };

                foreach (var (category, color, bounds) in ellipses)
                {
                    var pt1 = DataToPixel(bounds[0], bounds[2]);
                    var pt2 = DataToPixel(bounds[1], bounds[3]);

                    float ellipseX = Math.Min(pt1.X, pt2.X) - 30;
                    float ellipseY = Math.Min(pt1.Y, pt2.Y) - 30;
                    float ellipseW = Math.Abs(pt2.X - pt1.X) + 60;
                    float ellipseH = Math.Abs(pt1.Y - pt2.Y) + 60;

                    using (var brush = new System.Drawing.SolidBrush(color))
                    using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        path.AddEllipse(ellipseX, ellipseY, ellipseW, ellipseH);
                        g.FillPath(brush, path);

                        // Add hatching
                        using (var hatchBrush = new System.Drawing.Drawing2D.HatchBrush(
                            System.Drawing.Drawing2D.HatchStyle.ForwardDiagonal,
                            System.Drawing.Color.DarkGray,
                            color))
                        {
                            g.FillPath(hatchBrush, path);
                        }
                    }

                    // Draw ellipse border
                    using (var pen = new System.Drawing.Pen(color, 2))
                    {
                        g.DrawEllipse(pen, ellipseX, ellipseY, ellipseW, ellipseH);
                    }
                }

                // Draw state of the art line (pink diagonal)
                var lineStart = DataToPixel(0.1, 100000);
                var lineEnd = DataToPixel(100, 1);
                using (var pinkPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, 105, 180), 2.5f))
                {
                    pinkPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
                    g.DrawLine(pinkPen, lineStart, lineEnd);
                }
                var textPos1 = new System.Drawing.PointF(lineEnd.X - 120, lineEnd.Y + 20);
                g.DrawString("État de l'art actuel", new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Italic),
                    System.Drawing.Brushes.HotPink, textPos1);

                // Define colors for categories
                var categoryColors = new Dictionary<string, System.Drawing.Color>
                {
                    { "Electrochemical", System.Drawing.Color.Blue },
                    { "Mechanical", System.Drawing.Color.Red },
                    { "Optical", System.Drawing.Color.Black },
                    { "Immunological", System.Drawing.Color.Purple },
                    { "PCR", System.Drawing.Color.Green },
                    { "Culture", System.Drawing.Color.Orange }
                };

                // Draw data points
                foreach (var method in methodsData)
                {
                    var pt = DataToPixel(method.Value.x, method.Value.y);
                    var color = categoryColors[method.Value.category];

                    using (var brush = new System.Drawing.SolidBrush(color))
                    using (var pen = new System.Drawing.Pen(color, 1.5f))
                    {
                        g.DrawEllipse(pen, (float)(pt.X - 4), (float)(pt.Y - 4), 8, 8);
                        g.FillEllipse(brush, (float)(pt.X - 3), (float)(pt.Y - 3), 6, 6);
                    }
                }

                // Draw legend
                int legendX = plotX + plotWidth + 50;
                int legendY = plotY + 20;
                var legendTitleFont = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);

                g.DrawString("Méthodes de détection", legendTitleFont, System.Drawing.Brushes.Black, (float)legendX, (float)legendY);
                legendY += 25;

                var uniqueMethods = new[] { "Ampérométrie", "Conductimétrie", "Impédimétrie", "Potentiométrie",
                    "Magnétoélastique", "QCM", "SH-SAW", "LW", "Bio-Chemi-luminescence", "SPR",
                    "ELISA", "LFIA", "LAMP", "PCR multiplex", "NASBA", "PCR-électrophérèse", "PCR temps réel",
                    "Culture", "Culture enrichie" };

                foreach (var method in uniqueMethods)
                {
                    var methodInfo = methodsData[method];
                    var color = categoryColors[methodInfo.category];

                    using (var brush = new System.Drawing.SolidBrush(color))
                    {
                        g.FillEllipse(brush, legendX, legendY - 3, 6, 6);
                    }
                    g.DrawString(method, methodFont, System.Drawing.Brushes.Black, (float)(legendX + 15), (float)(legendY - 5));
                    legendY += 18;
                }

                // Title
                g.DrawString("Méthodes de Détection - Analyse Comparative",
                    new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                    System.Drawing.Brushes.Black, (float)(plotX + 200), (float)(plotY - 30));
            }

            bitmap.Save(outputPath);
            bitmap.Dispose();
            Console.WriteLine($"Graphique log-log amélioré généré : {outputPath}");
        }

        public static void CreerGraphiqueRadar(string outputPath = "graphique_radar.png")
        {
            int width = 1200;
            int height = 1000;
            var bitmap = new System.Drawing.Bitmap(width, height);
            using (var g = System.Drawing.Graphics.FromImage(bitmap))
            {
                g.Clear(System.Drawing.Color.White);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int centerX = width / 2;
                int centerY = height / 2;
                int maxRadius = 250;
                int numAxes = 11;

                // Define axes
                string[] axes = {
                    "Data Pipelines", "ML Ops", "Model Deployment", "Stats & ML",
                    "Inference", "Experimentation", "Metrics & Reporting",
                    "Business Insights", "Data Visualization", "Storytelling", "Data Tools", "Databases"
                };
                numAxes = axes.Length;

                // Define roles and their values
                var roles = new Dictionary<string, double[]>
                {
                    { "Data Engineers", new[] { 9.0, 6.0, 5.0, 4.0, 3.0, 4.0, 5.0, 4.0, 5.0, 4.0, 9.0, 9.0 } },
                    { "Data Analysts", new[] { 5.0, 3.0, 2.0, 7.0, 3.0, 7.0, 9.0, 9.0, 8.0, 8.0, 6.0, 5.0 } },
                    { "Data Scientists", new[] { 4.0, 4.0, 4.0, 9.0, 7.0, 8.0, 6.0, 6.0, 5.0, 5.0, 5.0, 4.0 } },
                    { "ML Engineers", new[] { 6.0, 9.0, 9.0, 8.0, 8.0, 7.0, 7.0, 5.0, 4.0, 4.0, 7.0, 6.0 } }
                };

                // Colors for each role
                var colors = new Dictionary<string, System.Drawing.Color>
                {
                    { "Data Engineers", System.Drawing.Color.FromArgb(34, 139, 34) },
                    { "Data Analysts", System.Drawing.Color.FromArgb(220, 20, 60) },
                    { "Data Scientists", System.Drawing.Color.FromArgb(65, 105, 225) },
                    { "ML Engineers", System.Drawing.Color.FromArgb(255, 165, 0) }
                };

                // Draw concentric circles and grid
                var gridPen = new System.Drawing.Pen(System.Drawing.Color.LightGray, 1);
                var axisFont = new System.Drawing.Font("Arial", 9);
                var titleFont = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);

                for (int i = 1; i <= 5; i++)
                {
                    int radius = (maxRadius * i) / 5;
                    g.DrawEllipse(gridPen, centerX - radius, centerY - radius, radius * 2, radius * 2);
                }

                // Draw axes and labels
                var axisPen = new System.Drawing.Pen(System.Drawing.Color.DarkGray, 1);
                double angleStep = (2 * Math.PI) / numAxes;

                var axisPositions = new List<(double x, double y, double angle)>();

                for (int i = 0; i < numAxes; i++)
                {
                    double angle = i * angleStep - Math.PI / 2;
                    double x = centerX + maxRadius * Math.Cos(angle);
                    double y = centerY + maxRadius * Math.Sin(angle);
                    axisPositions.Add((x, y, angle));

                    g.DrawLine(axisPen, centerX, centerY, (float)x, (float)y);

                    // Draw axis label
                    double labelDist = maxRadius + 40;
                    double labelX = centerX + labelDist * Math.Cos(angle);
                    double labelY = centerY + labelDist * Math.Sin(angle);

                    var stringFormat = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center, LineAlignment = System.Drawing.StringAlignment.Center };
                    g.DrawString(axes[i], axisFont, System.Drawing.Brushes.Black, (float)labelX, (float)labelY, stringFormat);
                }

                // Draw data for each role
                int roleIndex = 0;
                foreach (var role in roles)
                {
                    var pen = new System.Drawing.Pen(colors[role.Key], 2);
                    var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(100, colors[role.Key].R, colors[role.Key].G, colors[role.Key].B));

                    var points = new List<System.Drawing.PointF>();

                    for (int i = 0; i < numAxes; i++)
                    {
                        double value = role.Value[i];
                        double normalizedValue = value / 10.0;
                        double angle = i * angleStep - Math.PI / 2;
                        double radius = maxRadius * normalizedValue;

                        float px = (float)(centerX + radius * Math.Cos(angle));
                        float py = (float)(centerY + radius * Math.Sin(angle));
                        points.Add(new System.Drawing.PointF(px, py));
                    }

                    // Close the polygon
                    if (points.Count > 0)
                    {
                        points.Add(points[0]);
                    }

                    // Draw filled polygon
                    if (points.Count > 2)
                    {
                        g.FillPolygon(brush, points.ToArray());
                    }

                    // Draw outline
                    if (points.Count > 1)
                    {
                        g.DrawLines(pen, points.ToArray());
                    }

                    // Draw data points
                    var pointBrush = new System.Drawing.SolidBrush(colors[role.Key]);
                    for (int i = 0; i < numAxes; i++)
                    {
                        if (i < points.Count - 1)
                        {
                            var p = points[i];
                            g.FillEllipse(pointBrush, p.X - 4, p.Y - 4, 8, 8);
                        }
                    }

                    roleIndex++;
                }

                // Draw title
                g.DrawString("Data Pipelines - Compétences par Rôle", titleFont, System.Drawing.Brushes.Black, (float)(width / 2), 30f, new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center });

                // Draw legend
                int legendX = 50;
                int legendY = height - 120;
                var legendFont = new System.Drawing.Font("Arial", 10);

                int col = 0;
                foreach (var role in roles)
                {
                    var legendBrush = new System.Drawing.SolidBrush(colors[role.Key]);
                    g.FillEllipse(legendBrush, legendX + col * 250, legendY, 12, 12);
                    g.DrawString(role.Key, legendFont, System.Drawing.Brushes.Black, (float)(legendX + col * 250 + 20), (float)(legendY - 2));
                    col++;
                }
            }

            bitmap.Save(outputPath);
            bitmap.Dispose();
            Console.WriteLine($"Graphique radar généré : {outputPath}");
        }

        public static void CreerGraphiqueFonctionCout3D(string outputPath = "graphique_fonction_cout_3d.html")
        {
            // Créer un graphique 3D interactive en HTML avec Plotly
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset='UTF-8'>");
            sb.AppendLine("    <title>Fonction Coût 3D</title>");
            sb.AppendLine("    <script src='https://cdn.plot.ly/plotly-latest.min.js'></script>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("    <div id='graph3d' style='width: 100%; height: 800px;'></div>");
            sb.AppendLine("    <script>");

            // Générer les données pour la surface 3D
            int resolution = 100;
            sb.AppendLine("        var x = [];");
            sb.AppendLine("        var y = [];");
            sb.AppendLine("        var z = [];");

            sb.AppendLine("        for (var i = 0; i < " + resolution + "; i++) {");
            sb.AppendLine("            var zRow = [];");
            sb.AppendLine("            for (var j = 0; j < " + resolution + "; j++) {");
            sb.AppendLine("                var xVal = i / " + (resolution - 1).ToString() + ";");
            sb.AppendLine("                var yVal = j / " + (resolution - 1).ToString() + ";");
            sb.AppendLine("                if (i === 0) y.push(yVal);");
            sb.AppendLine("                // Fonction coût complexe");
            sb.AppendLine("                var zVal = Math.sin(5 * xVal) * Math.cos(5 * yVal) * 2 +");
            sb.AppendLine("                          Math.pow(xVal - 0.3, 2) * 8 +");
            sb.AppendLine("                          Math.pow(yVal - 0.5, 2) * 8 +");
            sb.AppendLine("                          Math.sin(3 * xVal + 2 * yVal) * 1.5 -");
            sb.AppendLine("                          Math.exp(-((Math.pow(xVal - 0.7, 2) + Math.pow(yVal - 0.3, 2)) / 0.05)) * 4;");
            sb.AppendLine("                zRow.push(zVal);");
            sb.AppendLine("            }");
            sb.AppendLine("            x.push(i / " + (resolution - 1).ToString() + ");");
            sb.AppendLine("            z.push(zRow);");
            sb.AppendLine("        }");

            sb.AppendLine("        var data = [{");
            sb.AppendLine("            type: 'surface',");
            sb.AppendLine("            x: x,");
            sb.AppendLine("            y: y,");
            sb.AppendLine("            z: z,");
            sb.AppendLine("            colorscale: 'Jet',");
            sb.AppendLine("            contours: {");
            sb.AppendLine("                z: {");
            sb.AppendLine("                    show: true,");
            sb.AppendLine("                    usecolormap: true,");
            sb.AppendLine("                    highlightcolor: 'limegreen',");
            sb.AppendLine("                    project: { z: false }");
            sb.AppendLine("                }");
            sb.AppendLine("            }");
            sb.AppendLine("        }];");

            sb.AppendLine("        var layout = {");
            sb.AppendLine("            title: 'Fonction Coût J(X, Y) - Visualisation 3D',");
            sb.AppendLine("            scene: {");
            sb.AppendLine("                xaxis: { title: 'X' },");
            sb.AppendLine("                yaxis: { title: 'Y' },");
            sb.AppendLine("                zaxis: { title: 'J(X, Y)' },");
            sb.AppendLine("                camera: {");
            sb.AppendLine("                    eye: { x: 1.5, y: 1.5, z: 1.3 }");
            sb.AppendLine("                }");
            sb.AppendLine("            },");
            sb.AppendLine("            autosize: true");
            sb.AppendLine("        };");

            sb.AppendLine("        Plotly.newPlot('graph3d', data, layout);");
            sb.AppendLine("    </script>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"Graphique 3D généré : {outputPath}");
            Console.WriteLine("Ouvrez le fichier HTML dans un navigateur pour voir le graphique interactif.");
        }
    }
}
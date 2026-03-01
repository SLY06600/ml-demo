using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Annotations;
using OxyPlot.Series;
using OxyPlot.SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MachineLearningApp
{
    public static class GraphiquePro
    {
        private sealed class DetectionMethod
        {
            public string Name { get; init; } = string.Empty;
            public double DurationHours { get; init; }
            public double CostPerUnit { get; init; }
            public double MarkerSize { get; init; }
        }

        public static void CreerGraphique(string outputPath = "graphique_pro_detection.png", string webOutputPath = "graphique_pro_detection.html")
        {
            var methods = GetMethods();
            var clusterAssignment = ComputeAutoClusters(methods);
            var (slope, intercept) = FitLogLogRegression(methods);

            var model = new PlotModel
            {
                Title = "Méthodes de Détection – Analyse Comparative",
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.White,
                IsLegendVisible = true
            };

            model.Axes.Add(new LogarithmicAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Durée d'analyse (h)",
                Base = 10,
                Minimum = 0.5,
                Maximum = 200
            });

            model.Axes.Add(new LogarithmicAxis
            {
                Position = AxisPosition.Left,
                Title = "Coût (€ / unité)",
                Base = 10,
                Minimum = 50,
                Maximum = 20000
            });

            AddRoiDecisionMap(model, methods);

            var clusterColors = new[]
            {
                OxyColors.SteelBlue,
                OxyColors.MediumSeaGreen,
                OxyColors.OrangeRed,
                OxyColors.MediumPurple,
                OxyColors.Goldenrod
            };

            int clusterCount = clusterAssignment.Values.DefaultIfEmpty(0).Max() + 1;
            for (int clusterId = 0; clusterId < clusterCount; clusterId++)
            {
                var scatter = new ScatterSeries
                {
                    Title = $"Cluster {clusterId + 1}",
                    MarkerType = MarkerType.Circle,
                    MarkerFill = clusterColors[clusterId % clusterColors.Length],
                    MarkerStroke = OxyColors.Black,
                    MarkerStrokeThickness = 1
                };

                foreach (var method in methods.Where(m => clusterAssignment[m.Name] == clusterId))
                {
                    scatter.Points.Add(new ScatterPoint(method.DurationHours, method.CostPerUnit, method.MarkerSize));
                    model.Annotations.Add(new TextAnnotation
                    {
                        Text = method.Name,
                        TextPosition = new DataPoint(method.DurationHours * 1.06, method.CostPerUnit * 1.04),
                        Stroke = OxyColors.Undefined,
                        TextColor = OxyColors.Black,
                        FontSize = 10
                    });
                }

                model.Series.Add(scatter);
            }

            var trend = new LineSeries
            {
                Title = $"Régression auto log-log: log10(y) = {slope:F2} log10(x) + {intercept:F2}",
                Color = OxyColors.Red,
                StrokeThickness = 2.5
            };

            for (int i = 0; i < 80; i++)
            {
                double x = Math.Pow(10, Math.Log10(0.5) + i * (Math.Log10(200) - Math.Log10(0.5)) / 79.0);
                double y = Math.Pow(10, intercept + slope * Math.Log10(x));
                trend.Points.Add(new DataPoint(x, y));
            }

            model.Series.Add(trend);

            var exporter = new PngExporter
            {
                Width = 1600,
                Height = 1200
            };

            using var stream = File.Create(outputPath);
            exporter.Export(model, stream);

            ExportWebDashboard(webOutputPath, methods, clusterAssignment, slope, intercept);
        }

        private static List<DetectionMethod> GetMethods() => new()
        {
            new DetectionMethod { Name = "Ampérométrie", DurationHours = 0.9, CostPerUnit = 4800, MarkerSize = 6 },
            new DetectionMethod { Name = "Conductimétrie", DurationHours = 1.1, CostPerUnit = 2100, MarkerSize = 5 },
            new DetectionMethod { Name = "Impédimétrie", DurationHours = 1.6, CostPerUnit = 1200, MarkerSize = 7 },
            new DetectionMethod { Name = "Potentiométrie", DurationHours = 2.2, CostPerUnit = 800, MarkerSize = 5 },
            new DetectionMethod { Name = "QCM", DurationHours = 4.2, CostPerUnit = 5200, MarkerSize = 8 },
            new DetectionMethod { Name = "SH-SAW", DurationHours = 5.5, CostPerUnit = 3500, MarkerSize = 8 },
            new DetectionMethod { Name = "SPR", DurationHours = 3.1, CostPerUnit = 6800, MarkerSize = 9 },
            new DetectionMethod { Name = "Bio-Chimiluminescence", DurationHours = 7.8, CostPerUnit = 9200, MarkerSize = 9 },
            new DetectionMethod { Name = "ELISA", DurationHours = 11.0, CostPerUnit = 700, MarkerSize = 7 },
            new DetectionMethod { Name = "LAMP", DurationHours = 0.7, CostPerUnit = 350, MarkerSize = 6 },
            new DetectionMethod { Name = "PCR multiplex", DurationHours = 1.4, CostPerUnit = 500, MarkerSize = 8 },
            new DetectionMethod { Name = "PCR temps réel", DurationHours = 2.6, CostPerUnit = 650, MarkerSize = 8 },
            new DetectionMethod { Name = "Culture", DurationHours = 72, CostPerUnit = 120, MarkerSize = 10 }
        };

        private static Dictionary<string, int> ComputeAutoClusters(IReadOnlyList<DetectionMethod> methods)
        {
            int n = methods.Count;
            var points = methods
                .Select(m => new[] { Math.Log10(m.DurationHours), Math.Log10(m.CostPerUnit) })
                .ToArray();

            int bestK = 2;
            int[]? bestAssignments = null;
            double bestScore = double.NegativeInfinity;

            int maxK = Math.Min(5, n - 1);
            for (int k = 2; k <= maxK; k++)
            {
                var assignments = KMeans(points, k, 80);
                double silhouette = SilhouetteScore(points, assignments, k);
                if (silhouette > bestScore)
                {
                    bestScore = silhouette;
                    bestK = k;
                    bestAssignments = assignments;
                }
            }

            bestAssignments ??= KMeans(points, bestK, 80);

            var result = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < methods.Count; i++)
            {
                result[methods[i].Name] = bestAssignments[i];
            }

            return result;
        }

        private static int[] KMeans(double[][] points, int k, int maxIterations)
        {
            var random = new Random(42 + k);
            int n = points.Length;
            var centroids = new double[k][];
            var chosen = new HashSet<int>();

            for (int i = 0; i < k; i++)
            {
                int idx;
                do { idx = random.Next(n); } while (!chosen.Add(idx));
                centroids[i] = new[] { points[idx][0], points[idx][1] };
            }

            var assignments = new int[n];
            Array.Fill(assignments, -1);

            for (int iter = 0; iter < maxIterations; iter++)
            {
                bool changed = false;

                for (int i = 0; i < n; i++)
                {
                    int bestCluster = 0;
                    double bestDist = DistanceSquared(points[i], centroids[0]);
                    for (int c = 1; c < k; c++)
                    {
                        double dist = DistanceSquared(points[i], centroids[c]);
                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestCluster = c;
                        }
                    }

                    if (assignments[i] != bestCluster)
                    {
                        assignments[i] = bestCluster;
                        changed = true;
                    }
                }

                var sums = new double[k][];
                var counts = new int[k];
                for (int c = 0; c < k; c++)
                {
                    sums[c] = new double[2];
                }

                for (int i = 0; i < n; i++)
                {
                    int c = assignments[i];
                    sums[c][0] += points[i][0];
                    sums[c][1] += points[i][1];
                    counts[c]++;
                }

                for (int c = 0; c < k; c++)
                {
                    if (counts[c] == 0)
                    {
                        int idx = random.Next(n);
                        centroids[c][0] = points[idx][0];
                        centroids[c][1] = points[idx][1];
                        continue;
                    }

                    centroids[c][0] = sums[c][0] / counts[c];
                    centroids[c][1] = sums[c][1] / counts[c];
                }

                if (!changed)
                {
                    break;
                }
            }

            return assignments;
        }

        private static double SilhouetteScore(double[][] points, int[] assignments, int k)
        {
            int n = points.Length;
            double total = 0;

            for (int i = 0; i < n; i++)
            {
                int cluster = assignments[i];
                double a = 0;
                int aCount = 0;

                for (int j = 0; j < n; j++)
                {
                    if (i == j || assignments[j] != cluster)
                    {
                        continue;
                    }

                    a += Math.Sqrt(DistanceSquared(points[i], points[j]));
                    aCount++;
                }

                a = aCount == 0 ? 0 : a / aCount;

                double b = double.PositiveInfinity;
                for (int other = 0; other < k; other++)
                {
                    if (other == cluster)
                    {
                        continue;
                    }

                    double dist = 0;
                    int count = 0;
                    for (int j = 0; j < n; j++)
                    {
                        if (assignments[j] != other)
                        {
                            continue;
                        }

                        dist += Math.Sqrt(DistanceSquared(points[i], points[j]));
                        count++;
                    }

                    if (count > 0)
                    {
                        b = Math.Min(b, dist / count);
                    }
                }

                if (double.IsInfinity(b) && a == 0)
                {
                    continue;
                }

                double s = (b - a) / Math.Max(a, b);
                total += s;
            }

            return total / n;
        }

        private static double DistanceSquared(double[] a, double[] b)
        {
            double dx = a[0] - b[0];
            double dy = a[1] - b[1];
            return dx * dx + dy * dy;
        }

        private static (double slope, double intercept) FitLogLogRegression(IReadOnlyList<DetectionMethod> methods)
        {
            int n = methods.Count;
            double sumX = 0;
            double sumY = 0;
            double sumXY = 0;
            double sumX2 = 0;

            foreach (var method in methods)
            {
                double x = Math.Log10(method.DurationHours);
                double y = Math.Log10(method.CostPerUnit);
                sumX += x;
                sumY += y;
                sumXY += x * y;
                sumX2 += x * x;
            }

            double denom = n * sumX2 - sumX * sumX;
            if (Math.Abs(denom) < 1e-12)
            {
                return (0, sumY / n);
            }

            double slope = (n * sumXY - sumX * sumY) / denom;
            double intercept = (sumY - slope * sumX) / n;
            return (slope, intercept);
        }

        private static void AddRoiDecisionMap(PlotModel model, IReadOnlyList<DetectionMethod> methods)
        {
            double xThreshold = Median(methods.Select(m => m.DurationHours));
            double yThreshold = Median(methods.Select(m => m.CostPerUnit));

            model.Annotations.Add(new RectangleAnnotation
            {
                MinimumX = 0.5,
                MaximumX = xThreshold,
                MinimumY = 50,
                MaximumY = yThreshold,
                Fill = OxyColor.FromAColor(40, OxyColors.MediumSeaGreen),
                Stroke = OxyColors.Transparent
            });

            model.Annotations.Add(new RectangleAnnotation
            {
                MinimumX = xThreshold,
                MaximumX = 200,
                MinimumY = 50,
                MaximumY = yThreshold,
                Fill = OxyColor.FromAColor(30, OxyColors.Goldenrod),
                Stroke = OxyColors.Transparent
            });

            model.Annotations.Add(new RectangleAnnotation
            {
                MinimumX = 0.5,
                MaximumX = xThreshold,
                MinimumY = yThreshold,
                MaximumY = 20000,
                Fill = OxyColor.FromAColor(30, OxyColors.OrangeRed),
                Stroke = OxyColors.Transparent
            });

            model.Annotations.Add(new RectangleAnnotation
            {
                MinimumX = xThreshold,
                MaximumX = 200,
                MinimumY = yThreshold,
                MaximumY = 20000,
                Fill = OxyColor.FromAColor(20, OxyColors.SlateGray),
                Stroke = OxyColors.Transparent
            });

            model.Annotations.Add(new LineAnnotation
            {
                Type = LineAnnotationType.Vertical,
                X = xThreshold,
                Color = OxyColors.Gray,
                LineStyle = LineStyle.Dash
            });

            model.Annotations.Add(new LineAnnotation
            {
                Type = LineAnnotationType.Horizontal,
                Y = yThreshold,
                Color = OxyColors.Gray,
                LineStyle = LineStyle.Dash
            });

            model.Annotations.Add(new TextAnnotation
            {
                Text = "ROI Élevé",
                TextPosition = new DataPoint(Math.Sqrt(0.5 * xThreshold), Math.Sqrt(50 * yThreshold)),
                Stroke = OxyColors.Undefined,
                TextColor = OxyColors.DarkGreen,
                FontSize = 12
            });
        }

        private static double Median(IEnumerable<double> values)
        {
            var sorted = values.OrderBy(v => v).ToArray();
            int n = sorted.Length;
            if (n == 0)
            {
                return 0;
            }

            if (n % 2 == 1)
            {
                return sorted[n / 2];
            }

            return (sorted[n / 2 - 1] + sorted[n / 2]) / 2.0;
        }

        private static void ExportWebDashboard(
            string webOutputPath,
            IReadOnlyList<DetectionMethod> methods,
            IReadOnlyDictionary<string, int> clusters,
            double slope,
            double intercept)
        {
            var ordered = methods.OrderBy(m => clusters[m.Name]).ThenBy(m => m.Name).ToList();
            string names = string.Join(",", ordered.Select(m => $"\"{EscapeForJs(m.Name)}\""));
            string x = string.Join(",", ordered.Select(m => m.DurationHours.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)));
            string y = string.Join(",", ordered.Select(m => m.CostPerUnit.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)));
            string size = string.Join(",", ordered.Select(m => m.MarkerSize.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)));
            string cluster = string.Join(",", ordered.Select(m => clusters[m.Name].ToString(System.Globalization.CultureInfo.InvariantCulture)));

            var trendX = new List<string>();
            var trendY = new List<string>();
            for (int i = 0; i < 80; i++)
            {
                double xv = Math.Pow(10, Math.Log10(0.5) + i * (Math.Log10(200) - Math.Log10(0.5)) / 79.0);
                double yv = Math.Pow(10, intercept + slope * Math.Log10(xv));
                trendX.Add(xv.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture));
                trendY.Add(yv.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture));
            }

            var sb = new StringBuilder();
            sb.AppendLine("<!doctype html>");
            sb.AppendLine("<html lang=\"fr\">");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset=\"utf-8\" />");
            sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
            sb.AppendLine("  <title>Dashboard Méthodes de Détection</title>");
            sb.AppendLine("  <script src=\"https://cdn.plot.ly/plotly-2.35.2.min.js\"></script>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body style=\"margin:0;font-family:Segoe UI,Arial,sans-serif;\">");
            sb.AppendLine("  <div id=\"plot\" style=\"width:100vw;height:100vh;\"></div>");
            sb.AppendLine("  <script>");
            sb.AppendLine($"    const labels = [{names}];");
            sb.AppendLine($"    const xs = [{x}];");
            sb.AppendLine($"    const ys = [{y}];");
            sb.AppendLine($"    const sizes = [{size}];");
            sb.AppendLine($"    const clusters = [{cluster}];");
            sb.AppendLine($"    const trendX = [{string.Join(",", trendX)}];");
            sb.AppendLine($"    const trendY = [{string.Join(",", trendY)}];");
            sb.AppendLine("    const scatter = {");
            sb.AppendLine("      type: 'scatter', mode: 'markers+text',");
            sb.AppendLine("      x: xs, y: ys, text: labels, textposition: 'top center',");
            sb.AppendLine("      marker: { size: sizes.map(s => s * 2.5), color: clusters, colorscale: 'Viridis', line: {color: '#222', width: 1} },");
            sb.AppendLine("      name: 'Clustering auto' ");
            sb.AppendLine("    };");
            sb.AppendLine("    const trend = { type: 'scatter', mode: 'lines', x: trendX, y: trendY, line: {color:'#d62728', width:3}, name: 'Régression log-log auto' }; ");
            sb.AppendLine("    const layout = {");
            sb.AppendLine("      title: 'Méthodes de Détection – Dashboard Interactif',");
            sb.AppendLine("      xaxis: { title: \"Durée d'analyse (h)\", type:'log' },");
            sb.AppendLine("      yaxis: { title: 'Coût (€ / unité)', type:'log' },");
            sb.AppendLine("      legend: { orientation: 'h' }");
            sb.AppendLine("    }; ");
            sb.AppendLine("    Plotly.newPlot('plot', [scatter, trend], layout, {responsive:true});");
            sb.AppendLine("  </script>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(webOutputPath, sb.ToString(), Encoding.UTF8);
        }

        public static void CreerGraphiqueReseauCommunautes(string webOutputPath = "graphique_reseau_clusters.html")
        {
            var random = new Random(123);
            int clusterCount = 10;
            double ringRadius = 2.1;
            double centerJitter = 0.25;

            var palette = new[]
            {
                "#e83e8c", "#6f42c1", "#fd7e14", "#20c997", "#17a2b8",
                "#f3c623", "#b07d2b", "#ff851b", "#6cc24a", "#6c757d"
            };

            var centers = new List<(double x, double y)>();
            for (int c = 0; c < clusterCount; c++)
            {
                double angle = 2.0 * Math.PI * c / clusterCount;
                double cx = ringRadius * Math.Cos(angle) + (random.NextDouble() - 0.5) * centerJitter;
                double cy = ringRadius * Math.Sin(angle) + (random.NextDouble() - 0.5) * centerJitter;
                centers.Add((cx, cy));
            }

            var nodeX = new List<double>();
            var nodeY = new List<double>();
            var nodeCluster = new List<int>();
            var nodeSize = new List<double>();

            var clusterRanges = new List<(int start, int end)>();
            for (int c = 0; c < clusterCount; c++)
            {
                int start = nodeX.Count;
                int nodeCount = 110 + random.Next(40);
                double spread = 0.18 + random.NextDouble() * 0.07;

                for (int i = 0; i < nodeCount; i++)
                {
                    double gx = NextGaussian(random) * spread;
                    double gy = NextGaussian(random) * spread;
                    nodeX.Add(centers[c].x + gx);
                    nodeY.Add(centers[c].y + gy);
                    nodeCluster.Add(c);
                    nodeSize.Add(8 + random.NextDouble() * 6);
                }

                int end = nodeX.Count - 1;
                clusterRanges.Add((start, end));
            }

            var edgeXByCluster = Enumerable.Range(0, clusterCount)
                .Select(_ => new StringBuilder())
                .ToArray();
            var edgeYByCluster = Enumerable.Range(0, clusterCount)
                .Select(_ => new StringBuilder())
                .ToArray();

            for (int c = 0; c < clusterCount; c++)
            {
                var (start, end) = clusterRanges[c];
                for (int i = start; i <= end; i++)
                {
                    for (int j = i + 1; j <= end; j++)
                    {
                        if (random.NextDouble() < 0.028)
                        {
                            AppendEdge(edgeXByCluster[c], edgeYByCluster[c], nodeX[i], nodeY[i], nodeX[j], nodeY[j]);
                        }
                    }

                    int bridgeCount = 2 + random.Next(2);
                    for (int b = 0; b < bridgeCount; b++)
                    {
                        int otherCluster;
                        do
                        {
                            otherCluster = random.Next(clusterCount);
                        } while (otherCluster == c);

                        var (otherStart, otherEnd) = clusterRanges[otherCluster];
                        int j = random.Next(otherStart, otherEnd + 1);
                        if (random.NextDouble() < 0.45)
                        {
                            AppendEdge(edgeXByCluster[c], edgeYByCluster[c], nodeX[i], nodeY[i], nodeX[j], nodeY[j]);
                        }
                    }
                }
            }

            string xs = string.Join(",", nodeX.Select(v => v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)));
            string ys = string.Join(",", nodeY.Select(v => v.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)));
            string sizes = string.Join(",", nodeSize.Select(v => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)));
            string clusters = string.Join(",", nodeCluster);

            var sb = new StringBuilder();
            sb.AppendLine("<!doctype html>");
            sb.AppendLine("<html lang=\"fr\">");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset=\"utf-8\" />");
            sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
            sb.AppendLine("  <title>Réseau de communautés</title>");
            sb.AppendLine("  <script src=\"https://cdn.plot.ly/plotly-2.35.2.min.js\"></script>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body style=\"margin:0;background:#f1f1f1;font-family:Segoe UI,Arial,sans-serif;\">");
            sb.AppendLine("  <div id=\"network\" style=\"width:100vw;height:100vh;\"></div>");
            sb.AppendLine("  <script>");
            sb.AppendLine($"    const nodeX = [{xs}];");
            sb.AppendLine($"    const nodeY = [{ys}];");
            sb.AppendLine($"    const nodeSize = [{sizes}];");
            sb.AppendLine($"    const nodeCluster = [{clusters}];");
            sb.AppendLine($"    const palette = [{string.Join(",", palette.Select(c => $"\"{c}\""))}];");

            sb.AppendLine("    const traces = [];");

            for (int c = 0; c < clusterCount; c++)
            {
                string edgeXs = edgeXByCluster[c].ToString();
                string edgeYs = edgeYByCluster[c].ToString();
                if (!string.IsNullOrWhiteSpace(edgeXs) && !string.IsNullOrWhiteSpace(edgeYs))
                {
                    sb.AppendLine($"    traces.push({{ type:'scatter', mode:'lines', x:[{edgeXs}], y:[{edgeYs}], line:{{width:1.6,color:palette[{c}] + '44'}}, hoverinfo:'skip', showlegend:false }});");
                }
            }

            sb.AppendLine("    traces.push({");
            sb.AppendLine("      type:'scatter', mode:'markers', x:nodeX, y:nodeY,");
            sb.AppendLine("      marker:{ size:nodeSize, color:nodeCluster, colorscale:palette, cmin:0, cmax:palette.length-1, line:{color:'#222', width:2} },");
            sb.AppendLine("      hoverinfo:'skip', showlegend:false");
            sb.AppendLine("    });");

            sb.AppendLine("    Plotly.newPlot('network', traces, {");
            sb.AppendLine("      paper_bgcolor:'#f1f1f1', plot_bgcolor:'#f1f1f1',");
            sb.AppendLine("      xaxis:{visible:false}, yaxis:{visible:false, scaleanchor:'x', scaleratio:1},");
            sb.AppendLine("      margin:{l:10,r:10,t:10,b:10}");
            sb.AppendLine("    }, {responsive:true, displayModeBar:false});");
            sb.AppendLine("  </script>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(webOutputPath, sb.ToString(), Encoding.UTF8);
        }

        private static void AppendEdge(StringBuilder edgeX, StringBuilder edgeY, double x1, double y1, double x2, double y2)
        {
            string sx1 = x1.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
            string sy1 = y1.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
            string sx2 = x2.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
            string sy2 = y2.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

            if (edgeX.Length > 0)
            {
                edgeX.Append(',');
                edgeY.Append(',');
            }

            edgeX.Append($"{sx1},{sx2},null");
            edgeY.Append($"{sy1},{sy2},null");
        }

        private static double NextGaussian(Random random)
        {
            double u1 = 1.0 - random.NextDouble();
            double u2 = 1.0 - random.NextDouble();
            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        }

        private static string EscapeForJs(string value) => value.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}

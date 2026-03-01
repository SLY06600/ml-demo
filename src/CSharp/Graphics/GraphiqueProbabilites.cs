using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace MachineLearningApp
{
    public static class GraphiqueProbabilites
    {
        public static void CreerInfographieLoisProbabilite(string outputPath = "lois_probabilite_datascience.png")
        {
            int width = 1600;
            int height = 1500;

            using var bitmap = new Bitmap(width, height);
            using var g = System.Drawing.Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.Clear(Color.FromArgb(238, 244, 244));

            var outer = new Rectangle(18, 18, width - 36, height - 36);
            using (var bgBrush = new SolidBrush(Color.WhiteSmoke))
            using (var borderPen = new Pen(Color.FromArgb(68, 167, 165), 3))
            {
                FillRoundedRectangle(g, bgBrush, outer, 20);
                DrawRoundedRectangle(g, borderPen, outer, 20);
            }

            var headerRect = new Rectangle(30, 30, width - 60, 120);
            using (var headerBrush = new SolidBrush(Color.FromArgb(229, 243, 243)))
            using (var headerPen = new Pen(Color.FromArgb(54, 153, 150), 4))
            {
                FillRoundedRectangle(g, headerBrush, headerRect, 16);
                DrawRoundedRectangle(g, headerPen, headerRect, 16);
            }

            using (var titleFont = new Font("Segoe UI", 28, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var titleBrush = new SolidBrush(Color.FromArgb(27, 64, 86)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Les lois de probabilité essentielles en Data Science", titleFont, titleBrush, headerRect, sf);
            }

            int top = 190;
            int left = 45;
            int gap = 14;
            int cols = 3;
            int rows = 3;
            int cardW = (width - left * 2 - gap * (cols - 1));
            cardW /= cols;
            int cardH = (height - top - 55 - gap * (rows - 1));
            cardH /= rows;

            string[] titres =
            {
                "Loi normale", "Loi de Bernoulli", "Loi binomiale",
                "Loi de Poisson", "Loi exponentielle", "Loi Gamma",
                "Loi Bêta", "Loi uniforme", "Loi log-normale"
            };

            Action<System.Drawing.Graphics, Rectangle>[] drawers =
            {
                DrawNormal,
                DrawBernoulli,
                DrawBinomial,
                DrawPoisson,
                DrawExponential,
                DrawGamma,
                DrawBeta,
                DrawUniform,
                DrawLogNormal
            };

            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int x = left + c * (cardW + gap);
                    int y = top + r * (cardH + gap);
                    var card = new Rectangle(x, y, cardW, cardH);
                    DrawCard(g, card, titres[idx], drawers[idx]);
                    idx++;
                }
            }

            string fullPath = Path.GetFullPath(outputPath);
            string? folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            bitmap.Save(fullPath, ImageFormat.Png);
        }

        private static void DrawCard(System.Drawing.Graphics g, Rectangle card, string title, Action<System.Drawing.Graphics, Rectangle> drawPlot)
        {
            using (var cardBrush = new SolidBrush(Color.FromArgb(252, 252, 252)))
            using (var cardPen = new Pen(Color.FromArgb(210, 181, 104), 2))
            {
                g.FillRectangle(cardBrush, card);
                g.DrawRectangle(cardPen, card);
            }

            var titleRect = new Rectangle(card.X + 10, card.Y + 8, card.Width - 20, 44);
            using (var titleFont = new Font("Segoe UI", 24, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var titleBrush = new SolidBrush(Color.FromArgb(132, 195, 183)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(title, titleFont, titleBrush, titleRect, sf);
            }

            var plotRect = new Rectangle(card.X + 28, card.Y + 56, card.Width - 56, card.Height - 76);
            using (var frameBrush = new SolidBrush(Color.FromArgb(245, 247, 248)))
            using (var framePen = new Pen(Color.FromArgb(51, 87, 108), 3))
            {
                g.FillRectangle(frameBrush, plotRect);
                g.DrawRectangle(framePen, plotRect);
            }

            drawPlot(g, plotRect);
        }

        private static void DrawNormal(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            var points = new PointF[160];
            for (int i = 0; i < points.Length; i++)
            {
                double x = -3.5 + 7.0 * i / (points.Length - 1);
                double y = Math.Exp(-0.5 * x * x);
                points[i] = ToPlotPoint(rect, x, y, -3.5, 3.5, 0, 1.1);
            }

            var fill = new PointF[points.Length + 2];
            fill[0] = ToPlotPoint(rect, -3.5, 0, -3.5, 3.5, 0, 1.1);
            Array.Copy(points, 0, fill, 1, points.Length);
            fill[^1] = ToPlotPoint(rect, 3.5, 0, -3.5, 3.5, 0, 1.1);

            using var areaBrush = new SolidBrush(Color.FromArgb(120, 76, 168, 225));
            using var curvePen = new Pen(Color.FromArgb(204, 85, 44), 3);
            g.FillPolygon(areaBrush, fill);
            g.DrawLines(curvePen, points);
        }

        private static void DrawBernoulli(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            float x0 = ToPlotPoint(rect, 0, 0, -0.5, 1.5, 0, 1).X;
            float x1 = ToPlotPoint(rect, 1, 0, -0.5, 1.5, 0, 1).X;
            float yHigh = ToPlotPoint(rect, 0, 0.65, -0.5, 1.5, 0, 1).Y;
            float yMid = ToPlotPoint(rect, 0, 0.35, -0.5, 1.5, 0, 1).Y;
            float yBase = ToPlotPoint(rect, 0, 0, -0.5, 1.5, 0, 1).Y;

            using var pen = new Pen(Color.FromArgb(60, 60, 70), 2);
            using var brush = new SolidBrush(Color.FromArgb(60, 60, 70));
            g.DrawLine(pen, x0, yBase, x0, yHigh);
            g.DrawLine(pen, x1, yBase, x1, yMid);
            g.FillEllipse(brush, x0 - 4, yHigh - 4, 8, 8);
            g.FillEllipse(brush, x1 - 4, yMid - 4, 8, 8);
        }

        private static void DrawBinomial(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            int n = 12;
            double p = 0.45;
            using var barBrush = new SolidBrush(Color.FromArgb(77, 127, 181));
            using var barPen = new Pen(Color.FromArgb(56, 96, 146), 1);

            for (int k = 0; k <= n; k++)
            {
                double y = Comb(n, k) * Math.Pow(p, k) * Math.Pow(1 - p, n - k);
                DrawBar(g, rect, k, y, 0, n + 1, 0, 0.26, 0.55f, barBrush, barPen);
            }
        }

        private static void DrawPoisson(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            double lambda = 2.7;
            using var barBrush = new SolidBrush(Color.FromArgb(77, 127, 181));
            using var barPen = new Pen(Color.FromArgb(56, 96, 146), 1);

            for (int k = 0; k <= 8; k++)
            {
                double y = Math.Exp(-lambda) * Math.Pow(lambda, k) / Factorial(k);
                DrawBar(g, rect, k, y, 0, 8.5, 0, 0.26, 0.55f, barBrush, barPen);
            }
        }

        private static void DrawExponential(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            var points = new PointF[180];
            double lambda = 2.0;
            for (int i = 0; i < points.Length; i++)
            {
                double x = 6.0 * i / (points.Length - 1);
                double y = lambda * Math.Exp(-lambda * x);
                points[i] = ToPlotPoint(rect, x, y, 0, 6, 0, 2.2);
            }

            var fill = new PointF[points.Length + 2];
            fill[0] = ToPlotPoint(rect, 0, 0, 0, 6, 0, 2.2);
            Array.Copy(points, 0, fill, 1, points.Length);
            fill[^1] = ToPlotPoint(rect, 6, 0, 0, 6, 0, 2.2);

            using var areaBrush = new SolidBrush(Color.FromArgb(130, 132, 193, 232));
            using var linePen = new Pen(Color.FromArgb(236, 173, 79), 3);
            g.FillPolygon(areaBrush, fill);
            g.DrawLines(linePen, points);
        }

        private static void DrawGamma(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            var bars = 40;
            using var barBrush = new SolidBrush(Color.FromArgb(62, 148, 197));
            using var barPen = new Pen(Color.FromArgb(33, 108, 152), 1);
            using var linePen = new Pen(Color.FromArgb(164, 53, 53), 3);

            var linePoints = new PointF[180];
            for (int i = 0; i < bars; i++)
            {
                double x = 10.0 * i / (bars - 1);
                double y = GammaLike(x, 4.5, 0.85);
                DrawBar(g, rect, x, y, 0, 10, 0, 0.45, 0.16f, barBrush, barPen);
            }

            for (int i = 0; i < linePoints.Length; i++)
            {
                double x = 10.0 * i / (linePoints.Length - 1);
                double y = GammaLike(x, 4.5, 0.85);
                linePoints[i] = ToPlotPoint(rect, x, y, 0, 10, 0, 0.45);
            }

            g.DrawLines(linePen, linePoints);
        }

        private static void DrawBeta(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            DrawCurve(g, rect, x => BetaShape(x, 2.0, 8.0, 2.6), 0, 1, 0, 3.8, Color.FromArgb(115, 157, 190), 2.5f);
            DrawCurve(g, rect, x => BetaShape(x, 4.0, 6.0, 3.1), 0, 1, 0, 3.8, Color.FromArgb(192, 129, 129), 2.5f);
            DrawCurve(g, rect, x => BetaShape(x, 6.0, 4.0, 3.2), 0, 1, 0, 3.8, Color.FromArgb(160, 183, 108), 2.5f);
        }

        private static void DrawUniform(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            double a = 0.2;
            double b = 0.7;
            double h = 2.0;

            using var linePen = new Pen(Color.FromArgb(71, 155, 208), 3);
            var p1 = ToPlotPoint(rect, a, 0, 0, 1, 0, 3);
            var p2 = ToPlotPoint(rect, a, h, 0, 1, 0, 3);
            var p3 = ToPlotPoint(rect, b, h, 0, 1, 0, 3);
            var p4 = ToPlotPoint(rect, b, 0, 0, 1, 0, 3);
            g.DrawLine(linePen, p1, p2);
            g.DrawLine(linePen, p2, p3);
            g.DrawLine(linePen, p3, p4);
        }

        private static void DrawLogNormal(System.Drawing.Graphics g, Rectangle rect)
        {
            DrawAxes(g, rect);
            var points = new PointF[180];
            for (int i = 0; i < points.Length; i++)
            {
                double x = 0.5 + 200.0 * i / (points.Length - 1);
                double y = LogNormalPdf(x, 2.8, 1.0);
                points[i] = ToPlotPoint(rect, x, y, 0, 200, 0, 0.035);
            }

            using var pen = new Pen(Color.FromArgb(70, 122, 178), 3);
            g.DrawLines(pen, points);
        }

        private static void DrawAxes(System.Drawing.Graphics g, Rectangle rect)
        {
            int margin = 22;
            var x1 = rect.X + margin;
            var y1 = rect.Bottom - margin;
            var x2 = rect.Right - margin;
            var y2 = rect.Y + margin;
            using var axisPen = new Pen(Color.FromArgb(120, 130, 138), 1);
            g.DrawLine(axisPen, x1, y1, x2, y1);
            g.DrawLine(axisPen, x1, y1, x1, y2);
        }

        private static PointF ToPlotPoint(Rectangle rect, double x, double y, double xmin, double xmax, double ymin, double ymax)
        {
            int margin = 22;
            double px = rect.X + margin + (x - xmin) / Math.Max(1e-9, xmax - xmin) * (rect.Width - 2 * margin);
            double py = rect.Bottom - margin - (y - ymin) / Math.Max(1e-9, ymax - ymin) * (rect.Height - 2 * margin);
            return new PointF((float)px, (float)py);
        }

        private static void DrawBar(System.Drawing.Graphics g, Rectangle rect, double x, double y, double xmin, double xmax, double ymin, double ymax, float widthRatio, Brush brush, Pen pen)
        {
            var center = ToPlotPoint(rect, x, 0, xmin, xmax, ymin, ymax);
            var top = ToPlotPoint(rect, x, y, xmin, xmax, ymin, ymax);
            float pxPerUnit = (float)((rect.Width - 44) / Math.Max(1e-9, xmax - xmin));
            float barW = Math.Max(2f, pxPerUnit * widthRatio);
            float left = center.X - barW / 2f;
            float h = Math.Max(1f, center.Y - top.Y);
            var r = new RectangleF(left, top.Y, barW, h);
            g.FillRectangle(brush, r);
            g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        }

        private static void DrawCurve(System.Drawing.Graphics g, Rectangle rect, Func<double, double> f, double xmin, double xmax, double ymin, double ymax, Color color, float thickness)
        {
            var points = new PointF[180];
            for (int i = 0; i < points.Length; i++)
            {
                double x = xmin + (xmax - xmin) * i / (points.Length - 1);
                points[i] = ToPlotPoint(rect, x, f(x), xmin, xmax, ymin, ymax);
            }

            using var pen = new Pen(color, thickness);
            g.DrawLines(pen, points);
        }

        private static double Comb(int n, int k)
        {
            if (k < 0 || k > n) return 0;
            if (k == 0 || k == n) return 1;
            k = Math.Min(k, n - k);
            double c = 1;
            for (int i = 1; i <= k; i++)
            {
                c = c * (n - (k - i)) / i;
            }
            return c;
        }

        private static double Factorial(int n)
        {
            double v = 1;
            for (int i = 2; i <= n; i++)
            {
                v *= i;
            }
            return v;
        }

        private static double GammaLike(double x, double k, double theta)
        {
            if (x <= 0) return 0;
            return Math.Pow(x, k - 1) * Math.Exp(-x / theta) / 60.0;
        }

        private static double BetaShape(double x, double a, double b, double scale)
        {
            if (x <= 0 || x >= 1) return 0;
            return scale * Math.Pow(x, a - 1) * Math.Pow(1 - x, b - 1);
        }

        private static double LogNormalPdf(double x, double mu, double sigma)
        {
            if (x <= 0) return 0;
            double z = (Math.Log(x) - mu) / sigma;
            return Math.Exp(-0.5 * z * z) / (x * sigma * Math.Sqrt(2 * Math.PI));
        }

        private static void FillRoundedRectangle(System.Drawing.Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using var path = CreateRoundedRectanglePath(rect, radius);
            g.FillPath(brush, path);
        }

        private static void DrawRoundedRectangle(System.Drawing.Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using var path = CreateRoundedRectanglePath(rect, radius);
            g.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}

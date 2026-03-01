using System;
using System.Linq;
using System.Globalization;
using MachineLearningApp.Services;

namespace MachineLearningApp
{
    public static class CliProgram
    {
        public static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                PrintHelp();
                return 0;
            }

            var cmd = args[0].ToLowerInvariant();
            try
            {
                switch (cmd)
                {
                    case "heatmap":
                        RunHeatmap(args.Skip(1).ToArray());
                        break;
                    case "correlation":
                        RunCorrelation(args.Skip(1).ToArray());
                        break;
                    case "product":
                        RunProduct();
                        break;
                    case "tva":
                        RunTva(args.Skip(1).ToArray());
                        break;
                    case "email":
                        RunEmail(args.Skip(1).ToArray());
                        break;
                    case "help":
                    default:
                        PrintHelp();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
                return 1;
            }

            return 0;
        }

        static void PrintHelp()
        {
            Console.WriteLine("Usage: mlcli <command> [options]");
            Console.WriteLine("Commands:");
            Console.WriteLine("  heatmap [rows cols] [filename]   Render a sample heatmap (optional filename is currently informational)");
            Console.WriteLine("  correlation <list1> <list2>      Compute correlation for two comma-separated lists (e.g. 1,2,3)");
            Console.WriteLine("  product                          Run a sample matrix product and print result");
            Console.WriteLine("  tva <price> [rate]               Calculate VAT for a product (rate default: 20)");
            Console.WriteLine("  email <to> <subject> <message>   Send an email using SMTP_* environment variables");
            Console.WriteLine("  help                             Show this help");
        }

        static void RunHeatmap(string[] args)
        {
            int rows = 3, cols = 3;
            string filename = null;
            if (args.Length >= 2 && int.TryParse(args[0], out var r) && int.TryParse(args[1], out var c))
            {
                rows = r; cols = c;
                if (args.Length >= 3) filename = args[2];
            }
            else if (args.Length == 1)
            {
                filename = args[0];
            }

            double[,] mat = new double[rows, cols];
            var rnd = new Random(0);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    mat[i, j] = Math.Round(rnd.NextDouble() * 10, 2);

            if (!string.IsNullOrEmpty(filename))
                MachineLearningUtils.PlotHeatmap(mat, filename);
            else
                MachineLearningUtils.PlotHeatmap(mat);
        }

        static void RunCorrelation(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Provide two comma-separated lists, e.g. correlation 1,2,3 2,4,6");
                return;
            }

            var a = ParseList(args[0]);
            var b = ParseList(args[1]);
            if (a.Length != b.Length)
            {
                Console.WriteLine("Lists must have the same length.");
                return;
            }

            double corr = MachineLearningUtils.CorrelationND(new int[] { a.Length }, a, b);
            Console.WriteLine($"Correlation: {corr}");
        }

        static void RunProduct()
        {
            double[,] A = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
            double[,] B = new double[,] { { 7, 8 }, { 9, 10 }, { 11, 12 } };
            var C = MachineLearningUtils.MatrixProduct(A, B);
            Console.WriteLine("Matrix product result:");
            for (int i = 0; i < C.GetLength(0); i++)
            {
                for (int j = 0; j < C.GetLength(1); j++)
                    Console.Write($"{C[i, j],6:F2} ");
                Console.WriteLine();
            }
        }

        static void RunTva(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: mlcli tva <price> [rate]");
                return;
            }

            if (!double.TryParse(args[0].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
            {
                Console.WriteLine("Prix invalide. Exemple: 19.99");
                return;
            }

            double rate = 20.0; // default VAT rate
            if (args.Length >= 2)
            {
                if (!double.TryParse(args[1].Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out rate))
                {
                    Console.WriteLine("Taux TVA invalide. Exemple: 20 ou 5.5");
                    return;
                }
            }

            double tva = Math.Round(price * rate / 100.0, 2);
            double total = Math.Round(price + tva, 2);
            Console.WriteLine($"Prix HT : {price.ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Taux TVA : {rate.ToString("F2", CultureInfo.InvariantCulture)}% ");
            Console.WriteLine($"Montant TVA : {tva.ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Prix TTC : {total.ToString("F2", CultureInfo.InvariantCulture)}");
        }

        static void RunEmail(string[] args)
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Usage: mlcli email <to> <subject> <message>");
                Console.WriteLine("Variables requises: SMTP_HOST, SMTP_PORT, SMTP_SENDER_EMAIL, SMTP_SENDER_NAME, SMTP_USERNAME, SMTP_PASSWORD, SMTP_SSL");
                return;
            }

            var to = args[0];
            var subject = args[1];
            var message = string.Join(" ", args.Skip(2));
            EmailDemo.RunFromEnvironment(to, subject, message);
        }

        static double[] ParseList(string text)
        {
            return text.Split(',').Select(s => double.Parse(s.Trim())).ToArray();
        }
    }
}


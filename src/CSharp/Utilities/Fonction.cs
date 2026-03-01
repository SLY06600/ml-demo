using System;

namespace MachineLearningApp
{
    public static class Fonctions
    {
        private static object result;

        public static int Sum(int a, int b)
        {
            return a + b;
        }

        public static double Average(int a, int b)
        {
            return (a + b) / 2.0;
        }

        public static int Fibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            int a = 0, b = 1;
            for (int i = 2; i <= n; i++)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }
            return b;
        }

        public static int Factorial(int n)
        {
            if (n == 0) return 1;
            int result = 1;
            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        public static int Power(int baseNum, int exponent)
        {
            int result = 1;
            for (int i = 0; i < exponent; i++)
            {
                result *= baseNum;
            }
            return result;
        }

        public static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public static int LCM(int a, int b)
        {
            return (a * b) / GCD(a, b);
        }

        public static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        public static int CountDigits(int n)
        {
            return n.ToString().Length;
        }

        public static int ReverseNumber(int n)
        {
            int reversed = 0;
            while (n > 0)
            {
                reversed = reversed * 10 + n % 10;
                n /= 10;
            }
            return reversed;
        }

        public static void modulo(int a, int b)
        {
            if (b != 0)
            {
                Console.WriteLine(a % b);
            }
            else
            {
                Console.WriteLine("Modulo par zéro n'est pas autorisé.");
            }
        }

        public static void racineCarree(int a)
        {
            if (a >= 0)
            {
                Console.WriteLine(Math.Sqrt(a));
            }
            else
            {
                Console.WriteLine("La racine carrée d'un nombre négatif n'est pas définie dans les nombres réels.");
            }
        }

        public static void logarithme(int a)
        {
            if (a > 0)
            {
                Console.WriteLine(Math.Log(a));
            }
            else
            {
                Console.WriteLine("Le logarithme d'un nombre non positif n'est pas défini.");
            }
        }

        public static void valeurAbsolue(int a)
        {
            Console.WriteLine(Math.Abs(a));
        }

        static void max(int a, int b)
        {
            Console.WriteLine(Math.Max(a, b));
        }

        public static void min(int a, int b)
        {
            Console.WriteLine(Math.Min(a, b));
        }



        public static void factorielle(int n)
        {
            if (n < 0)
            {
                Console.WriteLine("La factorielle n'est pas définie pour les nombres négatifs.");
                return;
            }
            long resultFact = 1;
            for (int i = 2; i <= n; i++)
            {
                resultFact *= i;
            }
            Console.WriteLine(resultFact);
        }

        public static void permutation(int n, int r)
        {
            if (n < 0 || r < 0 || r > n)
            {
                Console.WriteLine("Les valeurs de n et r doivent être non négatives et r doit être inférieur ou égal à n.");
                return;
            }
            long resultPerm = 1;
            for (int i = n; i > n - r; i--)
            {
                resultPerm *= i;
            }
            Console.WriteLine(resultPerm);
        }

        public static void combinaison(int n, int r)
        {
            if (n < 0 || r < 0 || r > n)
            {
                Console.WriteLine("Les valeurs de n et r doivent être non négatives et r doit être inférieur ou égal à n.");
                return;
            }
            long numerator = 1;
            for (int i = n; i > n - r; i--)
            {
                numerator = i;
            }
            long denominator = 1;
            for (int i = 2; i <= r; i++)
            {
                denominator = i;
            }
            Console.WriteLine(numerator / denominator);
        }

        public static double prixTTC(double prixHT, double tauxTVA)
        {
            tauxTVA = 20; // taux de TVA par défaut
            double prixTTC = prixHT * (1 + tauxTVA / 100);
            Console.WriteLine($"Le prix TTC est: {prixTTC}");
            return prixTTC;
        }


        static void addition(int a, int b)
        {
            Console.WriteLine(a + b);
        }

        static void multiplication(int a, int b)
        {
            Console.WriteLine(a * b);
        }

        static void division(int a, int b)
        {
            if (b != 0)
            {
                Console.WriteLine(a / b);
            }
            else
            {
                Console.WriteLine("Division par zéro n'est pas autorisée.");
            }
        }

        static void soustraction(int a, int b)
        {
            Console.WriteLine(a - b);
        }

        static void exponentiation(int a, int b)
        {
            Console.WriteLine(Math.Pow(a, b));
        }




        public static double conversionTemperature(double celsius)
        {
            double fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine($"{celsius}°C est égal à {fahrenheit}°F");
            return fahrenheit;
        }

        public static double conversionDistance(double kilometers, string v)
        {
            double miles = kilometers * 0.621371;
            Console.WriteLine($"{kilometers} kilomètres est égal à {miles} miles");
            return miles;
        }

        public static void conversionPoids(double kilogrammes)
        {
            double livres = kilogrammes * 2.20462;
            Console.WriteLine($"{kilogrammes} kilogrammes est égal à {livres} livres");
        }

        public static void conversionVolume(double litres)
        {
            double gallons = litres * 0.264172;
            Console.WriteLine($"{litres} litres est égal à {gallons} gallons");
        }

        public static void conversionMonnaie(double euros)
        {
            double dollars = euros * 1.1; // taux de change approximatif
            Console.WriteLine($"{euros} euros est égal à {dollars} dollars");
        }

        public static void conversionVitesse(double kmh)
        {
            double mph = kmh * 0.621371;
            Console.WriteLine($"{kmh} km/h est égal à {mph} mph");
        }

        public static void conversionTemps(double heures)
        {
            double minutes = heures * 60;
            Console.WriteLine($"{heures} heures est égal à {minutes} minutes");
        }

        public static double racineCarree(double a)
        {
            if (a >= 0)
            {
                Console.WriteLine(Math.Sqrt(a));
                return Math.Sqrt(a);
            }
            else
            {
                Console.WriteLine("La racine carrée d'un nombre négatif n'est pas définie dans les nombres réels.");
                return double.NaN;
            }
        }

        static double logarithme(double a)
        {
            if (a > 0)
            {
                double result = Math.Log(a);
                Console.WriteLine(result);
                return result;
            }
            else
            {
                Console.WriteLine("Le logarithme d'un nombre non positif n'est pas défini.");
                return double.NaN;
            }
        }

        public static double valeurAbsolue(double a)
        {
            double absValue = Math.Abs(a);
            Console.WriteLine(absValue);
            return absValue;
        }


        // // definition d'une fonction de fibonacci
        static int Fibonacci2(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;

            int a = 0, b = 1, i = 2;

            while (i <= n)
            {
                int temp = a + b;
                a = b;
                b = temp;
                i++;
            }
            return b;
        }


        // Duplicate 'max' method removed to fix compilation errors.















    }
}
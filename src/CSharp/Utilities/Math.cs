using System;
using System.Collections.Generic;

namespace MachineLearningApp
{
    public static class MathUtils
    {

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


        static void pgcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            Console.WriteLine(a);
        }

        static void ppcm(int a, int b)
        {
            if (a == 0 || b == 0)
            {
                Console.WriteLine("Le PPCM n'est pas défini pour zéro.");
                return;
            }
            int gcd = GCD(a, b);
            Console.WriteLine(Math.Abs(a * b) / gcd);
        }

        static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }




    }

}


using System;

namespace MachineLearningApp
{
    static class Fibonacci
    {
        static void fibonacci(int n)
        {
            int a = 0, b = 1, i = 2;
            while (i <= n)
            {
                int temp = a + b;
                a = b;
                b = temp;
                i++;
            }
            Console.WriteLine(b);
        }
    }
}

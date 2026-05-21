using System;
using System.Text;

namespace TypeTask2
{
    internal class Program
    {
        public static void DrawDiamond(int N)
        {
            if (N <= 0 ||N % 2 == 0)
            {
                Console.WriteLine("N должно быть положительным нечётным числом");
                return;
            }

            int center = N / 2;

            for (int i = 0; i < N; i++)
            {
                StringBuilder line = new StringBuilder();

                for (int j = 0; j < N; j++)
                {
                    if (j == center - i || j == center + i ||
                        j == i - center || j == center + (N - 1 - i))
                    {
                        line.Append("X");
                    }
                    else
                    {
                        line.Append(" ");
                    }
                }
                Console.WriteLine(line.ToString());
            }
        }
        static void Main(string[] args)
        {
            DrawDiamond(5);
        }
    }
}
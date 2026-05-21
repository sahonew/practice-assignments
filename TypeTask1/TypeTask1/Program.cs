
using System.Text;

namespace TypeTask1

{
    public class Program
    {
        public static string CalculateCompoundInterest(double initial_deposit, int years, double interest_rate)
        {
            var result = new StringBuilder();
            double rate = interest_rate / 100.0;
            double currentAmount = initial_deposit;

            for (int year = 1; year <= years; year++)
            {

                currentAmount = currentAmount * (1 + rate);

                string formattedAmount = currentAmount.ToString("F2");

                result.AppendLine($"Год {year}: {formattedAmount} руб.");
            }

            return result.ToString().TrimEnd();
        }

            public static void Main(string[] args)
        {
            string result = CalculateCompoundInterest(1233, 4, 18);
            Console.WriteLine(result);

            Console.ReadKey();
        }
    }
}



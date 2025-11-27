using System;

namespace ConsoleApp52
{
    class Program
    {
        static int SumOfDigits(int n)
        {
            if (n < 10)
                return n;
            return (n % 10) + SumOfDigits(n / 10);
        }

        static string ReverseString(string s)
        {
            if (s.Length <= 1)
                return s;
            return ReverseString(s.Substring(1)) + s[0];
        }

        static int GCD(int a, int b)
        {
            if (b == 0)
                return a;
            return GCD(b, a % b);
        }

        static void Main()
        {
            Console.WriteLine("SumOfDigits(1234) = " + SumOfDigits(1234));
            Console.WriteLine("ReverseString(\"HELLO\") = " + ReverseString("HELLO"));
            Console.WriteLine("GCD(48, 18) = " + GCD(48, 18));
        }
    }
}

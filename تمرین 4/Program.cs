// tamrin 3 goldbakh
// Amirhossein mohammadi

using System;

class Program
{
    // تابع بررسی اول بودن عدد
    static bool IsPrime(int num)
    {
        if (num < 2) return false;
        for (int i = 2; i <= Math.Sqrt(num); i++)
            if (num % i == 0)
                return false;
        return true;
    }

    static void Main()
    {
        Console.Write("لطفاً یک عدد زوج وارد کنید: ");
        int n = int.Parse(Console.ReadLine());

        if (n % 2 != 0 || n < 4)
        {
            Console.WriteLine("عدد باید زوج و بزرگتر یا مساوی 4 باشد.");
            return;
        }

        // پیدا کردن دو عدد اول که جمعشان برابر با n باشد
        for (int i = 2; i <= n / 2; i++)
        {
            int j = n - i;
            if (IsPrime(i) && IsPrime(j))
            {
                Console.WriteLine($"عددهای اول: {i} و {j}");
                return;
            }
        }

        Console.WriteLine("چنین عددهایی پیدا نشدند.");
    }
}

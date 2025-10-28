// tamrin 5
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
        Console.Write("لطفاً یک عدد فرد غیر اول وارد کنید: ");
        int n = int.Parse(Console.ReadLine());

        // بررسی فرد بودن و غیر اول بودن
        if (n % 2 == 0 || IsPrime(n))
        {
            Console.WriteLine("عدد باید فرد و غیر اول باشد.");
            return;
        }

        // پیدا کردن دو عدد اول a و b که a + (a * b) = n
        for (int a = 2; a < n; a++)
        {
            if (!IsPrime(a)) continue;

            int b = (n - a) / a;

            if ((a + a * b == n) && IsPrime(b))
            {
                Console.WriteLine($"عددهای اول: a = {a} و b = {b}");
                return;
            }
        }

        Console.WriteLine("چنین عددهایی پیدا نشدند.");
    }
}


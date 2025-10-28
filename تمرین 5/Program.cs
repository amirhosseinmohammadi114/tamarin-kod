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
        Console.Write("یک عدد صحیح وارد کنید: ");
        int n = int.Parse(Console.ReadLine());

        // تشخیص زوج یا فرد
        bool isEven = n % 2 == 0;
        Console.WriteLine(isEven ? "عدد زوج است." : "عدد فرد است.");

        // تشخیص اول بودن
        Console.WriteLine(IsPrime(n) ? "عدد اول است." : "عدد اول نیست.");

        // بررسی حدس گلدباخ برای اعداد زوج
        if (isEven && n > 2)
        {
            Console.WriteLine("بررسی حدس گلدباخ:");
            bool found = false;
            for (int i = 2; i <= n / 2; i++)
            {
                int j = n - i;
                if (IsPrime(i) && IsPrime(j))
                {
                    Console.WriteLine($"{n} = {i} + {j}");
                    found = true;
                    break;
                }
            }
            if (!found)
                Console.WriteLine("هیچ ترکیب دو عدد اول برای این عدد پیدا نشد.");
        }

        // بررسی حدس لموان برای اعداد فرد
        else if (!isEven && n > 5)
        {
            Console.WriteLine("بررسی حدس لموان:");
            bool found = false;
            for (int p = 2; p < n; p++)
            {
                if (!IsPrime(p)) continue;
                int q = (n - p) / 2;
                if ((p + 2 * q == n) && IsPrime(q))
                {
                    Console.WriteLine($"{n} = {p} + 2×{q}");
                    found = true;
                    break;
                }
            }
            if (!found)
                Console.WriteLine("هیچ ترکیب مطابق با حدس لموان پیدا نشد.");
        }
        else
        {
            Console.WriteLine("برای این عدد حدس گلدباخ یا لموان قابل بررسی نیست.");
        }
    }
}


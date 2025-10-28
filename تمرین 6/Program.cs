// tamrin 6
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
        Console.Write("عدد اول را وارد کنید (n): ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("عدد دوم را وارد کنید (m): ");
        int m = int.Parse(Console.ReadLine());

        // اطمینان از اینکه n کوچکتر از m است
        if (n > m)
        {
            int temp = n;
            n = m;
            m = temp;
        }

        Console.WriteLine($"\nاعداد اول بین {n} و {m}:");
        for (int i = n; i <= m; i++)
        {
            if (IsPrime(i))
                Console.Write(i + " ");
        }

        Console.WriteLine("\n\nبررسی حدس گلدباخ برای اعداد زوج:");
        for (int i = n; i <= m; i++)
        {
            if (i > 2 && i % 2 == 0)
            {
                for (int a = 2; a <= i / 2; a++)
                {
                    int b = i - a;
                    if (IsPrime(a) && IsPrime(b))
                    {
                        Console.WriteLine($"{i} = {a} + {b}");
                        break;
                    }
                }
            }
        }

        Console.WriteLine("\nبررسی حدس لموان برای اعداد فرد:");
        for (int i = n; i <= m; i++)
        {
            if (i > 5 && i % 2 != 0)
            {
                for (int p = 2; p < i; p++)
                {
                    if (!IsPrime(p)) continue;
                    int q = (i - p) / 2;
                    if ((p + 2 * q == i) && IsPrime(q))
                    {
                        Console.WriteLine($"{i} = {p} + 2×{q}");
                        break;
                    }
                }
            }
        }
    }
}


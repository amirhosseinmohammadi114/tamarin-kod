// tamrin 2 adade avval
// Amirhossein mohammadi

Console.WriteLine();

string input = Console.ReadLine();

int n = int.Parse(input);

bool isprime = true;

if (n < 2)
{
    isprime = false;

}
else
{
    for (int i = 2; i < n; i++)

    { if (n % i == 0)
       {
            isprime = false;
            break;
        }
    }
            
            
            
}

if (isprime)
{
Console.WriteLine("adad avval ast");
}
else
{
Console.WriteLine("adad avval nist");
}
using System;

class Program 
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int cifra1 = -1, cifra2 = -1;
        bool esteValid = true;
        while (n > 0)
        {
            int c = n % 10;
            n /= 10;
            if (c == cifra1 || c == cifra2) 
            {
                continue;
            }
            else if (cifra1 == -1)
            {
                cifra1 = c;
            }
            else if (cifra2 == -1)
            {
                cifra2 = c;
            }
            else
            {
                esteValid = false;
                break;
            }
        }
        if (esteValid)
        {
            Console.WriteLine("Numarul este format din maximum 2 cifre unice.");
        }
        else
        {
            Console.WriteLine("Numarul nu respecta regula.");
        }
    }   
}

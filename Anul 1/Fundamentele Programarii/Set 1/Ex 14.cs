using System;

class Program 
{
    static bool palindrom(int x) 
    {
        if (x < 0 || (x % 10 == 0 && x != 0)) 
        {
            return false;
        }

        int invers = 0;
        while (x > invers) 
        {
            invers = (invers * 10) + (x % 10);
            x /= 10;
        }
        
        return x == invers || x == invers / 10;
    }

    static void Main()
    {
        int numar = int.Parse(Console.ReadLine());
        if (palindrom(numar))
        {
            Console.WriteLine("Este palindrom.");   
        }
        else
        {
            Console.WriteLine("Nu este palindrom.");
        }
    }
}

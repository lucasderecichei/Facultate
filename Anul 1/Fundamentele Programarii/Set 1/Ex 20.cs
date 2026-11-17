using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int m = int.Parse(Console.ReadLine());
        int n = int.Parse(Console.ReadLine());
        int cat = m / n;
        int rest = m % n;
        Console.Write(cat + ",");
        List<int> resturi = new List<int>();
        List<int> zecimale = new List<int>();
        while (rest > 0)
        {
            if (resturi.Contains(rest))
            {
                break;
            }
            else
            {
                resturi.Add(rest);
                int D = rest * 10;
                int cifra = D / n;
                zecimale.Add(cifra);
                rest = D % n;
            }
        }
        if (rest == 0)
        {
            for (int i = 0; i < zecimale.Count; i++)
            {
                Console.Write(zecimale[i]);
            }
        }
        else
        {
            int pozitiePerioada = resturi.IndexOf(rest);
            for (int i = 0; i < zecimale.Count; i++)
            {
                if (i == pozitiePerioada)
                {
                    Console.Write("(");
                }
                Console.Write(zecimale[i]);
            }
            Console.Write(")");
        }
        Console.WriteLine(); 
    }
}

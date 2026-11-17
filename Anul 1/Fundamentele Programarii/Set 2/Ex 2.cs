using System;

class Program
{
    static void Main()
    {   
        int n = int.Parse(Console.ReadLine());
        int pozitive = 0;
        int negative = 0;
        int zero = 0;
        string[] valori = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        for(int i = 0; i < n; i++)
        {
            int j = int.Parse(valori[i]);
                if (j > 0)
                {
                    pozitive++;
                }
                else if (j < 0)
                {
                    negative++;
                }
                else
                {
                    zero++;
                }
            }
        Console.WriteLine(pozitive);
        Console.WriteLine(negative);
        Console.WriteLine(zero);
    }
}

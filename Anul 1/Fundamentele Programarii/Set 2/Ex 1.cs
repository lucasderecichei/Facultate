using System;

class Program
{
    static void Main()
    {   
        int n = int.Parse(Console.ReadLine());
        int contor = 0;
        string[] valori = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        for(int i = 0; i < n; i++)
        {
            int j = int.Parse(valori[i]);
                if (j % 2 == 0)
                {
                    contor ++;
                }
            }
        Console.WriteLine(contor);
    }
}

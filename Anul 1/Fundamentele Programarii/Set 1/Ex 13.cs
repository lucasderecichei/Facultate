using System;

class Program
{
    static int numarAni(int x)
    {
        if (x <= 0) 
            return 0;
        
        return (x / 4) - (x / 100) + (x / 400);
    }

    static void Main()
    {
        Console.Write("y1: ");
        int y1 = int.Parse(Console.ReadLine());

        Console.Write("y2: ");
        int y2 = int.Parse(Console.ReadLine());
        
        int anInceput = Math.Min(y1, y2);
        int anSfarsit = Math.Max(y1, y2);
        
        int aniBisectiTotali = numarAni(anSfarsit) - numarAni(anInceput - 1);

        Console.WriteLine($"Intre {anInceput} si {anSfarsit} sunt {aniBisectiTotali} ani bisecti.");
    }
}


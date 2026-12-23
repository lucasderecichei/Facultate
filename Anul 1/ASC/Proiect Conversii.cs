using System;

class Program
{
    static void Main()
    {
        Console.Write("Baza initiala (2-16): ");
        int b1 = int.Parse(Console.ReadLine());

        Console.Write("Baza finala (2-16): ");
        int b2 = int.Parse(Console.ReadLine());

        Console.Write("Numarul: ");
        string nr = Console.ReadLine();

        // verificam daca e negativ
        bool eNegativ = false;
        if (nr[0] == '-')
        {
            eNegativ = true;
            nr = nr.Substring(1); // scoatem minusul din fata
        }

        string parteIntreaga = nr;
        string parteZecimala = "";
        int pozitiePunct = nr.IndexOf('.');

        if (pozitiePunct != -1)
        {
            parteIntreaga = nr.Substring(0, pozitiePunct);
            parteZecimala = nr.Substring(pozitiePunct + 1);
        }

        int int10 = 0;
        for (int i = 0; i < parteIntreaga.Length; i++)
        {
            char c = parteIntreaga[i];
            int cifra = 0;

            if (c >= '0' && c <= '9')
                cifra = c - '0';
            else if (c >= 'A' && c <= 'F')
                cifra = c - 'A' + 10;
            else if (c >= 'a' && c <= 'f')
                cifra = c - 'a' + 10;

            int10 = int10 * b1 + cifra;
        }

        double zec10 = 0;
        double putere = 1.0 / b1;
        for (int i = 0; i < parteZecimala.Length; i++)
        {
            char c = parteZecimala[i];
            int cifra = 0;

            if (c >= '0' && c <= '9')
                cifra = c - '0';
            else if (c >= 'A' && c <= 'F')
                cifra = c - 'A' + 10;
            else if (c >= 'a' && c <= 'f')
                cifra = c - 'a' + 10;

            zec10 = zec10 + cifra * putere;
            putere = putere / b1;
        }

        string rezIntreg = "";
        if (int10 == 0)
        {
            rezIntreg = "0";
        }
        else
        {
            while (int10 > 0)
            {
                int rest = int10 % b2;
                char caracterRest;

                if (rest < 10)
                    caracterRest = (char)('0' + rest);
                else
                    caracterRest = (char)('A' + (rest - 10));

                rezIntreg = caracterRest + rezIntreg;
                int10 = int10 / b2;
            }
        }

        string rezZecimal = "";
        int k = 0;
        while (zec10 > 0 && k < 8)
        {
            zec10 = zec10 * b2;
            int parteInt = (int)zec10;
            char caracterCifra;

            if (parteInt < 10)
                caracterCifra = (char)('0' + parteInt);
            else
                caracterCifra = (char)('A' + (parteInt - 10));

            rezZecimal = rezZecimal + caracterCifra;
            zec10 = zec10 - parteInt;
            k++;
        }

        Console.Write("Rezultat: ");
        if (eNegativ == true)
        {
            Console.Write("-");
        }

        if (rezZecimal == "")
        {
            Console.WriteLine(rezIntreg);
        }
        else
        {
            Console.WriteLine(rezIntreg + "." + rezZecimal);
        }
    }
}

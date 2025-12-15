using System;
using System.Text;

class Program
{
    static void Main()
    {

        /*
         Console.Write("Zadej jméno: ");
        string j = Console.ReadLine();
        Console.WriteLine("Délka jména: " + j.Length);
        char[] a = j.ToCharArray();
        Array.Reverse(a);
        Console.WriteLine("Pozpátku: " + new string(a)); 
          */

        /*
         Console.WriteLine("\nZadej 5 čísel:");
        int[] p = new int[5];
        int s = 0, min = 9999, max = -9999;

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Číslo {i + 1}: ");
            p[i] = int.Parse(Console.ReadLine());
            s += p[i];
            if (p[i] < min) min = p[i];
            if (p[i] > max) max = p[i];
        }

        Console.Write("Zadaná čísla: ");
        foreach (int x in p) Console.Write(x + " ");
        Console.WriteLine($"\nSoučet: {s}, Minimum: {min}, Maximum: {max}");
         */

        /*
         Console.WriteLine("\nMatice 3x3:");
        int[,] m = new int[3, 3];
        int c = 1, d = 0;

        for (int i = 0; i < 3; i++)
            for (int k = 0; k < 3; k++)
            {
                m[i, k] = c++;
                Console.Write(m[i, k] + " ");
                if (i == k) d += m[i, k];
                if (k == 2) Console.WriteLine();
            }
         */




        /*
            List<int> l = new List<int>();

            Console.WriteLine("Zadej 5 čísel:");
            for (int i = 0; i < 5; i++)
                l.Add(int.Parse(Console.ReadLine()));

            Console.Write("Zadaná čísla: ");
            foreach (int x in l) Console.Write(x + " ");
            Console.WriteLine();

            Console.Write("Zadej číslo, které chceš odebrat: ");
            int o = int.Parse(Console.ReadLine());
            l.Remove(o);

            Console.Write("Po odebrání: ");
            foreach (int x in l) Console.Write(x + " ");
        */



        /*
        Console.Write("Načti větu: ");
        string v = Console.ReadLine();

        int sam = 0, male = 0, velke = 0;
        string s = "aeiouyAEIOUY";

        foreach (char c in v)
        {
            if (s.Contains(c)) sam++;
            if (char.IsLower(c)) male++;
            if (char.IsUpper(c)) velke++;
        }

        Console.WriteLine("Počet samohlásek: " + sam);
        Console.WriteLine("Počet malých písmen: " + male);
        Console.WriteLine("Počet velkých písmen: " + velke);
        */

        /*
        List<int> l = new List<int>() { 1, 2, 3, 4, 5 };

        StringBuilder sb = new StringBuilder();
        string jmeno = "Pedro";
        int soucet = 15;

        sb.AppendLine("Jméno: " + jmeno);
        sb.AppendLine("Součet pole: " + soucet);
        sb.AppendLine("Počet čísel v seznamu: " + l.Count);

        Console.WriteLine(sb);
        */
    }
}

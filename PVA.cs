using System;
using System.Collections.Generic;
using System.Threading;

// Štěpán Kvapil
//3.C1 PVA
//Catching game
class Program
{
    static void Main()
    {
        Console.CursorVisible = false;

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("=======================================");
        Console.WriteLine("           CATCHING GAME               ");
        Console.WriteLine("=======================================");
        Console.WriteLine("            Ovládání:                  ");
        Console.WriteLine("    šipka vlevo / A  –  pohyb doleva   ");
        Console.WriteLine("    šipka vpravo / D –  pohyb doprava  ");
        Console.WriteLine("                                       ");
        Console.WriteLine("  Chytej padajicí předměty košíkem.    ");
        Console.WriteLine("     Mas 3 zivoty. Hodne stesti!       ");
        Console.WriteLine("=======================================");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("  Stiskni libovolnou klavesu pro start...");
        Console.ReadKey(true);   

        int sirka = 40;
        int vyska = 20;

        int hracX = sirka / 2;
        int hracY = vyska - 1;

        int score = 0;
        int zivoty = 3;

        Random random = new Random();

        List<int> objektyX = new List<int>();
        List<int> objektyY = new List<int>();

        int pocitadlo = 0;

        while (zivoty > 0)
        {
            // OVLADANI
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A)
                {
                    if (hracX > 0)
                    {
                        hracX--;
                    }
                }

                if (key == ConsoleKey.RightArrow || key == ConsoleKey.D)
                {
                    if (hracX < sirka - 5)
                    {
                        hracX++;
                    }
                }
            }

            // OBTIZNOST
            int rychlostPadani = 12;
            int spawn = 30;

            if (score >= 10)
            {
                rychlostPadani = 10;
                spawn = 25;
            }

            if (score >= 20)
            {
                rychlostPadani = 8;
                spawn = 18;
            }

            if (score >= 35)
            {
                rychlostPadani = 6;
                spawn = 15;
            }

            // VYTVARENI OBJEKTU
            if (pocitadlo > 40) 
            {
                if (pocitadlo % spawn == 0)
                {
                    objektyX.Add(random.Next(sirka));
                    objektyY.Add(0);
                }
            }

            // PADANI
            if (pocitadlo % rychlostPadani == 0)
            {
                for (int i = 0; i < objektyY.Count; i++)
                {
                    objektyY[i]++;
                }
            }

            // KOLIZE A SMAZANI
            for (int i = objektyX.Count - 1; i >= 0; i--)
            {
                if (objektyY[i] == hracY)
                {
                    if (objektyX[i] >= hracX &&
                        objektyX[i] < hracX + 5)
                    {
                        score++;

                        objektyX.RemoveAt(i);
                        objektyY.RemoveAt(i);

                        continue;
                    }
                }

                if (objektyY[i] >= vyska)
                {
                    zivoty--;

                    objektyX.RemoveAt(i);
                    objektyY.RemoveAt(i);
                }
            }

            // LEVEL
            int level = 1;

            if (score >= 10) level = 2;
            if (score >= 20) level = 3;
            if (score >= 35) level = 4;

            // VYKRESLENI
            Console.SetCursorPosition(0, 0);

            Console.WriteLine(
                ("Skore: " + score +
                "   Zivoty: " + zivoty +
                "   Level: " + level).PadRight(60));

            Console.WriteLine("+" + new string('-', sirka) + "+");

            for (int y = 0; y < vyska; y++)
            {
                Console.Write("|");

                for (int x = 0; x < sirka; x++)
                {
                    char znak = ' ';

                    for (int i = 0; i < objektyX.Count; i++)
                    {
                        if (objektyX[i] == x &&
                            objektyY[i] == y)
                        {
                            znak = '*';
                        }
                    }

                    if (y == hracY &&
                        x >= hracX &&
                        x < hracX + 5)
                    {
                        znak = '=';
                    }

                    Console.Write(znak);
                }

                Console.WriteLine("|");
            }

            Console.WriteLine("+" + new string('-', sirka) + "+");

            Thread.Sleep(30);
            pocitadlo++;
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("==================================");
        Console.WriteLine("          GAME OVER");
        Console.WriteLine("==================================");
        Console.WriteLine();
        Console.ForegroundColor= ConsoleColor.Magenta;
        Console.WriteLine("Tvoje skore: " + score);
        Console.WriteLine();
        Console.ResetColor();
        Console.WriteLine("Stiskni libovolnou klavesu...");
        Console.ReadKey();
    }
}
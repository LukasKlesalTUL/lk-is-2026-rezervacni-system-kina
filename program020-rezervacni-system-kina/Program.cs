using System;
using System.Text;

namespace RezervacniSystemKina
{
    class Program
    {
        const int PocetRad = 8;
        const int PocetSedadel = 10;
        const int CenaKlasik = 200;
        const int CenaVip = 350;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int[,] sal = new int[PocetRad, PocetSedadel];
            VygenerujSal(sal, 30);

            bool programBezi = true;

            while (programBezi)
            {
                Console.Clear();
                VypisHlavicku();
                VykresliSal(sal);
                VypisMenu();

                int volba = NactiCisloVRozsahu("Zadejte volbu (1-5): ", 1, 5);

                switch (volba)
                {
                    case 1:
                    case 2:
                    case 3:
                        VypisZpravu("Tato funkce bude doplněna v další etapě.", ConsoleColor.Yellow);
                        break;
                    case 4:
                        VygenerujSal(sal, 30);
                        VypisZpravu("Bylo vygenerováno nové promítání.", ConsoleColor.Cyan);
                        break;
                    case 5:
                        programBezi = false;
                        VypisZpravu("Děkujeme za využití rezervačního systému. Na shledanou!", ConsoleColor.Green);
                        break;
                }

                if (programBezi)
                {
                    Console.WriteLine("\nStiskněte libovolnou klávesu pro návrat do menu...");
                    Console.ReadKey();
                }
            }
        }

        static void VypisHlavicku()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==========================================");
            Console.WriteLine("         REZERVAČNÍ SYSTÉM KINA           ");
            Console.WriteLine("==========================================\n");
            Console.ResetColor();
        }

        static void VygenerujSal(int[,] sal, int procentoObsazeni)
        {
            Random nahoda = new Random();
            for (int r = 0; r < sal.GetLength(0); r++)
            {
                for (int s = 0; s < sal.GetLength(1); s++)
                {
                    sal[r, s] = (nahoda.Next(0, 100) < procentoObsazeni) ? 1 : 0;
                }
            }
        }

        static void VykresliSal(int[,] sal)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("          [========= PLÁTNO =========]\n");
            Console.ResetColor();

            Console.Write("        ");
            for (int s = 1; s <= sal.GetLength(1); s++)
            {
                Console.Write($"{s,3} ");
            }
            Console.WriteLine();

            for (int r = 0; r < sal.GetLength(0); r++)
            {
                bool jeVipRada = (r == sal.GetLength(0) - 1);

                if (jeVipRada)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"Řada {r + 1}*: ");
                }
                else
                {
                    Console.ResetColor();
                    Console.Write($"Řada {r + 1}:  ");
                }

                for (int s = 0; s < sal.GetLength(1); s++)
                {
                    int stav = sal[r, s];
                    if (stav == 0)
                    {
                        Console.ForegroundColor = jeVipRada ? ConsoleColor.Yellow : ConsoleColor.Green;
                        Console.Write("[ ] ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("[X] ");
                    }
                }
                Console.ResetColor();
                Console.WriteLine();
            }

            Console.WriteLine("\nLegenda:");
            Console.ForegroundColor = ConsoleColor.Green; Console.Write("[ ] "); Console.ResetColor();
            Console.Write($"Volné ({CenaKlasik} Kč)   ");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("[ ] "); Console.ResetColor();
            Console.WriteLine($"Volné VIP – řada {PocetRad}* ({CenaVip} Kč)");
            Console.ForegroundColor = ConsoleColor.Red; Console.Write("[X] "); Console.ResetColor();
            Console.WriteLine("Obsazené\n");
        }

        static void VypisMenu()
        {
            Console.WriteLine("---------------- MENU ----------------");
            Console.WriteLine("[1] Rezervovat sedadlo (připravuje se)");
            Console.WriteLine("[2] Zrušit moji rezervaci (připravuje se)");
            Console.WriteLine("[3] Zobrazit statistiky (připravuje se)");
            Console.WriteLine("[4] Nové promítání (vygenerovat nový sál)");
            Console.WriteLine("[5] Konec programu");
            Console.WriteLine("--------------------------------------");
        }

        static int NactiCisloVRozsahu(string vyzva, int min, int max)
        {
            int cislo;
            while (true)
            {
                Console.Write(vyzva);
                if (int.TryParse(Console.ReadLine(), out cislo) && cislo >= min && cislo <= max)
                {
                    return cislo;
                }
                VypisZpravu($"Chyba! Zadejte prosím celé číslo v rozsahu {min} až {max}.", ConsoleColor.Red);
            }
        }

        static void VypisZpravu(string text, ConsoleColor barva)
        {
            Console.ForegroundColor = barva;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
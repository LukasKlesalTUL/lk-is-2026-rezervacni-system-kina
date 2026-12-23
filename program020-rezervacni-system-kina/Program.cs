using System;
using System.Text;

namespace RezervacniSystemKina
{
    class Program
    {
        // Konstanty pro velikost sálu a ceny vstupenek (snadná úprava na jednom místě)
        const int PocetRad = 8;
        const int PocetSedadel = 10;
        const int CenaKlasik = 200;
        const int CenaVip = 350;

        // Stavy sedadel v 2D poli:
        // 0 = volné sedadlo
        // 1 = obsazené jiným divákem (nelze zrušit)
        // 2 = rezervované uživatelem (lze zrušit)

        static void Main(string[] args)
        {
            // Zajištění správného zobrazení české diakritiky v konzoli
            Console.OutputEncoding = Encoding.UTF8;

            // Vytvoření 2D pole reprezentujícího kinosál
            int[,] sal = new int[PocetRad, PocetSedadel];

            // Počáteční vygenerování náhodné obsazenosti (30 % šance na obsazení)
            VygenerujSal(sal, 30);

            bool programBezi = true;

            // Hlavní smyčka programu – umožňuje opakované akce bez ukončení aplikace
            while (programBezi)
            {
                Console.Clear();
                VypisHlavicku();
                VykresliSal(sal);
                VypisMenu();

                // Bezpečné načtení volby z menu (1 až 5)
                int volba = NactiCisloVRozsahu("Zadejte volbu (1-5): ", 1, 5);

                switch (volba)
                {
                    case 1:
                        RezervujSedadlo(sal);
                        break;
                    case 2:
                        ZrusRezervaci(sal);
                        break;
                    case 3:
                        ZobrazStatistiky(sal);
                        break;
                    case 4:
                        VygenerujSal(sal, 30);
                        VypisZpravu("Bylo vygenerováno nové promítání s novou obsazeností.", ConsoleColor.Cyan);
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

        /// <summary>
        /// Vypíše barevný název aplikace.
        /// </summary>
        static void VypisHlavicku()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("==========================================");
            Console.WriteLine("         REZERVAČNÍ SYSTÉM KINA           ");
            Console.WriteLine("==========================================\n");
            Console.ResetColor();
        }

        /// <summary>
        /// Vyplní 2D pole náhodnou počáteční obsazeností podle zadaného procenta.
        /// </summary>
        static void VygenerujSal(int[,] sal, int procentoObsazeni)
        {
            Random nahoda = new Random();

            for (int r = 0; r < sal.GetLength(0); r++)
            {
                for (int s = 0; s < sal.GetLength(1); s++)
                {
                    // Číslo 0 až 99: pokud je menší než procentoObsazeni, sedadlo je obsazené (1)
                    if (nahoda.Next(0, 100) < procentoObsazeni)
                    {
                        sal[r, s] = 1;
                    }
                    else
                    {
                        sal[r, s] = 0;
                    }
                }
            }
        }

        /// <summary>
        /// Vykreslí plánek kinosálu s barevným odlišením volných, VIP, obsazených a vlastních sedadel.
        /// </summary>
        static void VykresliSal(int[,] sal)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("          [========= PLÁTNO =========]\n");
            Console.ResetColor();

            // Hlavička se sloupci (čísla sedadel 1 až 10)
            Console.Write("        ");
            for (int s = 1; s <= sal.GetLength(1); s++)
            {
                Console.Write($"{s,3} ");
            }
            Console.WriteLine();

            // Výpis jednotlivých řad
            for (int r = 0; r < sal.GetLength(0); r++)
            {
                bool jeVipRada = (r == sal.GetLength(0) - 1);

                // Označení řady vlevo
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

                // Výpis sedadel v dané řadě
                for (int s = 0; s < sal.GetLength(1); s++)
                {
                    int stav = sal[r, s];

                    if (stav == 0) // Volné
                    {
                        Console.ForegroundColor = jeVipRada ? ConsoleColor.Yellow : ConsoleColor.Green;
                        Console.Write("[ ] ");
                    }
                    else if (stav == 1) // Obsazené jiným divákem
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("[X] ");
                    }
                    else if (stav == 2) // Rezervované uživatelem
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("[M] ");
                    }
                }
                Console.ResetColor();
                Console.WriteLine();
            }

            // Legenda pod sálem
            Console.WriteLine("\nLegenda:");
            Console.ForegroundColor = ConsoleColor.Green; Console.Write("[ ] "); Console.ResetColor();
            Console.Write($"Volné ({CenaKlasik} Kč)   ");

            Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("[ ] "); Console.ResetColor();
            Console.WriteLine($"Volné VIP – řada {PocetRad}* ({CenaVip} Kč)");

            Console.ForegroundColor = ConsoleColor.Red; Console.Write("[X] "); Console.ResetColor();
            Console.Write("Obsazené          ");

            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("[M] "); Console.ResetColor();
            Console.WriteLine("Vaše rezervace\n");
        }

        /// <summary>
        /// Vypíše hlavní nabídku akcí.
        /// </summary>
        static void VypisMenu()
        {
            Console.WriteLine("---------------- MENU ----------------");
            Console.WriteLine("[1] Rezervovat sedadlo");
            Console.WriteLine("[2] Zrušit moji rezervaci");
            Console.WriteLine("[3] Zobrazit statistiky a tržby");
            Console.WriteLine("[4] Nové promítání (vygenerovat nový sál)");
            Console.WriteLine("[5] Konec programu");
            Console.WriteLine("--------------------------------------");
        }

        /// <summary>
        /// Zpracuje rezervaci jednoho sedadla vybraného uživatelem.
        /// </summary>
        static void RezervujSedadlo(int[,] sal)
        {
            Console.WriteLine("\n--- REZERVACE SEDADLA ---");
            int rada = NactiCisloVRozsahu($"Zadejte číslo řady (1-{PocetRad}): ", 1, PocetRad) - 1;
            int sedadlo = NactiCisloVRozsahu($"Zadejte číslo sedadla (1-{PocetSedadel}): ", 1, PocetSedadel) - 1;

            if (sal[rada, sedadlo] == 0)
            {
                sal[rada, sedadlo] = 2; // Označíme jako vlastní rezervaci
                int cena = (rada == PocetRad - 1) ? CenaVip : CenaKlasik;
                VypisZpravu($"Sedadlo (řada {rada + 1}, místo {sedadlo + 1}) bylo úspěšně rezervováno. Cena: {cena} Kč.", ConsoleColor.Green);
            }
            else if (sal[rada, sedadlo] == 2)
            {
                VypisZpravu("Toto sedadlo už máte rezervované vy.", ConsoleColor.Yellow);
            }
            else
            {
                VypisZpravu("Toto sedadlo je již obsazené jiným divákem.", ConsoleColor.Red);
            }
        }

        /// <summary>
        /// Zruší rezervaci, pokud patří uživateli (stav 2).
        /// </summary>
        static void ZrusRezervaci(int[,] sal)
        {
            Console.WriteLine("\n--- ZRUŠENÍ REZERVACE ---");
            int rada = NactiCisloVRozsahu($"Zadejte číslo řady (1-{PocetRad}): ", 1, PocetRad) - 1;
            int sedadlo = NactiCisloVRozsahu($"Zadejte číslo sedadla (1-{PocetSedadel}): ", 1, PocetSedadel) - 1;

            if (sal[rada, sedadlo] == 2)
            {
                sal[rada, sedadlo] = 0; // Uvolníme sedadlo zpět na volné
                VypisZpravu($"Vaše rezervace sedadla (řada {rada + 1}, místo {sedadlo + 1}) byla zrušena.", ConsoleColor.Green);
            }
            else if (sal[rada, sedadlo] == 1)
            {
                VypisZpravu("Nelze zrušit – toto sedadlo rezervoval jiný divák.", ConsoleColor.Red);
            }
            else
            {
                VypisZpravu("Toto sedadlo je volné, není co rušit.", ConsoleColor.Yellow);
            }
        }

        /// <summary>
        /// Spočítá a zobrazí statistiky obsazenosti, celkovou tržbu kina a cenu uživatelových lístků.
        /// </summary>
        static void ZobrazStatistiky(int[,] sal)
        {
            int celkemSedadel = sal.GetLength(0) * sal.GetLength(1);
            int obsazenoCelkem = 0;
            int mojeRezervace = 0;
            int celkovaTrzba = 0;
            int mojeCena = 0;

            for (int r = 0; r < sal.GetLength(0); r++)
            {
                bool jeVip = (r == sal.GetLength(0) - 1);
                int cenaSedadla = jeVip ? CenaVip : CenaKlasik;

                for (int s = 0; s < sal.GetLength(1); s++)
                {
                    if (sal[r, s] == 1 || sal[r, s] == 2)
                    {
                        obsazenoCelkem++;
                        celkovaTrzba += cenaSedadla;

                        if (sal[r, s] == 2)
                        {
                            mojeRezervace++;
                            mojeCena += cenaSedadla;
                        }
                    }
                }
            }

            int volno = celkemSedadel - obsazenoCelkem;
            double procentoObsazenosti = (double)obsazenoCelkem / celkemSedadel * 100;

            Console.WriteLine("\n--- STATISTIKY A TRŽBY ---");
            Console.WriteLine($"Kapacita sálu:      {celkemSedadel} sedadel");
            Console.WriteLine($"Volných míst:       {volno}");
            Console.WriteLine($"Obsazených míst:    {obsazenoCelkem} ({procentoObsazenosti:F1} %)");
            Console.WriteLine($"Celková tržba kina: {celkovaTrzba} Kč");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\nVaše rezervace:     {mojeRezervace} ks (k úhradě: {mojeCena} Kč)");
            Console.ResetColor();
        }

        /// <summary>
        /// Opakovaně žádá uživatele o celé číslo v daném rozsahu. Ošetřuje neplatné vstupy pomocí TryParse.
        /// </summary>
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

        /// <summary>
        /// Pomocná metoda pro barevný výpis stavové zprávy.
        /// </summary>
        static void VypisZpravu(string text, ConsoleColor barva)
        {
            Console.ForegroundColor = barva;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
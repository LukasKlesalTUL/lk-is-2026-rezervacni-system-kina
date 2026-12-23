Console.OutputEncoding = System.Text.Encoding.UTF8;

int pocetRad = 8;
int pocetSedadel = 10;
int cenaKlasik = 200;
int cenaVip = 350;

// 0 = volné, 1 = obsazené jiným divákem, 2 = moje rezervace
int[,] sal = new int[pocetRad, pocetSedadel];
Random rnd = new Random();

// Vygenerování počáteční obsazenosti (30 % šance na obsazení)
for (int r = 0; r < pocetRad; r++)
{
    for (int s = 0; s < pocetSedadel; s++)
    {
        if (rnd.Next(0, 100) < 30)
            sal[r, s] = 1;
        else
            sal[r, s] = 0;
    }
}

int volba = 0;

while (volba != 5)
{
    Console.Clear();

    // Hlavička
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("*************************************************");
    Console.WriteLine("************ Rezervační systém kina *************");
    Console.WriteLine("*************************************************");
    Console.ResetColor();
    Console.WriteLine();

    // Vykreslení plátna a čísel sedadel
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("          [========= PLÁTNO =========]");
    Console.WriteLine();
    Console.ResetColor();

    Console.Write("        ");
    for (int s = 1; s <= pocetSedadel; s++)
    {
        if (s < 10)
            Console.Write($"  {s} ");
        else
            Console.Write($" {s} ");
    }
    Console.WriteLine();

    // Vykreslení jednotlivých řad a sedadel
    for (int r = 0; r < pocetRad; r++)
    {
        bool jeVipRada = (r == pocetRad - 1);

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

        for (int s = 0; s < pocetSedadel; s++)
        {
            if (sal[r, s] == 0)
            {
                if (jeVipRada)
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else
                    Console.ForegroundColor = ConsoleColor.Green;

                Console.Write("[ ] ");
            }
            else if (sal[r, s] == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("[X] ");
            }
            else if (sal[r, s] == 2)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("[M] ");
            }
        }

        Console.ResetColor();
        Console.WriteLine();
    }

    // Legenda
    Console.WriteLine();
    Console.WriteLine("Legenda:");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("[ ] ");
    Console.ResetColor();
    Console.Write($"Volné ({cenaKlasik} Kč)   ");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("[ ] ");
    Console.ResetColor();
    Console.WriteLine($"Volné VIP – řada {pocetRad}* ({cenaVip} Kč)");

    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write("[X] ");
    Console.ResetColor();
    Console.Write("Obsazené          ");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("[M] ");
    Console.ResetColor();
    Console.WriteLine("Vaše rezervace");

    // Menu
    Console.WriteLine();
    Console.WriteLine("=================================================");
    Console.WriteLine("[1] Rezervovat sedadlo");
    Console.WriteLine("[2] Zrušit moji rezervaci");
    Console.WriteLine("[3] Zobrazit statistiky a tržby");
    Console.WriteLine("[4] Nové promítání (vygenerovat nový sál)");
    Console.WriteLine("[5] Konec programu");
    Console.WriteLine("=================================================");

    // Načtení volby (1 až 5)
    Console.Write("Zadejte volbu (1-5): ");
    while (!int.TryParse(Console.ReadLine(), out volba) || volba < 1 || volba > 5)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Neplatná volba. Zadejte číslo od 1 do 5: ");
        Console.ResetColor();
    }

    // 1. Rezervace sedadla
    if (volba == 1)
    {
        Console.WriteLine();
        Console.WriteLine("--- REZERVACE SEDADLA ---");

        int rada;
        Console.Write($"Zadejte číslo řady (1-{pocetRad}): ");
        while (!int.TryParse(Console.ReadLine(), out rada) || rada < 1 || rada > pocetRad)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Neplatná řada. Zadejte číslo od 1 do {pocetRad}: ");
            Console.ResetColor();
        }

        int sedadlo;
        Console.Write($"Zadejte číslo sedadla (1-{pocetSedadel}): ");
        while (!int.TryParse(Console.ReadLine(), out sedadlo) || sedadlo < 1 || sedadlo > pocetSedadel)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Neplatné sedadlo. Zadejte číslo od 1 do {pocetSedadel}: ");
            Console.ResetColor();
        }

        if (sal[rada - 1, sedadlo - 1] == 0)
        {
            sal[rada - 1, sedadlo - 1] = 2;

            int cena;
            if (rada == pocetRad)
                cena = cenaVip;
            else
                cena = cenaKlasik;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Sedadlo (řada {rada}, místo {sedadlo}) bylo rezervováno. Cena: {cena} Kč.");
            Console.ResetColor();
        }
        else if (sal[rada - 1, sedadlo - 1] == 2)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Toto sedadlo už máte rezervované vy.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Toto sedadlo je už obsazené jiným divákem.");
            Console.ResetColor();
        }
    }
    // 2. Zrušení vlastní rezervace
    else if (volba == 2)
    {
        Console.WriteLine();
        Console.WriteLine("--- ZRUŠENÍ REZERVACE ---");

        int rada;
        Console.Write($"Zadejte číslo řady (1-{pocetRad}): ");
        while (!int.TryParse(Console.ReadLine(), out rada) || rada < 1 || rada > pocetRad)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Neplatná řada. Zadejte číslo od 1 do {pocetRad}: ");
            Console.ResetColor();
        }

        int sedadlo;
        Console.Write($"Zadejte číslo sedadla (1-{pocetSedadel}): ");
        while (!int.TryParse(Console.ReadLine(), out sedadlo) || sedadlo < 1 || sedadlo > pocetSedadel)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Neplatné sedadlo. Zadejte číslo od 1 do {pocetSedadel}: ");
            Console.ResetColor();
        }

        if (sal[rada - 1, sedadlo - 1] == 2)
        {
            sal[rada - 1, sedadlo - 1] = 0;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Rezervace sedadla (řada {rada}, místo {sedadlo}) byla zrušena.");
            Console.ResetColor();
        }
        else if (sal[rada - 1, sedadlo - 1] == 1)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nelze zrušit – toto sedadlo obsadil jiný divák.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Toto sedadlo je volné, není co rušit.");
            Console.ResetColor();
        }
    }
    // 3. Statistiky a tržby
    else if (volba == 3)
    {
        int celkemSedadel = pocetRad * pocetSedadel;
        int obsazeno = 0;
        int mojeRezervace = 0;
        int celkovaTrzba = 0;
        int mojeCena = 0;

        for (int r = 0; r < pocetRad; r++)
        {
            int cenaSedadla;
            if (r == pocetRad - 1)
                cenaSedadla = cenaVip;
            else
                cenaSedadla = cenaKlasik;

            for (int s = 0; s < pocetSedadel; s++)
            {
                if (sal[r, s] == 1 || sal[r, s] == 2)
                {
                    obsazeno++;
                    celkovaTrzba += cenaSedadla;

                    if (sal[r, s] == 2)
                    {
                        mojeRezervace++;
                        mojeCena += cenaSedadla;
                    }
                }
            }
        }

        int volno = celkemSedadel - obsazeno;
        double procento = (double)obsazeno / celkemSedadel * 100;

        Console.WriteLine();
        Console.WriteLine("--- STATISTIKY A TRŽBY ---");
        Console.WriteLine($"Kapacita sálu:      {celkemSedadel} sedadel");
        Console.WriteLine($"Volných míst:       {volno}");
        Console.WriteLine($"Obsazených míst:    {obsazeno} ({procento:F1} %)");
        Console.WriteLine($"Celková tržba kina: {celkovaTrzba} Kč");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine($"Vaše rezervace:     {mojeRezervace} ks (k úhradě: {mojeCena} Kč)");
        Console.ResetColor();
    }
    // 4. Nové promítání
    else if (volba == 4)
    {
        for (int r = 0; r < pocetRad; r++)
        {
            for (int s = 0; s < pocetSedadel; s++)
            {
                if (rnd.Next(0, 100) < 30)
                    sal[r, s] = 1;
                else
                    sal[r, s] = 0;
            }
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Vygenerováno nové promítání s novou obsazeností.");
        Console.ResetColor();
    }
    // 5. Konec
    else if (volba == 5)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Program ukončen.");
        Console.ResetColor();
    }

    if (volba != 5)
    {
        Console.WriteLine();
        Console.Write("Pro návrat do menu stiskněte Enter...");
        Console.ReadLine();
    }
}
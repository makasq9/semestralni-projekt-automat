string again = "a";

// 1D pole pro názvy, ceny nápojů a mince v automatu (od největší po nejmenší)
string[] napoje = { "Espresso", "Cappuccino", "Latte Macchiato", "Horká čokoláda" };
int[] ceny = { 35, 45, 55, 40 };
int[] povoleneMince = { 50, 20, 10, 5, 2, 1 };
int[] pocetMinci = { 2, 5, 5, 5, 5, 10 }; // Počáteční zásoba mincí v mincovníku

while (again.ToLower() == "a")
{
    Console.Clear();

    // Hlavička programu
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("============================================");
    Console.WriteLine("        SIMULÁTOR NÁPOJOVÉHO AUTOMATU       ");
    Console.WriteLine("              Maksym Yatsenko               ");
    Console.WriteLine("============================================");
    Console.ResetColor();
    Console.WriteLine();

    // Výpis menu nápojů
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Nabídka nápojů:");
    Console.ResetColor();

    for (int i = 0; i < napoje.Length; i++)
    {
        Console.WriteLine($"  {i + 1}. {napoje[i],-20} {ceny[i]} Kč");
    }
    Console.WriteLine();

    // Výběr nápoje
    Console.Write($"Vyberte číslo nápoje (1–{napoje.Length}): ");
    int volba;
    while (!int.TryParse(Console.ReadLine(), out volba) || volba < 1 || volba > napoje.Length)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"Neplatná volba! Zadejte číslo od 1 do {napoje.Length}: ");
        Console.ResetColor();
    }

    int indexNapoje = volba - 1;
    string vybranyNapoj = napoje[indexNapoje];
    int cenaNapoje = ceny[indexNapoje];

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Vybrali jste: {vybranyNapoj} (cena: {cenaNapoje} Kč)");
    Console.ResetColor();
    Console.WriteLine("Povolené mince: 1, 2, 5, 10, 20, 50 Kč (zadejte 0 pro zrušení)");
    Console.WriteLine();

    // Platba mincemi a evidence mincí vložených během této objednávky
    int vlozeno = 0;
    bool zruseno = false;
    int[] vlozeneMince = new int[povoleneMince.Length];

    while (vlozeno < cenaNapoje)
    {
        int zbyva = cenaNapoje - vlozeno;
        Console.Write($"Vloženo: {vlozeno} Kč | Zbývá zaplatit: {zbyva} Kč -> Vložte minci: ");

        int mince;
        while (!int.TryParse(Console.ReadLine(), out mince))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Nezadali jste celé číslo! Vložte minci znovu (nebo 0 pro zrušení): ");
            Console.ResetColor();
        }

        // Zrušení objednávky
        if (mince == 0)
        {
            zruseno = true;
            break;
        }

        // Hledání indexu mince v poli povoleneMince
        int indexMince = -1;
        for (int i = 0; i < povoleneMince.Length; i++)
        {
            if (povoleneMince[i] == mince)
            {
                indexMince = i;
                break;
            }
        }

        if (indexMince != -1)
        {
            vlozeno += mince;
            vlozeneMince[indexMince]++;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Automat tuto minci nepřijímá! Použijte 1, 2, 5, 10, 20 nebo 50 Kč.");
            Console.ResetColor();
        }
    }

    // Výsledek objednávky a výpočet vrácení mincí z mincovníku
    Console.WriteLine();
    if (zruseno)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Objednávka zrušena. Vracím vloženou částku: {vlozeno} Kč.");
        Console.ResetColor();
    }
    else
    {
        int vraceni = vlozeno - cenaNapoje;
        int[] vraceneMince = new int[povoleneMince.Length];
        int zbyvaVratit = vraceni;

        // Skládání vrácení od největší mince po nejmenší podle dostupných zásob
        for (int i = 0; i < povoleneMince.Length; i++)
        {
            int dostupne = pocetMinci[i] + vlozeneMince[i];
            while (zbyvaVratit >= povoleneMince[i] && dostupne > 0)
            {
                zbyvaVratit -= povoleneMince[i];
                dostupne--;
                vraceneMince[i]++;
            }
        }

        if (zbyvaVratit > 0)
        {
            // Automat nemá dostatek drobných na přesné vrácení
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Automat nemá dostatek drobných na vrácení!");
            Console.WriteLine($"Objednávka zrušena, vracím vloženou částku: {vlozeno} Kč.");
            Console.ResetColor();
        }
        else
        {
            // Aktualizace stavu mincovníku (přičteme vložené a odečteme vrácené mince)
            for (int i = 0; i < povoleneMince.Length; i++)
            {
                pocetMinci[i] = pocetMinci[i] + vlozeneMince[i] - vraceneMince[i];
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Připravuji nápoj: {vybranyNapoj}...");
            Console.WriteLine("Nápoj je hotový! Dobrou chuť.");

            if (vraceni > 0)
            {
                Console.WriteLine($"Vracím přeplatek {vraceni} Kč v mincích:");
                for (int i = 0; i < povoleneMince.Length; i++)
                {
                    if (vraceneMince[i] > 0)
                    {
                        Console.WriteLine($"  {vraceneMince[i]}x {povoleneMince[i]} Kč");
                    }
                }
            }
            Console.ResetColor();
        }
    }

    // Informační přehled mincí v mincovníku (pro kontrolu běhu)
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.Write("Mincovník: ");
    for (int i = 0; i < povoleneMince.Length; i++)
    {
        Console.Write($"{povoleneMince[i]}Kč:{pocetMinci[i]}ks  ");
    }
    Console.WriteLine();
    Console.ResetColor();

    // Dotaz na opakování programu
    Console.WriteLine("============================================");
    Console.Write("Chcete program spustit znovu? (a = ano, jiná klávesa = konec): ");
    again = Console.ReadLine() ?? "";
}
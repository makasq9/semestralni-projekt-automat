// Krok 1: Základní kostra programu, menu nápojů a opakování běhu

string again = "a";

// 1D pole pro názvy a ceny nápojů (index 0 = první nápoj, index 1 = druhý atd.)
string[] napoje = { "Espresso", "Cappuccino", "Latte Macchiato", "Horká čokoláda" };
int[] ceny = { 35, 45, 55, 40 };

while (again.ToLower() == "a")
{
    Console.Clear();

    // Barevná hlavička programu
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("============================================");
    Console.WriteLine("        SIMULÁTOR NÁPOJOVÉHO AUTOMATU       ");
    Console.WriteLine("              Maksym Yatsenko               ");
    Console.WriteLine("============================================");
    Console.ResetColor();
    Console.WriteLine();

    // Výpis menu nápojů pomocí cyklu for
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Nabídka nápojů:");
    Console.ResetColor();

    for (int i = 0; i < napoje.Length; i++)
    {
        // {napoje[i],-20} zarovná text doleva na šířku 20 znaků, aby ceny byly pod sebou
        Console.WriteLine($"  {i + 1}. {napoje[i],-20} {ceny[i]} Kč");
    }
    Console.WriteLine();

    // Výběr nápoje s kontrolou vstupu (TryParse + kontrola rozsahu)
    Console.Write($"Vyberte číslo nápoje (1–{napoje.Length}): ");
    int volba;
    while (!int.TryParse(Console.ReadLine(), out volba) || volba < 1 || volba > napoje.Length)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write($"Neplatná volba! Zadejte číslo od 1 do {napoje.Length}: ");
        Console.ResetColor();
    }

    // Uživatel zadává 1 až 4, ale pole v C# začíná od 0, proto odečteme 1
    int indexNapoje = volba - 1;

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Vybrali jste: {napoje[indexNapoje]} (cena: {ceny[indexNapoje]} Kč)");
    Console.ResetColor();

    // Dotaz na opakování programu
    Console.WriteLine();
    Console.WriteLine("============================================");
    Console.Write("Chcete program spustit znovu? (a = ano, jiná klávesa = konec): ");
    again = Console.ReadLine() ?? "";
}
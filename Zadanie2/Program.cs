
const int maxZdrowieGracza = 100;
int zdrowieGracza = maxZdrowieGracza;
int zdrowiePotwora = 50;

const int minAtakGracza = 10;
const int maxAtakGracza = 20;
const int minAtakPotwora = 25;
const int maxAtakPotwora = 40;

const int maxMikstur = 2;
const int leczenieMikstury = 25;

int wykorzystaneMikstury = 0;
bool ucieczka = false;

Random random = new Random();

Console.WriteLine("=== WALKA Z GOBLINEM ===");

while (zdrowieGracza > 0 && zdrowiePotwora > 0 && !ucieczka)
{
    int wybor = WybierzAkcje(wykorzystaneMikstury);

    if (wybor == 3)
    {
        ucieczka = true;
        break;
    }
    else if (wybor == 2)
    {
        int poprzednieZdrowie = zdrowieGracza;

        zdrowieGracza = Math.Min(
            maxZdrowieGracza, zdrowieGracza + leczenieMikstury);

        wykorzystaneMikstury++;

        Console.WriteLine($"Gracz wypił miksturę i odzyskał {zdrowieGracza - poprzednieZdrowie} HP.");
        Console.WriteLine($"Zdrowie gracza: {zdrowieGracza}/{maxZdrowieGracza} HP.");
    }
    else
    {
        zdrowiePotwora = WykonajAtak(
            zdrowiePotwora, minAtakGracza, maxAtakGracza, "Gracz", random);
    }

    if (zdrowiePotwora > 0)
    {
        zdrowieGracza = WykonajAtak(
            zdrowieGracza, minAtakPotwora, maxAtakPotwora, "Goblin", random);
    }

    WyswietlStanWalki(zdrowieGracza, zdrowiePotwora);
}

if (ucieczka)
{
    Console.WriteLine("Gracz uciekł z walki!");
}
else if (zdrowiePotwora == 0)
{
    Console.WriteLine("ZWYCIĘSTWO! Pokonałeś goblina!");
}
else
{
    Console.WriteLine("PORAŻKA! GAME OVER!");
}

static int WybierzAkcje(int wykorzystaneMikstury)
{
    int wybor;
    bool poprawnyWybor;

    do
    {
        Console.WriteLine();
        Console.WriteLine("[1] Atak mieczem");
        Console.WriteLine($"[2] Mikstura (+25 HP, pozostało: {maxMikstur - wykorzystaneMikstury})");
        Console.WriteLine("[3] Ucieczka");
        Console.Write("Wybierz akcję: ");

        poprawnyWybor = int.TryParse(Console.ReadLine(), out wybor)
            && wybor >= 1 && wybor <= 3;

        if (!poprawnyWybor)
        {
            Console.WriteLine("Nieprawidłowy wybór. Wybierz 1, 2 lub 3.");
        }
        else if (wybor == 2 && wykorzystaneMikstury >= maxMikstur)
        {
            Console.WriteLine("Nie masz już mikstur leczniczych!");
            poprawnyWybor = false;
        }

    } while (!poprawnyWybor);

    return wybor;
}

static int WykonajAtak(int zdrowieCelu, int minAtak, int maxAtak,
    string atakujacy, Random random)
{
    int silaAtaku = random.Next(minAtak, maxAtak + 1);
    zdrowieCelu = Math.Max(0, zdrowieCelu - silaAtaku);

    Console.WriteLine($"{atakujacy} zadaje {silaAtaku} obrażeń.");

    return zdrowieCelu;
}

static void WyswietlStanWalki(int zdrowieGracza, int zdrowiePotwora)
{
    Console.WriteLine($"HP gracza: {zdrowieGracza}");
    Console.WriteLine($"HP potwora: {zdrowiePotwora}");
    Console.WriteLine("-------------------------");
}

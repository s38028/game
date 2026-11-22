
const int maxZdrowieGracza = 100;
int zdrowieGracza = maxZdrowieGracza;

const int liczbaPotworow = 3;
const int bazoweZdrowiePotwora = 30;
const int wzrostZdrowiaPotwora = 15;

const int minAtakGracza = 10;
const int maxAtakGracza = 20;
const int minAtakPotwora = 5;
const int maxAtakPotwora = 15;

const int maxMikstur = 2;
const int leczenieMikstury = 25;
const int regeneracjaPoWalce = 20;

const int xpZaPotwora = 50;
const int xpNaPoziom = 100;

int wykorzystaneMikstury = 0;
int pokonani = 0;
int poziom = 1;
int xp = 0;

bool gameOver = false;
bool ucieczka = false;

Random random = new Random();

Console.WriteLine("=== WYPRAWA DO LOCHU ===");

for (int i = 1; i <= liczbaPotworow; i++)
{
    int zdrowiePotwora = bazoweZdrowiePotwora + i * wzrostZdrowiaPotwora;

    Console.WriteLine();
    Console.WriteLine($"=== POTWÓR {i}/{liczbaPotworow} ===");
    Console.WriteLine($"HP potwora: {zdrowiePotwora}");

    while (zdrowieGracza > 0 && zdrowiePotwora > 0)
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
                zdrowieGracza, minAtakPotwora, maxAtakPotwora, "Potwór", random);
        }

        WyswietlStanWalki(zdrowieGracza, zdrowiePotwora);

        if (zdrowieGracza == 0)
        {
            gameOver = true;
            break;
        }
    }

    if (gameOver)
    {
        break;
    }

    if (ucieczka)
    {
        break;
    }

    pokonani++;
    xp += xpZaPotwora;

    Console.WriteLine($"Pokonano potwora nr {i}! Zdobyto {xpZaPotwora} XP.");

    if (xp >= xpNaPoziom)
    {
        xp -= xpNaPoziom;
        poziom++;

        Console.WriteLine($"AWANS! Osiągnięto poziom {poziom}!");
    }

    zdrowieGracza = Math.Min(
        maxZdrowieGracza, zdrowieGracza + regeneracjaPoWalce);

    Console.WriteLine();
    Console.WriteLine("=== PODSUMOWANIE WALKI ===");
    Console.WriteLine($"Pokonani wrogowie: {pokonani}/{liczbaPotworow}");
    Console.WriteLine($"Poziom: {poziom}");
    Console.WriteLine($"XP: {xp}/{xpNaPoziom}");
    Console.WriteLine($"HP gracza: {zdrowieGracza}/{maxZdrowieGracza}");
    Console.WriteLine($"Pozostałe mikstury: {maxMikstur - wykorzystaneMikstury}");
    Console.WriteLine("-------------------------");
}

if (gameOver)
{
    Console.WriteLine("GAME OVER! Bohater poległ w lochu!");
}
else if (ucieczka)
{
    Console.WriteLine("Gracz uciekł z lochu!");
}
else
{
    Console.WriteLine("WYGRANA! Pokonałeś wszystkich 3 potworów!");
}

static int WybierzAkcje(int wykorzystaneMikstury)
{
    int wybor;
    bool poprawnyWybor;

    do
    {
        Console.WriteLine();
        Console.WriteLine("[1] Atak mieczem");
        Console.WriteLine($"[2] Mikstura (+{leczenieMikstury} HP, pozostało: {maxMikstur - wykorzystaneMikstury})");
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

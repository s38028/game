
int zdrowieGracza = 100;
int zdrowiePotwora = 50;

const int minAtakGracza = 10;
const int maxAtakGracza = 20;
const int minAtakPotwora = 25;
const int maxAtakPotwora = 40;

Random random = new Random();

Console.WriteLine("=== WALKA Z GOBLINEM ===");

while (zdrowieGracza > 0 && zdrowiePotwora > 0)
{
    zdrowiePotwora = WykonajAtak(
        zdrowiePotwora, minAtakGracza, maxAtakGracza, "Gracz", random);

    if (zdrowiePotwora > 0)
    {
        zdrowieGracza = WykonajAtak(
            zdrowieGracza, minAtakPotwora, maxAtakPotwora, "Goblin", random);
    }

    WyswietlStanWalki(zdrowieGracza, zdrowiePotwora);
}

if (zdrowieGracza > 0)
{
    Console.WriteLine("ZWYCIĘSTWO! Pokonałeś goblina!");
}
else
{
    Console.WriteLine("PORAŻKA! Goblin wygrał!");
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

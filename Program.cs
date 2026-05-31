string[] mots = {"ordinateur", "jeux", "amusement", "musique", "ballon", "ecran", "sata"};
while (true)
{
    recommencer:;
    Random rnd = new Random();

    string motsSelectionne = mots[rnd.Next(mots.Length)];
    char[] motCache = motsSelectionne.ToCharArray();
    int chances = 12;

    Console.WriteLine("Bienvenu dans ce jeux du pendu, essaye de trouver le mot cache derriere ses underscore.");

    for (int i = 0; i < motsSelectionne.Length; i++)
    {
        motCache[i] = '_';
    }

    while (true)
    {
        Console.WriteLine(motCache);
        Console.Write("entrer une lettre: ");
        string entreUser = Console.ReadLine();
        if (entreUser.Length == 1)
        {
            char lettreEntre = entreUser[0];
            lettreEntre = char.ToLower(lettreEntre);
            if (motsSelectionne.Contains(lettreEntre))
            {
                for (int i =0;i < motsSelectionne.Length; i++)
                {
                    if (motsSelectionne[i] == lettreEntre)
                    {
                        Console.WriteLine($"la lettre {char.ToUpper(lettreEntre)} est la la position {i+1}");
                        motCache[i] = lettreEntre;
                    }
                }
            }
            else
            {
                Console.WriteLine($"il n'y a pas la lettre {char.ToUpper(lettreEntre)} dans le pendu.");
                chances -= 1;
                Console.WriteLine($"Il te reste {chances} chances");
            }
        }
        else
        {
            if (entreUser.ToLower() == motsSelectionne)
            {
                for (int i = 0; i < motsSelectionne.Length; i++)
                {
                    motCache[i] = motsSelectionne[i];
                }
            }
            else
            {
                Console.WriteLine($"le mot {entreUser} n'est pas le mot cache.");
                chances -= 2;
                Console.WriteLine($"Il te reste {chances} chances");
            }
        }
        if (!motCache.Contains('_'))
        {
            string mot = new string(motCache);
            Console.WriteLine($"Tu as gagne le mot est bien: {mot}");
            break;
        }
        else if (chances <= 0)
        {
            Console.WriteLine("tu as ete pendu!");
            break;
        }
    }
    while (true)
    {
        Console.WriteLine("voulez vous recommencer avec un autre mot???");
        string askFin = Console.ReadLine();
        askFin = askFin.ToLower();
        switch (askFin)
        {
            case "oui":
                goto recommencer;
            case "non":
                goto sortir;
            default:
                Console.WriteLine("merci de reponsre par oui ou par non");
                break;
        }
    }
}
sortir:;

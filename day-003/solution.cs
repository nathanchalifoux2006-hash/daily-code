// solution.cs — Jour 3 : Devine le nombre

Console.OutputEncoding = System.Text.Encoding.UTF8; // pour bien afficher les accents dans la console Windows

// L'ordinateur choisit un nombre secret entre 1 et 100
Random random = new Random();
int nombreSecret = random.Next(1, 101); // la borne du haut est exclue, donc 1 à 100
int essai = 0;
int nombreEssais = 0;

Console.WriteLine("J'ai choisi un nombre entre 1 et 100. À toi de le deviner !");

// On redemande tant que le joueur n'a pas trouvé
while (essai != nombreSecret)
{
    Console.Write("Ton essai : ");
    essai = int.Parse(Console.ReadLine() ?? "0");
    nombreEssais++;

    if (essai < nombreSecret)
    {
        Console.WriteLine("C'est plus !");
    }
    else if (essai > nombreSecret)
    {
        Console.WriteLine("C'est moins !");
    }
}

Console.WriteLine($"Bravo, tu as trouvé {nombreSecret} en {nombreEssais} essai(s) !");

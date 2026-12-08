// solution.cs — Jour 1 : prénom, âge et année de naissance

Console.OutputEncoding = System.Text.Encoding.UTF8; // pour bien afficher les accents dans la console Windows

// 1. Demander le prénom et le garder dans une variable
Console.Write("Quel est ton prénom ? ");
string prenom = Console.ReadLine() ?? "";

// 2. Demander l'âge et le convertir en nombre
Console.Write("Quel âge as-tu ? ");
int age = int.Parse(Console.ReadLine() ?? "0");

// 3. Afficher le message de bienvenue
Console.WriteLine($"Salut {prenom}, tu as {age} ans.");

// 4. Calculer et afficher l'année de naissance
int anneeNaissance = 2026 - age;
Console.WriteLine($"Tu es né(e) en {anneeNaissance}.");

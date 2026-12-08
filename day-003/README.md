# Jour 003 — Devine le nombre (boucles)

## Énoncé

Crée un fichier `solution.cs` (application console) qui fait ceci, dans l'ordre :

1. Choisis un nombre secret entre 1 et 10 avec `Random` : `new Random().Next(1, 11)`.
2. Demande à l'utilisateur de deviner le nombre, et recommence tant qu'il n'a pas trouvé, avec une boucle `while`.
3. À chaque essai, affiche `Trop petit !` ou `Trop grand !` selon le cas.
4. Quand le nombre est trouvé, affiche `Bravo !` et le nombre d'essais qu'il a fallu.

Bonus (optionnel, si tu veux aller plus loin) :

5. Propose de rejouer une partie à la fin (`o` pour oui, `n` pour non), avec une deuxième boucle autour du jeu.

## Contraintes

- Un seul fichier, `solution.cs`.
- Lance-le comme tu veux : avec `dotnet run` ou dans Visual Studio.
- Utilise une boucle `while` et un compteur d'essais.

## Pourquoi cet exercice

Les boucles, c'est répéter une action jusqu'à une condition — la base de tous les jeux. On y reprend les conditions du jour 2, et on ajoute `Random`.

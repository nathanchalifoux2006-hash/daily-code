# Jour 002 — Majeur ou mineur ? (conditions if/else)

## Énoncé

Crée un fichier `solution.cs` (application console) qui fait ceci, dans l'ordre :

1. Demande ton âge et le convertit en nombre avec `int.Parse()`.
2. Avec un `if` / `else`, affiche :
   - `Tu es majeur.` si l'âge est de 18 ans ou plus,
   - `Tu es mineur.` sinon.
3. Si tu es mineur, affiche aussi dans combien d'années tu seras majeur (18 moins ton âge).

Bonus (optionnel, si tu veux aller plus loin) :

4. Ajoute un cas pour les 65 ans et plus : affiche `Tu es majeur et retraité.` (indice : un `else if` entre le `if` et le `else`).

## Contraintes

- Un seul fichier, `solution.cs`.
- Lance-le comme tu veux : avec `dotnet run` ou dans Visual Studio.
- Utilise `if`, `else if` et `else`, sans copier la solution du jour 1.

## Pourquoi cet exercice

Les conditions, c'est ce qui rend un programme intelligent : il réagit différemment selon les données. C'est la suite directe du jour 1 — on reprend la lecture de l'âge et on ajoute une décision.

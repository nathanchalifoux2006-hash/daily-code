# Jour 001 — Vec3 : une petite classe vecteur 3D

## Énoncé

Crée un fichier `solution.cpp` qui définit une structure `Vec3` (x, y, z en `double`) avec :

1. Un constructeur `Vec3(double x, double y, double z)`.
2. L'addition de deux vecteurs : `operator+`.
3. La soustraction : `operator-`.
4. Le produit scalaire : une méthode `dot(const Vec3& other)`.
5. La longueur : une méthode `length()`.
6. Le vecteur normalisé : une méthode `normalized()` (le vecteur divisé par sa longueur).

Puis, dans `main()`, teste avec deux vecteurs de ton choix :
- affiche leur somme,
- affiche leur produit scalaire,
- affiche la longueur du premier et sa version normalisée.

## Contraintes

- Un seul fichier, `solution.cpp`.
- Compile avec `g++ -std=c++17 -Wall solution.cpp -o solution`.
- Aucune bibliothèque externe, juste `<iostream>` et `<cmath>`.

## Pourquoi cet exercice

Les vecteurs 3D sont partout en développement de jeux : positions, directions, vitesses. C'est la brique de base avant de toucher à Unreal.

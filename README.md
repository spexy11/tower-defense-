# Tower Defense

Projet de POO (3BE) réalisé en binôme : un jeu de Tower Defense en C# avec Avalonia.

## Prérequis

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git

## Lancer le jeu

```bash
git clone https://github.com/spexy11/tower-defense-.git
cd tower-defense-
dotnet run --project TowerDefense.App
```

## Lancer les tests

```bash
dotnet test
```

## Comment jouer

1. Dans le menu, choisir une carte (et cocher « Mode sans fin » si on le souhaite), puis cliquer sur « Démarrer ».
2. Cliquer sur une case constructible, choisir une tour, puis cliquer sur « Construire ».
3. Cliquer sur une tour pour l'améliorer, la revendre ou changer son ciblage.
4. Lancer la vague et empêcher les ennemis d'atteindre la base.
5. À la fin de la partie, entrer son nom pour enregistrer son score.

## Structure

- `TowerDefense.Core` : logique du jeu
- `TowerDefense.App` : interface Avalonia (MVVM)
- `TowerDefense.Tests` : tests unitaires

Le rapport du projet se trouve dans [Rapport.md](Rapport.md).
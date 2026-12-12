# Rapport — Tower Defense

## Introduction

Ce projet a été réalisé en binôme par Mezned Ilyes et Vannuffel Nicolas dans le cadre du cours de programmation orientée objet. Le but était de créer un jeu de type Tower Defense en C# avec Avalonia, en séparant la logique du jeu de l'interface (MVVM), en utilisant des design patterns et en respectant les principes SOLID.

Le joueur défend sa base contre des vagues d'ennemis qui suivent un chemin sur une carte en cases. Il construit des tours avec son or, puis les améliore ou les revend. Chaque ennemi tué rapporte de l'or, et chaque ennemi qui atteint la base lui retire des points de vie. La partie est perdue quand la base n'a plus de vie, et gagnée quand toutes les vagues sont repoussées.

Le jeu contient trois tours (Archer, Canon, Givre), trois ennemis (gobelin, golem, dragon volant) et trois stratégies de ciblage (plus proche, plus faible, plus avancé). Les cartes, les ennemis et les vagues sont lus dans des fichiers JSON, et les meilleurs scores sont sauvegardés.

La solution est découpée en trois projets :

- `TowerDefense.Core` : la logique du jeu, sans aucune dépendance à l'interface ;
- `TowerDefense.App` : l'interface Avalonia (vues, ViewModels et boucle de jeu) ;
- `TowerDefense.Tests` : les tests unitaires de la logique.

## Fonctionnalité supplémentaire : le mode sans fin

Dans le menu, le joueur peut cocher « Mode sans fin » avant de lancer la partie. Les vagues s'enchaînent alors sans limite, et la partie ne s'arrête que lorsque la base est détruite. L'écran de fin indique le nombre de vagues tenues.

Les scores du mode sans fin sont enregistrés dans un classement séparé (`scores-endless.json`), accessible depuis le menu avec le bouton « Scores sans fin ».

Le choix du mode passe par l'interface `IWaveProvider`. `GameSession` reçoit soit un `FixedWaves` (les vagues de `waves.json`, puis la victoire), soit un `EndlessWaves`, qui rejoue les vagues de `waves.json` en boucle en multipliant le nombre d'ennemis à chaque tour.

## Diagramme de classes

```mermaid
classDiagram
    class GameSession {
        +Player Player
        +GameMap Map
        +TowerFactory Towers
        +int WaveNumber
        +int Score
        +StartWave()
        +Update(dt)
        +BuildTower(x, y, nom) Tower
        +UpgradeTower(tour)
        +SellTower(tour)
        +SetTargeting(tour, ciblage)
    }
    class Player {
        +int Gold
        +int BaseHealth
        +Spend(cout)
        +Earn(montant)
        +TakeBaseDamage(degats)
    }
    class GameMap {
        +Position Spawn
        +Position Base
        +CanBuild(x, y) bool
    }
    class IWaveProvider {
        <<interface>>
    }
    class Tower {
        <<abstract>>
        +int Level
        +int Damage
        +double Range
        +ITargeting Targeting
        +Upgrade()
        +Update(dt, ennemis)
        #Attack(cible, ennemis)*
    }
    class ITargeting {
        <<interface>>
        +SelectTarget(candidats, position) Enemy
    }
    class Enemy {
        +int Hp
        +Position Position
        +TakeDamage(degats)
        +ApplySlow(facteur, duree)
        +Update(dt)
    }
    class IMovementStrategy {
        <<interface>>
        +Move(position, distance) Position
    }
    class TowerFactory {
        +Register(info, creation)
        +Create(nom, position, ciblage) Tower
    }
    class EnemyFactory {
        +Create(nom, carte) Enemy
    }
    class HighScores {
        +Record(nom, partie, date)
    }
    class IScoreRepository {
        <<interface>>
        +LoadAll()
        +SaveAll(scores)
    }

    GameSession --> Player
    GameSession --> GameMap
    GameSession --> TowerFactory
    GameSession --> EnemyFactory
    GameSession --> IWaveProvider
    GameSession o-- Tower
    GameSession o-- Enemy
    IWaveProvider <|.. FixedWaves
    IWaveProvider <|.. EndlessWaves
    Tower <|-- ArcherTower
    Tower <|-- CanonTower
    Tower <|-- FrostTower
    Tower --> ITargeting
    ITargeting <|.. NearestTarget
    ITargeting <|.. WeakestTarget
    ITargeting <|.. MostAdvancedTarget
    Enemy --> IMovementStrategy
    IMovementStrategy <|.. PathMovement
    IMovementStrategy <|.. FlyingMovement
    TowerFactory ..> Tower : crée
    EnemyFactory ..> Enemy : crée
    HighScores --> IScoreRepository
    IScoreRepository <|.. JsonScoreRepository
```

## Diagramme de séquences

Construction d'une tour par le joueur :

```mermaid
sequenceDiagram
    actor Joueur
    participant Vue as GameView
    participant VM as GameViewModel
    participant Session as GameSession
    participant Joueur2 as Player
    participant Fabrique as TowerFactory

    Joueur->>Vue: clic sur une case
    Vue->>VM: SelectTileCommand(case)
    Joueur->>Vue: clic sur « Construire »
    Vue->>VM: BuildCommand
    VM->>Session: BuildTower(x, y, "Archer")
    Session->>Joueur2: Spend(coût)
    Session->>Fabrique: Create("Archer", position, ciblage)
    Fabrique-->>Session: ArcherTower
    Session-->>VM: tour construite
    VM->>VM: RefreshHud()
    VM-->>Vue: mise à jour (or, tour sur la case)
```

## Diagramme d'activité

Déroulement d'une partie :

```mermaid
flowchart TD
    A([Lancement du jeu]) --> B[Choisir la carte et le mode]
    B --> C[Démarrer la partie]
    C --> D[Construire, améliorer ou revendre des tours]
    D --> E[Lancer la vague]
    E --> F[Les ennemis avancent et les tours tirent]
    F --> G{La base a encore de la vie ?}
    G -- non --> H[Défaite]
    G -- oui --> I{Vague terminée ?}
    I -- non --> F
    I -- oui --> J{"Dernière vague ? (mode normal)"}
    J -- non --> D
    J -- oui --> K[Victoire]
    H --> L[Saisir son nom et enregistrer le score]
    K --> L
    L --> M([Retour au menu])
```

## Design patterns

### Strategy

**Problème :** une tour doit pouvoir changer sa façon de choisir sa cible pendant la partie, et les ennemis ne se déplacent pas tous de la même manière.

**Solution :** le ciblage est une interface `ITargeting`, avec trois implémentations (`NearestTarget`, `WeakestTarget`, `MostAdvancedTarget`). La tour garde une référence vers sa stratégie et l'appelle à chaque tir. Changer de ciblage revient à remplacer cet objet, sans modifier la classe `Tower`. Le même principe est utilisé pour le déplacement des ennemis (`PathMovement` et `FlyingMovement` derrière `IMovementStrategy`), et pour le mode de jeu (`FixedWaves` et `EndlessWaves` derrière `IWaveProvider`).

### Factory

**Problème :** le reste du jeu ne doit pas dépendre des classes concrètes des tours et des ennemis, sinon il faudrait le modifier à chaque nouveau type.

**Solution :** `TowerFactory` associe un nom (« Archer ») à une fonction qui crée la tour, et `EnemyFactory` crée les ennemis à partir de leur description dans `enemies.json`. `GameSession` et l'interface demandent un objet par son nom, sans connaître sa classe. La liste des tours affichée dans le jeu vient directement de la fabrique.

### Observer

**Problème :** l'interface doit savoir quand un ennemi apparaît ou disparaît, mais la logique du jeu ne doit pas dépendre de l'interface.

**Solution :** `GameSession` expose des événements (`EnemySpawned`, `EnemyRemoved`, `TowerBuilt`, `TowerRemoved`). Le `GameViewModel` s'y abonne et ajoute ou retire l'ennemi affiché. Le Core prévient sans savoir qui écoute.

## Principes SOLID

### Ouvert/fermé (O)

Le jeu est ouvert à l'ajout de contenu sans modifier le code existant. Une nouvelle carte, un nouvel ennemi ou une nouvelle vague s'ajoutent dans les fichiers JSON. Une nouvelle tour ou une nouvelle stratégie de ciblage s'ajoute avec une nouvelle classe, sans toucher à `GameSession`, à `Tower` ni à l'interface.

### Inversion des dépendances (D)

Les classes dépendent d'abstractions plutôt que de classes concrètes. Une tour dépend de `ITargeting`, un ennemi de `IMovementStrategy`, `GameSession` de `IWaveProvider`, et la sauvegarde des scores de `IScoreRepository`. Les objets sont créés à l'extérieur puis passés au constructeur : par exemple, le menu crée la `GameSession` et la donne au `GameViewModel`. On pourrait ainsi remplacer la sauvegarde JSON par une base de données sans modifier `HighScores`.

### Responsabilité unique (S)

Chaque classe a un seul rôle. `Player` gère l'or et la vie, `GameMap` la carte, `Wave` l'apparition des ennemis, `GameSession` le déroulement de la partie et `GameLoop` le rythme de la boucle de jeu. Côté interface, chaque élément affiché a son propre ViewModel (`TileViewModel`, `EnemyViewModel`, `TowerViewModel`).

## Extensibilité

### Ajouter un ennemi

Il suffit d'ajouter une ligne dans `enemies.json` :

```json
{ "name": "troll", "maxHp": 150, "speed": 0.8, "resistance": 0.3, "reward": 25, "baseDamage": 4, "movement": "path" }
```

puis de l'utiliser dans une vague de `waves.json` :

```json
{ "enemy": "troll", "count": 3, "interval": 2.0 }
```

Aucune ligne de code n'est modifiée : `EnemyFactory` lit le nouveau type, et l'interface l'affiche avec une couleur par défaut.

### Ajouter une tour

On crée une classe qui hérite de `Tower` et définit son attaque :

```csharp
public class SniperTower : Tower
{
    public SniperTower(ITargeting targeting, Position position)
        : base(targeting, 40, position, 6, 0.4, 120)
    {
    }

    protected override void Attack(Enemy cible, List<Enemy> enemies)
    {
        cible.TakeDamage(Damage);
    }
}
```

puis on l'enregistre dans `TowerFactory` :

```csharp
factory.Register(new TowerInfo("Sniper", 120, "Longue portée, gros dégâts"),
                 (targeting, position) => new SniperTower(targeting, position));
```

La nouvelle tour apparaît alors dans la liste de construction et peut être améliorée, revendue et changer de ciblage comme les autres, sans aucune autre modification.

## Utilisation de l'IA

Nous avons utilisé Claude (Anthropic) comme assistant pendant le projet, principalement pour :

- **Comprendre les outils** : fonctionnement d'Avalonia, du binding et du pattern MVVM avec CommunityToolkit.Mvvm.
- **Organiser le travail** : découper le projet en petites étapes et planifier leur ordre en fonction de la logique suivie.
- **Respecter les conventions** : nommage et mise en forme du code C#, XAML et md.
- **Relire** : vérifier le code après écriture, repérer les erreurs de compilation et formater ce rapport en format md correct avec utilisation de mermaid pour les diagrammes.

## Conclusion

Le jeu répond à l'énoncé : il est jouable du menu jusqu'à l'enregistrement du score, avec trois tours, trois ennemis, des vagues configurables, un ciblage modifiable en cours de partie et un mode sans fin.

La séparation entre le Core et l'interface nous a permis de travailler en parallèle, l'un sur la logique et l'autre sur l'interface, et de tester la logique sans lancer le jeu. Les difficultés principales ont été la synchronisation entre la logique et l'affichage à chaque tick, et l'intégration de nos branches respectives avec Git.

Pour aller plus loin, on pourrait ajouter des effets visuels pour les tirs, d'autres cartes, et un fichier de configuration pour l'or et la vie de départ.
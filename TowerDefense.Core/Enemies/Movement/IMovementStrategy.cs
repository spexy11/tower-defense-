namespace TowerDefense.Core.Enemies.Movement;

// Pattern Strategy : une "façon de bouger" pour un ennemi.
// Pour ajouter un nouveau type de déplacement, on crée une nouvelle classe
// qui implémente cette interface, sans modifier Enemy (principe Ouvert/Fermé).
public interface IMovementStrategy
{
    // Avance de "distance" cases à partir de "current" et rend la nouvelle position.
    Position Move(Position current, double distance);

    // Vrai une fois la base atteinte.
    bool HasArrived { get; }
}

namespace TowerDefense.Core.Map;

public class GameMap
{
    private readonly Case[,] _cases;

    public int Largeur { get; }
    public int Hauteur { get; }
    public IReadOnlyList<Position> Waypoints { get; }
    public string Nom { get; }


    public Position Spawn => Waypoints[0];
    public Position Base => Waypoints[Waypoints.Count - 1];

    public GameMap(int largeur, int hauteur, IReadOnlyList<Position> waypoints, string name)
    {
        if (largeur <= 0 || hauteur <= 0)
            throw new ArgumentOutOfRangeException(nameof(largeur),
                $"La carte doit avoir une taille positive (reçu {largeur}×{hauteur}).");

        ArgumentNullException.ThrowIfNull(waypoints);

        if (waypoints.Count < 2)
            throw new ArgumentException(
                "Il faut au moins 2 waypoints : le spawn et la base.", nameof(waypoints));

        Largeur = largeur;
        Hauteur = hauteur;
        _cases = new Case[largeur, hauteur];
        Nom = name;


        Waypoints = waypoints.ToList().AsReadOnly();

        VerifierWaypoints();
        TracerChemin();
    }

    public Case GetCase(int x, int y)
    {
        if (!IsInside(x, y))
            throw new ArgumentOutOfRangeException(nameof(x),
                $"La case ({x}, {y}) est hors de la carte {Largeur}×{Hauteur}.");

        return _cases[x, y];
    }

    public bool IsInside(int x, int y)
    {
        return 0 <= x && x < Largeur && 0 <= y && y < Hauteur;
    }

    public bool CanBuild(int x, int y)
    {
        return IsInside(x, y) && _cases[x, y] == Case.constructible;
    }


    private void VerifierWaypoints()
    {
        for (int i = 0; i < Waypoints.Count; i++)
        {
            Position p = Waypoints[i];

            if (p.X != Math.Floor(p.X) || p.Y != Math.Floor(p.Y))
                throw new ArgumentException(
                    "Le waypoint  doit être un numéro de case entier.");

            if (!IsInside((int)p.X, (int)p.Y))
                throw new ArgumentException(
                    $"e waypoint {i} ({p.X}, {p.Y}) est hors de la carte {Largeur}×{Hauteur}.");

            if (i > 0)
            {
                Position precedent = Waypoints[i - 1];
                if (p.X != precedent.X && p.Y != precedent.Y)
                    throw new ArgumentException(
                        $"Les waypoints {i - 1} ({precedent.X}, {precedent.Y}) et {i} ({p.X}, {p.Y}) " +
                        "ne sont ni sur la même ligne ni sur la même colonne.");
            }
        }
    }

    private void TracerChemin()
    {
        for (int i = 0; i < Waypoints.Count - 1; i++)
        {
            TracerSegment(Waypoints[i], Waypoints[i + 1]);
        }
    }


    private void TracerSegment(Position depart, Position arrivee)
    {
        int x1 = (int)depart.X;
        int y1 = (int)depart.Y;
        int x2 = (int)arrivee.X;
        int y2 = (int)arrivee.Y;

        if (y1 == y2)
        {
            for (int x = Math.Min(x1, x2); x <= Math.Max(x1, x2); x++)
                _cases[x, y1] = Case.chemin;
        }
        else
        {
            for (int y = Math.Min(y1, y2); y <= Math.Max(y1, y2); y++)
                _cases[x1, y] = Case.chemin;
        }
    }
}
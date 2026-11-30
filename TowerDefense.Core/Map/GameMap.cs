using System;



namespace TowerDefense.Core.Map;

public class GameMap
{
    private readonly Case[,] _cases;
    public int Largeur { get; }
    public int Hauteur { get; }
    public IReadOnlyList<Position> Waypoints { get; }
    public GameMap(int largeur, int hauteur, IReadOnlyList<Position> waypoints)
    {
        Largeur = largeur;
        Hauteur = hauteur;
        _cases = new Case[largeur, hauteur];
        Waypoints = waypoints;
        TracerChemin();
    }
    public Case GetCase(int x, int y)
    {
        return _cases[x, y];
    }
    public bool IsInside(int x, int y)
    {
        return (0 <= x && x < this.Largeur && 0 <= y && y < this.Hauteur);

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
            {
                _cases[x, y1] = Case.chemin;
            }
        }
        else
        {

            for (int y = Math.Min(y1, y2); y <= Math.Max(y1, y2); y++)
            {
                _cases[x1, y] = Case.chemin;
            }
        }
    }
    private void TracerChemin()
    {

        for (int i = 0; i < Waypoints.Count - 1; i++)
        {
            Position depart = Waypoints[i];
            Position arrivee = Waypoints[i + 1];
            TracerSegment(depart, arrivee);
        }
    }
    public bool CanBuild(int x, int y)
    {
        return IsInside(x, y) && _cases[x, y] == Case.constructible;
    }

}

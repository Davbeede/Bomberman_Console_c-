namespace BomberManConsole;

public class Bombe
{
    public int Xb { get; }
    public int Yb { get; }
    public DateTime PlantedAt { get; }
    public int DelaiExplosion { get; set; } = 2000; // Délai avant l'explosion fixé à 2sec setter avec des powerup pour plus tard
    public int Rayon { get; set; } = 2; // Rayon expl set pour les power up
    public int TempsExplosion { get; set; } = 2000;
    
    public Bombe(int x, int y)
    {
        Xb = x;
        Yb = y;
        PlantedAt = DateTime.Now;
    }

    public bool VaExploser()
    {
        return (DateTime.Now-PlantedAt).TotalMilliseconds >= DelaiExplosion;
    }
// #TODO : Implémenter l'instance d'explosion pour pouvoir la remove via la isActive méthode de mon explosion
    public void Explode(char[,] map)
    {
        map[Xb, Yb] = '*';
        ExplodeRay(map, Xb, Yb, 1, 0);
        ExplodeRay(map, Xb, Yb, -1, 0);
        ExplodeRay(map, Xb, Yb, 0, 1);
        ExplodeRay(map, Xb, Yb, 0, -1);
    }
    private void ExplodeRay(char[,] map, int x, int y, int dx, int dy)
    {
        for (int i = 1; i <= Rayon; i++)
        {
            int nx = x + dx * i;
            int ny = y + dy * i;

            if (map[nx, ny] == '#') break; // mur solide
            map[nx, ny] = '*';
        }
    }
}
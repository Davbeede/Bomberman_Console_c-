namespace BomberManConsole
{
    public static class InitMap
    {
        public static char[,] CreateMap(int width, int height)
        {
            var map = new char[width,height];

            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                    map[x, y] = '#'; // murs extérieurs
                else if (x % 2 == 0 && y % 2 == 0)
                    map[x, y] = '#'; // piliers
                else
                    map[x, y] = ' '; // vide
            }

            return map;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace BomberManConsole
{
    public class Game
    {
        private readonly int width;
        private readonly int height;
        private char[,] map;

        private int px = 1, py = 1; // Position joueur
        private List<Bombe> bombs = new();

        public Game(int width, int height)
        {
            this.width = width;
            this.height = height;
            map = InitMap.CreateMap(width, height);
        }

        public void Run()
        {
            Console.CursorVisible = false;

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.Escape) return;
                    HandleInput(key);
                }

                UpdateBombs();
                Render();
                Thread.Sleep(60);
                // Vérifie si le joueur est mort (Voir si le joueur à plusieur vies avec des power up)
                
            }
        }

        private void HandleInput(ConsoleKey key)
        {
            int nx = px, ny = py;
            switch (key)
            {
                case ConsoleKey.LeftArrow:  nx--; break;
                case ConsoleKey.RightArrow: nx++; break;
                case ConsoleKey.UpArrow:    ny--; break;
                case ConsoleKey.DownArrow:  ny++; break;
                case ConsoleKey.Spacebar:
                    PlaceBomb();
                    return;
            }

            if (!IsBlocking(nx, ny))
            {
                px = nx; py = ny;
            }
        }

        private bool IsBlocking(int x, int y)
        {
            return map[x, y] == '#';
        }

        private void PlaceBomb()
        {
            // Empêche de poser 2 bombes sur la même case
            if (bombs.Any(b => b.Xb == px && b.Yb == py)) return;

            var bombe = new Bombe(px, py);
            bombs.Add(bombe);
            map[px, py] = 'O';
        }

        private void UpdateBombs()
        {
            foreach (var bomb in bombs.ToList())
            {
                if (bomb.VaExploser())
                {
                    Explosion explosion = new Explosion(
                        new List<(int x, int y)>
                        {
                            (bomb.Xb, bomb.Yb),
                            (bomb.Xb + 1, bomb.Yb),
                            (bomb.Xb - 1, bomb.Yb),
                            (bomb.Xb, bomb.Yb + 1),
                            (bomb.Xb, bomb.Yb - 1)
                        },
                        TimeSpan.FromMilliseconds(bomb.TempsExplosion)
                    );
                    // Abonnement de GameOver à l’événement
                    explosion.onPlayerHit += GameOver;

                    explosion.Draw(map);
                    if (!explosion.IsActive())
                    {
                       explosion.Clear(map);
                    } 
                 
                    bombs.Remove(bomb);  
                }
            }
        }

        private void Render()
        {
            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    char ch = map[x, y];
                    if (x == px && y == py) ch = 'P';
                    Console.Write(ch);
                }
                Console.WriteLine();
            }
        }

        private void GameOver()
        {
            Console.Clear();
            Console.WriteLine("Game Over!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
            Environment.Exit(0);
        }
    }
}
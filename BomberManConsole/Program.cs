using System;

namespace BomberManConsole
{
    class Program
    {
        static void Main()
        {
            var game = new Game(15, 11); // largeur, hauteur
            game.Run();
        }
    }
}
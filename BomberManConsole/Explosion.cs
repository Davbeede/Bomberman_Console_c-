namespace BomberManConsole
{
    public class Explosion
    {
        // --- Attributs ---
        // En readonly pour éviter les accès / modifications dans explosion hors scope
        private readonly List<(int x, int y)> positions; // cases touchées par l’explosion
        private readonly DateTime startTime;             // moment où l’explosion commence
        private readonly TimeSpan duration;              // combien de temps elle reste visible
        // stocke le caractère original pour pouvoir restaurer à Clear()
        private readonly Dictionary<(int x, int y), char> originalChars = new();
        
        
        public IReadOnlyList<(int x, int y)> Positions => positions.AsReadOnly();
        private char explosionChar = '*';
        public event Action onPlayerHit;

        // --- Constructeur ---
        public Explosion(IEnumerable<(int x, int y)> positions, TimeSpan duration, DateTime? startTimeUtc = null)
        {
            if (positions == null) throw new ArgumentNullException(nameof(positions));
            if (duration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(duration), "Duration must be > 0");

            // copie défensive + suppression des doublons
            this.positions = positions.Distinct().ToList();

            this.startTime = startTimeUtc ?? DateTime.UtcNow; // permet d'injecter une date pour les tests
            this.duration = duration;
        }
        public Explosion(char[,] map, int xb, int yb, TimeSpan fromMilliseconds)
        {
            throw new NotImplementedException();
        }

        // --- Méthodes ---
        
        // Vérifie si l’explosion est encore active
        public bool IsActive() => (DateTime.UtcNow - startTime) <= duration;
        
        
        // Affiche l’explosion sur la map
        // Squelette Draw : dessine l'explosion sur la map en sauvegardant l'état d'origine
        public void Draw(char[,] map)
        {
            if (map == null) return;

            int width = map.GetLength(0);
            int height = map.GetLength(1);

            foreach (var p in positions)
            {
                int x = p.x;
                int y = p.y;

                // vérifie bornes
                if (x < 0 || x >= width || y < 0 || y >= height)
                    continue;

                // sauvegarde le caractère original une seule fois
                if (!originalChars.ContainsKey((x, y)))
                {
                    
                    originalChars[(x, y)] = map[x, y];
                }
                bool doitEcraser = false;
                switch (map[x, y])
                {
                    case 'P': // joueur{
                        onPlayerHit?.Invoke();  // TODO : A revoir les histoires d'abonnement / désabonnement et implémentations. Dans l'idée, ressemble à un try catch dédié sur lequel plusieurs objets / classe peuvent se greffer
                       break; // ne pas écraser
                    case '#': // mur solide
                       break; // ne pas écraser
                    case 'O': // bombe
                        // TODO : déclencher l'explosion de la bombe (en chaîne)
                        break; // ne pas écraser
                    case '*': // déjà en explosion
                    case ' ': // vide
                        doitEcraser = true;
                        break; // peut être écrasé
                }

                if (doitEcraser)
                {
                    map[x, y] = explosionChar;
                }
                
                
                
            }
        }

        // Efface l’explosion (remet des cases vides)
        public void Clear(char[,] map)
        {
            foreach ((int x, int y) in positions)
              if (map[x, y] == '*')
              {
                // remet le caractère original ou un espace si inconnu
                  if (!originalChars.ContainsKey((x, y)))
                  {
                      originalChars[(x, y)] = ' ';
                  } 
                map[x, y] = originalChars[(x, y)];
              }
        }


        
    }
}
namespace WebRPG.Api.Models;

// Store the one playable side-scrolling level and its data.
public class Level
{
    private readonly string _levelName;
    private readonly List<Platform> _platforms = [];
    private readonly List<Enemy> _enemies = [];

    public Level(string levelName)
    {
        _levelName = levelName;
    }

    // Create the MVP level: platforms plus exactly three enemies.
    public void LoadLevel()
    {
        // STEPS TO DESIGN THE LEVEL:
        // 1. Change the coordinates below to make the one side-scrolling path you want.
        // 2. Keep every platform as new Platform(x, y, width, height).
        // 3. Make sure platforms fit inside the canvas size used by index.html.
        _platforms.Add(new Platform(0, 450, 960, 90));
        _platforms.Add(new Platform(300, 350, 180, 30));
        _platforms.Add(new Platform(650, 270, 180, 30));

        // The MVP contains exactly three enemies.
        _enemies.Add(new GoblinEnemy("Goblin 1"));
        _enemies.Add(new GoblinEnemy("Goblin 2"));
        _enemies.Add(new SkeletonEnemy("Skeleton 1"));
    }

    public IReadOnlyList<Platform> GetPlatforms() => _platforms;
    public IReadOnlyList<Enemy> GetEnemies() => _enemies;
    public string LevelName => _levelName;
}


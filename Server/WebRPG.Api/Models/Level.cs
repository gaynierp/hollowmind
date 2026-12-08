namespace WebRPG.Api.Models;

public class Level
{
    private readonly string _levelName;
    private readonly List<Platform> _platforms = new();
    private readonly List<Enemy> _enemies = new();

    public Level(string levelName)
    {
        _levelName = levelName;
    }

    public string LevelName => _levelName;

    public void LoadLevel()
    {
        _platforms.Clear();
        _enemies.Clear();

        // These are world coordinates. The JavaScript camera will show only
        // part of this 2,400-pixel level through the 960-pixel canvas window.
        _platforms.Add(new Platform(0, 450, 2400, 90));
        _platforms.Add(new Platform(650, 350, 220, 30));
        _platforms.Add(new Platform(1500, 270, 180, 30));

        _enemies.Add(new GoblinEnemy("Goblin 1", 500, 410));
        _enemies.Add(new GoblinEnemy("Goblin 2", 1100, 410));
        _enemies.Add(new SkeletonEnemy("Skeleton 1", 1550, 230));
    }

    public IReadOnlyList<Platform> GetPlatforms() => _platforms;
    public IReadOnlyList<Enemy> GetEnemies() => _enemies;
}


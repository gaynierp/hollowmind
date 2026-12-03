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

        _platforms.Add(new Platform(0, 450, 960, 90));
        _platforms.Add(new Platform(300, 350, 180, 30));
        _platforms.Add(new Platform(650, 270, 180, 30));

        _enemies.Add(new GoblinEnemy("Goblin 1", 400, 410));
        _enemies.Add(new GoblinEnemy("Goblin 2", 600, 410));
        _enemies.Add(new SkeletonEnemy("Skeleton 1", 760, 230));
    }

    public IReadOnlyList<Platform> GetPlatforms() => _platforms;
    public IReadOnlyList<Enemy> GetEnemies() => _enemies;
}


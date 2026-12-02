namespace WebRPG.Api.Models;

// TODO: Store one playable side-scrolling level and its data.
public class Level
{
    private readonly string _levelName;
    private readonly List<Platform> _platforms = [];
    private readonly List<Enemy> _enemies = [];

    public Level(string levelName)
    {
        _levelName = levelName;
    }

    // TODO: Create the planned platforms and enemies for the first level.
    public void LoadLevel()
    {
        // TODO: Add Platform objects to _platforms.
        // TODO: Add GoblinEnemy and SkeletonEnemy objects to _enemies.
    }

    public IReadOnlyList<Platform> GetPlatforms() => _platforms;
    public IReadOnlyList<Enemy> GetEnemies() => _enemies;
    public string LevelName => _levelName;
}


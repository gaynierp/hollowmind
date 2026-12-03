using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

public class GameState
{
    private readonly Level _level;
    private readonly Player _player;
    private readonly List<Enemy> _enemies;
    private bool _gameWon;
    private bool _gameOver;

    public GameState(Level level, Player player, IEnumerable<Enemy> enemies)
    {
        _level = level;
        _player = player;
        _enemies = enemies.ToList();
    }

    public Player Player => _player;
    public Level Level => _level;
    public IReadOnlyList<Enemy> Enemies => _enemies;
    public bool GameWon => _gameWon;
    public bool GameOver => _gameOver;

    public void UpdateState()
    {
        _gameWon = _enemies.All(enemy => !enemy.IsAlive());
        _gameOver = _player.IsDefeated();
    }

    public bool IsGameComplete() => _gameWon || _gameOver;

    public object GetStateInformation() => new
    {
        levelName = _level.LevelName,
        platforms = _level.GetPlatforms().Select(platform => platform.GetPlatformInformation()),
        player = new
        {
            name = _player.Name,
            characterType = _player.CharacterType,
            health = _player.Health,
            maxHealth = _player.MaxHealth,
            attackPower = _player.AttackPower,
            lives = _player.Lives,
            alive = _player.IsAlive()
        },
        enemies = _enemies.Select(enemy => new
        {
            name = enemy.Name,
            type = enemy.GetType().Name,
            health = enemy.Health,
            maxHealth = enemy.MaxHealth,
            attackPower = enemy.AttackPower,
            movementSpeed = enemy.MovementSpeed,
            xPosition = enemy.XPosition,
            yPosition = enemy.YPosition,
            alive = enemy.IsAlive()
        }),
        gameWon = _gameWon,
        gameOver = _gameOver,
        gameComplete = IsGameComplete()
    };
}


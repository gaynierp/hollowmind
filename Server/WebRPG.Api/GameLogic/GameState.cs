using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// TODO: This class is the single place that describes the current game condition.
public class GameState
{
    private readonly Player _player;
    private readonly List<Enemy> _enemies;
    private bool _gameWon;
    private bool _gameOver;

    public GameState(Player player, IEnumerable<Enemy> enemies)
    {
        _player = player;
        _enemies = enemies.ToList();
    }

    // TODO: Set win when every enemy is defeated and lose when the player is defeated.
    public void UpdateState()
    {
        _gameWon = _enemies.All(enemy => !enemy.IsAlive());
        _gameOver = _player.IsDefeated();
    }

    // TODO: Use this after every important action from the frontend.
    public bool IsGameComplete() => _gameWon || _gameOver;

    // TODO: Replace the anonymous object with a named response model when the JSON contract is stable.
    public object GetStateInformation() => new
    {
        player = _player.GetCharacterInformation(),
        lives = _player.Lives,
        enemies = _enemies.Select(enemy => enemy.GetEnemyInformation()),
        gameWon = _gameWon,
        gameOver = _gameOver
    };

    public Player Player => _player;
    public IReadOnlyList<Enemy> Enemies => _enemies;
    public bool GameWon => _gameWon;
    public bool GameOver => _gameOver;
}


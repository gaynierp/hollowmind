using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// STEPS FOR THIS CLASS:
// 1. Store the current Knight and the three level enemies.
// 2. Update win and lose flags after every important action.
// 3. Return the information JavaScript needs to update the screen.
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

    // STEPS TO UPDATE THE GAME:
    // 1. Use _enemies.All(enemy => !enemy.IsAlive()) to check victory.
    // 2. Use _player.IsDefeated() to check the lose condition.
    // 3. Set _gameWon and _gameOver from those two checks.
    public void UpdateState()
    {
        _gameWon = _enemies.All(enemy => !enemy.IsAlive());
        _gameOver = _player.IsDefeated();
    }

    // STEPS TO USE THIS METHOD:
    // 1. Call UpdateState after a sword slash, enemy attack, or restart.
    // 2. If this returns true, stop accepting normal gameplay actions.
    // 3. Let JavaScript display either the win or lose message.
    public bool IsGameComplete() => _gameWon || _gameOver;

    // STEPS TO IMPROVE THE RESPONSE LATER:
    // 1. Create a GameStateResponse class with named properties.
    // 2. Add player health, max health, lives, and enemy health values.
    // 3. Add the level name and platform data so JavaScript can draw the level.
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


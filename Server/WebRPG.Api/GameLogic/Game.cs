using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

public class Game
{
    private readonly CombatSystem _combatSystem = new();
    private readonly CharacterSelection _characterSelection = new();
    private Level? _level;
    private GameState? _gameState;

    public void StartGame()
    {
        _level = new Level("The Hollow Path");
        _level.LoadLevel();

        Player player = _characterSelection.SelectCharacter();
        _gameState = new GameState(_level, player, _level.GetEnemies());
        _gameState.UpdateState();
    }

    public object ProcessAction(string action)
    {
        EnsureStarted();

        if (_gameState!.IsGameComplete())
        {
            return CreateActionResult("The game is already complete.");
        }

        Enemy? targetEnemy = _gameState.Enemies
            .FirstOrDefault(enemy => enemy.IsAlive());

        if (targetEnemy is null)
        {
            _gameState.UpdateState();
            return CreateActionResult("All enemies are defeated.");
        }

        string result = action.Trim().ToLowerInvariant() switch
        {
            "attack" => _combatSystem.PlayerAttack(_gameState.Player, targetEnemy),
            "enemy-attack" => _combatSystem.EnemyAttack(targetEnemy, _gameState.Player),
            _ => "Unknown action. Use attack or enemy-attack."
        };

        _gameState.UpdateState();
        return CreateActionResult(result);
    }

    public object CheckGameStatus()
    {
        EnsureStarted();
        _gameState!.UpdateState();
        return _gameState.GetStateInformation();
    }

    public void ResetGame()
    {
        StartGame();
    }

    public object GetCurrentState()
    {
        EnsureStarted();
        return _gameState!.GetStateInformation();
    }

    private object CreateActionResult(string message) => new
    {
        message,
        state = _gameState!.GetStateInformation()
    };

    private void EnsureStarted()
    {
        if (_gameState is null)
        {
            StartGame();
        }
    }
}


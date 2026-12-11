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

        string normalizedAction = action.Trim().ToLowerInvariant();

        string result = normalizedAction switch
        {
            "attack" => PlayerAttackFirstLivingEnemy(),
            "enemy-attack" => EnemyAttackFirstLivingEnemy(),
            "goblin-attack" => GoblinAttackFirstLivingGoblin(),
            "skeleton-attack" => EnemyAttackByName("Skeleton 1"),
            _ => "Unknown action. Use attack, goblin-attack, or skeleton-attack."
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

    private string PlayerAttackFirstLivingEnemy()
    {
        Enemy? targetEnemy = _gameState!.Enemies
            .FirstOrDefault(enemy => enemy.IsAlive());

        return targetEnemy is null
            ? "All enemies are defeated."
            : _combatSystem.PlayerAttack(_gameState.Player, targetEnemy);
    }

    private string EnemyAttackFirstLivingEnemy()
    {
        Enemy? targetEnemy = _gameState!.Enemies
            .FirstOrDefault(enemy => enemy.IsAlive());

        return targetEnemy is null
            ? "All enemies are defeated."
            : _combatSystem.EnemyAttack(targetEnemy, _gameState.Player);
    }

    private string GoblinAttackFirstLivingGoblin()
    {
        Enemy? targetEnemy = _gameState!.Enemies
            .FirstOrDefault(enemy => enemy is GoblinEnemy && enemy.IsAlive());

        return targetEnemy is null
            ? "All Goblins are defeated."
            : _combatSystem.EnemyAttack(targetEnemy, _gameState.Player);
    }

    private string EnemyAttackByName(string enemyName)
    {
        Enemy? targetEnemy = _gameState!.Enemies
            .FirstOrDefault(enemy =>
                enemy.IsAlive() &&
                enemy.Name.Equals(enemyName, StringComparison.OrdinalIgnoreCase));

        return targetEnemy is null
            ? $"{enemyName} is not available to attack."
            : _combatSystem.EnemyAttack(targetEnemy, _gameState.Player);
    }

    private void EnsureStarted()
    {
        if (_gameState is null)
        {
            StartGame();
        }
    }
}


using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// Coordinate the one-level MVP without putting every rule in one class.
public class Game
{
    private readonly CombatSystem _combatSystem = new();
    private readonly CharacterSelection _characterSelection = new();
    private Level? _level;
    private GameState? _gameState;

    // Start the one level with the one playable character.
    public void StartGame()
    {
        _level = new Level("The Hollow Path");
        _level.LoadLevel();
        Player player = _characterSelection.SelectCharacter();
        _gameState = new GameState(player, _level.GetEnemies());
        _gameState.UpdateState();
    }

    // STEPS TO FINISH ACTION PROCESSING:
    // 1. Accept the small MVP action list: "attack" for a sword slash and "enemy-attack".
    // 2. Find the target enemy from the level's three-enemy list.
    // 3. Call the matching CombatSystem method.
    // 4. Call _gameState.UpdateState().
    // 5. Return the updated state to the controller.
    public object ProcessAction(string action)
    {
        EnsureStarted();
    
        Enemy? targetEnemy = _level!
            .GetEnemies()
            .FirstOrDefault(enemy => enemy.IsAlive());
    
        if (targetEnemy is null)
        {
            return new
            {
                message = "All enemies are defeated.",
                state = _gameState!.GetStateInformation()
            };
        }
    
        string result;
    
        if (action == "attack")
        {
            result = _combatSystem.PlayerAttack(
                _gameState!.Player,
                targetEnemy);
        }
        else
        {
            result = "Unknown action.";
        }
    
        _gameState!.UpdateState();
    
        return new
        {
            message = result,
            state = _gameState.GetStateInformation()
        };
    }

    // STEPS TO CHECK THE GAME:
    // 1. Call _gameState.UpdateState().
    // 2. Read GameWon and GameOver.
    // 3. Return those values so JavaScript can show the correct screen.
    public object CheckGameStatus()
    {
        EnsureStarted();
        _gameState!.UpdateState();
        return _gameState.GetStateInformation();
    }

    // Recreate the level, Knight, three enemies, and game flags.
    public void ResetGame() => StartGame();

    public object GetCurrentState()
    {
        EnsureStarted();
        return _gameState!.GetStateInformation();
    }

    private void EnsureStarted()
    {
        if (_gameState is null)
        {
            StartGame();
        }
    }
}


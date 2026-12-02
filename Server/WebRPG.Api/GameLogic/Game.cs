using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// TODO: Coordinate the major game classes without becoming a giant rules class.
public class Game
{
    private readonly CombatSystem _combatSystem = new();
    private readonly CharacterSelection _characterSelection = new();
    private Level? _level;
    private GameState? _gameState;

    // TODO: Let the API select a character before or during game startup.
    public void StartGame(string characterType = "Knight")
    {
        _level = new Level("The Hollow Path");
        _level.LoadLevel();
        Player player = _characterSelection.SelectCharacter(characterType);
        _gameState = new GameState(player, _level.GetEnemies());
        _gameState.UpdateState();
    }

    // TODO: Validate action names and route attack/stomp to CombatSystem.
    public object ProcessAction(string action)
    {
        return new { action, message = "TODO: process this action." };
    }

    // TODO: Re-check win and lose conditions after combat.
    public object CheckGameStatus()
    {
        EnsureStarted();
        _gameState!.UpdateState();
        return _gameState.GetStateInformation();
    }

    // TODO: Recreate the level, player, enemies, and flags.
    public void ResetGame(string characterType = "Knight") => StartGame(characterType);

    public object GetCurrentState()
    {
        EnsureStarted();
        return _gameState!.GetStateInformation();
    }

    private void EnsureStarted()
    {
        if (_gameState is null)
        {
            // TODO: Decide whether the API should auto-start or return a client error.
            StartGame();
        }
    }
}


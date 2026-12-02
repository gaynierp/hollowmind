using WebRPG.Api.GameLogic;

namespace WebRPG.Api.Services;

// STEPS FOR THIS SERVICE:
// 1. Receive simple requests from GameController.
// 2. Call the matching method on Game.
// 3. Return the result to the controller.
// 4. Keep combat and win/lose rules out of this class.
public class GameService
{
    private readonly Game _game = new();

    public object StartNewGame() =>
        StartAndGetState();

    public object GetCurrentGameState() => _game.GetCurrentState();

    public object ProcessPlayerAction(string action) => _game.ProcessAction(action);

    public object ResetGame() =>
        StartAndGetState();

    private object StartAndGetState()
    {
        _game.StartGame();
        return _game.GetCurrentState();
    }
}


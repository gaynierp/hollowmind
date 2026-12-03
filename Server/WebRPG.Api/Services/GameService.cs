using WebRPG.Api.GameLogic;

namespace WebRPG.Api.Services;

public class GameService
{
    private readonly Game _game = new();

    public object StartNewGame()
    {
        _game.StartGame();
        return _game.GetCurrentState();
    }

    public object GetCurrentGameState() => _game.GetCurrentState();

    public object ProcessPlayerAction(string action) => _game.ProcessAction(action);

    public object ResetGame()
    {
        _game.ResetGame();
        return _game.GetCurrentState();
    }
}


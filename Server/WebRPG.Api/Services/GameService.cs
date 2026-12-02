using WebRPG.Api.GameLogic;

namespace WebRPG.Api.Services;

// TODO: This service is the bridge between HTTP controllers and game rules.
public class GameService
{
    private readonly Game _game = new();

    public object StartNewGame(string characterType) =>
        StartAndGetState(characterType);

    public object GetCurrentGameState() => _game.GetCurrentState();

    public object ProcessPlayerAction(string action) => _game.ProcessAction(action);

    public object ResetGame(string characterType) =>
        StartAndGetState(characterType);

    private object StartAndGetState(string characterType)
    {
        // TODO: Add validation and error handling at the service boundary.
        _game.StartGame(characterType);
        return _game.GetCurrentState();
    }
}


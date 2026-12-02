using Microsoft.AspNetCore.Mvc;
using WebRPG.Api.Services;

namespace WebRPG.Api.Controllers;

// TODO: Keep this class focused on HTTP requests; do not put combat calculations here.
[ApiController]
[Route("api/game")]
public class GameController(GameService gameService) : ControllerBase
{
    // TODO: Change the request type to a dedicated DTO when the API contract is finalized.
    [HttpPost("start")]
    public ActionResult<object> StartGame([FromBody] CharacterRequest request) =>
        Ok(gameService.StartNewGame(request.CharacterType));

    [HttpGet("state")]
    public ActionResult<object> GetState() => Ok(gameService.GetCurrentGameState());

    // TODO: The frontend should send attack or stomp here, not movement every animation frame.
    [HttpPost("action")]
    public ActionResult<object> ProcessAction([FromBody] ActionRequest request) =>
        Ok(gameService.ProcessPlayerAction(request.Action));

    [HttpPost("reset")]
    public ActionResult<object> ResetGame([FromBody] CharacterRequest request) =>
        Ok(gameService.ResetGame(request.CharacterType));
}

// TODO: Move request records to a Contracts folder if the API becomes larger.
public record CharacterRequest(string CharacterType = "Knight");
public record ActionRequest(string Action);


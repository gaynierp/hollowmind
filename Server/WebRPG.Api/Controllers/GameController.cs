using Microsoft.AspNetCore.Mvc;
using WebRPG.Api.Services;
using WebRPG.Api.Models;
namespace WebRPG.Api.Controllers;

// STEPS FOR THIS CONTROLLER:
// 1. Receive an HTTP request from JavaScript.
// 2. Call GameService.
// 3. Return the service result as JSON.
// 4. Do not calculate damage or change health directly here.
[ApiController]
[Route("api/game")]
public class GameController(GameService gameService) : ControllerBase
{
    [HttpPost("start")]
    public ActionResult<object> StartGame() =>
        Ok(gameService.StartNewGame());

    [HttpGet("state")]
    public ActionResult<object> GetState() => Ok(gameService.GetCurrentGameState());

    // STEPS FOR THE ACTION ENDPOINT:
    // 1. JavaScript sends "attack" when the Knight performs a sword slash.
    // 2. JavaScript may send "enemy-attack" after a local enemy collision.
    // 3. Do not send left, right, jump, or animation-frame updates here.
    // 4. Pass the action to GameService and return the updated state.
    [HttpPost("action")]
    public ActionResult<object> ProcessAction([FromBody] ActionRequest request) =>
        Ok(gameService.ProcessPlayerAction(request.Action));

    [HttpPost("reset")]
    public ActionResult<object> ResetGame() =>
        Ok(gameService.ResetGame());
    
}


public record ActionRequest(string Action);


using Microsoft.AspNetCore.Mvc;
using WebRPG.Api.Services;

namespace WebRPG.Api.Controllers;

[ApiController]
[Route("api/game")]
public class GameController(GameService gameService) : ControllerBase
{
    [HttpPost("start")]
    public ActionResult<object> StartGame()
    {
        return Ok(gameService.StartNewGame());
    }

    [HttpGet("state")]
    public ActionResult<object> GetState()
    {
        return Ok(gameService.GetCurrentGameState());
    }

    [HttpPost("action")]
    public ActionResult<object> ProcessAction([FromBody] ActionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Action))
        {
            return BadRequest("An action is required.");
        }

        return Ok(gameService.ProcessPlayerAction(request.Action));
    }

    [HttpPost("reset")]
    public ActionResult<object> ResetGame()
    {
        return Ok(gameService.ResetGame());
    }
}

public record ActionRequest(string Action);


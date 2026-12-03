using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

public class CharacterSelection
{
    public IReadOnlyList<string> GetAvailableCharacters() => new[] { "Knight" };

    public Player SelectCharacter()
    {
        return new Player(
            name: "Knight",
            characterType: "Knight",
            maxHealth: 120,
            attackPower: 15,
            lives: 3);
    }
}


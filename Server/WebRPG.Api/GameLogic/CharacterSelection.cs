using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// TODO: Keep character choices and their starting statistics in this class.
public class CharacterSelection
{
    private readonly List<string> _availableCharacters = ["Knight", "Rogue", "Mage"];

    public IReadOnlyList<string> GetAvailableCharacters() => _availableCharacters;

    // TODO: Validate the requested type and return the selected player's statistics.
    public Player SelectCharacter(string characterType)
    {
        return characterType.ToLowerInvariant() switch
        {
            "knight" => new Player("Knight", "Knight", 120, 15, 3),
            "rogue" => new Player("Rogue", "Rogue", 90, 20, 3),
            "mage" => new Player("Mage", "Mage", 75, 25, 3),
            _ => throw new ArgumentException("Choose Knight, Rogue, or Mage.", nameof(characterType))
        };
    }
}


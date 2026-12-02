using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// The MVP has one playable character: the Knight.
public class CharacterSelection
{
    private readonly List<string> _availableCharacters = ["Knight"];

    public IReadOnlyList<string> GetAvailableCharacters() => _availableCharacters;

    // Return the only playable character and its starting statistics.
    public Player SelectCharacter()
    {
        return new Player("Knight", "Knight", 120, 15, 3);
    }
}


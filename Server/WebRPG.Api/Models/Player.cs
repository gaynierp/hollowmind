namespace WebRPG.Api.Models;

// TODO: Add player-only behavior without duplicating Character's shared behavior.
public class Player : Character
{
    private readonly string _characterType;
    private int _lives;

    // TODO: Choose final statistics for Knight, Rogue, and Mage in CharacterSelection.
    public Player(string name, string characterType, int maxHealth, int attackPower, int lives)
        : base(name, maxHealth, attackPower)
    {
        _characterType = characterType;
        _lives = lives;
    }

    // TODO: Ask CombatSystem to calculate normal attack damage.
    public void Attack(Enemy enemy)
    {
        // TODO: Implement this action through CombatSystem instead of placing combat rules here.
    }

    // TODO: Call this after JavaScript detects that the player landed on an enemy.
    public void Stomp(Enemy enemy)
    {
        // TODO: Implement stomp results through CombatSystem.
    }

    // TODO: Decide whether losing a life should also restore health or reset a position.
    public void LoseLife()
    {
        _lives = Math.Max(0, _lives - 1);
    }

    // TODO: Use this for the lose condition after lives reach zero.
    public bool IsDefeated() => _lives <= 0 || !IsAlive();

    public string CharacterType => _characterType;
    public int Lives => _lives;
}


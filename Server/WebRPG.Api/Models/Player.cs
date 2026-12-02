namespace WebRPG.Api.Models;

// The MVP has one playable character: the Knight.
public class Player : Character
{
    private readonly string _characterType;
    private int _lives;

    // CharacterSelection supplies the Knight's starting statistics.
    public Player(string name, string characterType, int maxHealth, int attackPower, int lives)
        : base(name, maxHealth, attackPower)
    {
        _characterType = characterType;
        _lives = lives;
    }


    // CombatSystem will eventually calculate the attack result.
    public void Attack(Enemy enemy)
    {
        // STEPS TO FINISH NORMAL ATTACKING:
        // 1. Give CombatSystem a PlayerAttack method that subtracts AttackPower from the enemy.
        // 2. Call that method from Game.ProcessAction when action equals "attack".
        // 3. Keep Player as the description of the player, not the place for combat rules.
    }

    // STEPS TO FINISH LIFE RESETTING:
    // 1. Add a RestoreHealth method to Character that sets health back to max health.
    // 2. Call RestoreHealth after LoseLife when the player still has lives remaining.
    // 3. Reset the visual player position in JavaScript after the API responds.
    public void LoseLife()
    {
        _lives = Math.Max(0, _lives - 1);
    }

    // STEPS TO USE THE DEFEAT CHECK:
    // 1. Call IsDefeated from GameState.UpdateState.
    // 2. Set gameOver to true when it returns true.
    // 3. Send gameOver to JavaScript so it can display the lose message.
    public bool IsDefeated() => _lives <= 0 || !IsAlive();

    public string CharacterType => _characterType;
    public int Lives => _lives;
}


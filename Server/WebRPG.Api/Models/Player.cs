namespace WebRPG.Api.Models;

public class Player : Character
{
    private readonly string _characterType;
    private int _lives;

    public Player(string name, string characterType, int maxHealth, int attackPower, int lives)
        : base(name, maxHealth, attackPower)
    {
        _characterType = characterType;
        _lives = lives;
    }

    public string CharacterType => _characterType;
    public int Lives => _lives;

    public void Attack(Enemy enemy)
    {
        enemy.TakeDamage(AttackPower);
    }

    public void LoseLife()
    {
        _lives = Math.Max(0, _lives - 1);

        if (_lives > 0)
        {
            RestoreHealth();
        }
    }

    public bool IsDefeated() => _lives <= 0;
}


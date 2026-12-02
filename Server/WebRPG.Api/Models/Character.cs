namespace WebRPG.Api.Models;

// Shared parent for the one player character and all enemy types.
// The fields stay private so health changes happen through methods.
public abstract class Character
{
    private readonly string _name;
    private readonly int _maxHealth;
    private readonly int _attackPower;
    private int _health;

    // Player and Enemy call this constructor with their starting statistics.
    protected Character(string name, int maxHealth, int attackPower)
    {
        _name = name;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _attackPower = attackPower;
    }

    public virtual void TakeDamage(int amount)
    {
        _health -= amount;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    public bool IsAlive() => _health > 0;

    public string GetCharacterInformation() =>
        $"Name: {_name}, Health: {_health}/{_maxHealth}, Attack: {_attackPower}";

    public int AttackPower => _attackPower;
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    protected string Name => _name;
}


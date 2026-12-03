namespace WebRPG.Api.Models;

public abstract class Character
{
    private readonly string _name;
    private readonly int _maxHealth;
    private readonly int _attackPower;
    private int _health;

    protected Character(string name, int maxHealth, int attackPower)
    {
        _name = name;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _attackPower = attackPower;
    }

    public string Name => _name;
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public int AttackPower => _attackPower;

    public virtual void TakeDamage(int amount)
    {
        _health -= amount;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    public void RestoreHealth()
    {
        _health = _maxHealth;
    }

    public bool IsAlive() => _health > 0;

    public string GetCharacterInformation() =>
        $"Name: {_name}, Health: {_health}/{_maxHealth}, Attack: {_attackPower}";
}


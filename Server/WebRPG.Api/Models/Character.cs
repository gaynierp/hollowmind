namespace WebRPG.Api.Models;

// TODO: This abstract class is the shared parent for Player and Enemy.
// TODO: Keep the fields private so other classes cannot change health directly.
public abstract class Character
{
    private string _name;
    private int _maxHealth;
    private int _attackPower;
    private int _health;

    // TODO: Call this constructor from every child class with that character's values.
    protected Character(string name, int maxHealth, int attackPower)
    {
        _name = name;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _attackPower = attackPower;
    }

    // TODO: Decide whether invalid or negative damage should be ignored or rejected.
    public virtual void TakeDamage(int amount)
    {
        _health = Math.Max(0, _health - Math.Max(0, amount));
    }

    // TODO: Use this method whenever combat needs to know if the character can act.
    public bool IsAlive() => _health > 0;

    // TODO: Replace this temporary string with a response model if the API needs richer JSON.
    public string GetCharacterInformation() =>
        $"Name: {_name}, Health: {_health}/{_maxHealth}, Attack: {_attackPower}";

    // TODO: Add carefully named protected getters when child classes need these values.
    protected int AttackPower => _attackPower;
    protected int Health => _health;
    protected string Name => _name;
}


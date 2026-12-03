namespace WebRPG.Api.Models;

public abstract class Enemy : Character
{
    private readonly int _movementSpeed;
    private readonly int _xPosition;
    private readonly int _yPosition;

    protected Enemy(
        string name,
        int maxHealth,
        int attackPower,
        int movementSpeed,
        int xPosition,
        int yPosition)
        : base(name, maxHealth, attackPower)
    {
        _movementSpeed = movementSpeed;
        _xPosition = xPosition;
        _yPosition = yPosition;
    }

    public int MovementSpeed => _movementSpeed;
    public int XPosition => _xPosition;
    public int YPosition => _yPosition;

    public virtual void AttackPlayer(Player player)
    {
        player.TakeDamage(AttackPower);
    }

    public virtual string GetEnemyInformation() =>
        $"{GetType().Name}: Speed {_movementSpeed}, {GetCharacterInformation()}";
}


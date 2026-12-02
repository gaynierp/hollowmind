namespace WebRPG.Api.Models;

// TODO: Keep Enemy abstract so the game creates specific enemy types instead.
public abstract class Enemy : Character
{
    private readonly int _movementSpeed;

    protected Enemy(string name, int maxHealth, int attackPower, int movementSpeed)
        : base(name, maxHealth, attackPower)
    {
        _movementSpeed = movementSpeed;
    }

    // TODO: Let each enemy type specialize this behavior with override.
    public virtual void AttackPlayer(Player player)
    {
        // TODO: Route the actual damage calculation through CombatSystem.
    }

    // TODO: Add enemy-specific information needed by the frontend.
    public virtual string GetEnemyInformation() =>
        $"{GetType().Name}: Speed {_movementSpeed}, {GetCharacterInformation()}";

    public int MovementSpeed => _movementSpeed;
}


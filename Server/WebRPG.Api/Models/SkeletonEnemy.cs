namespace WebRPG.Api.Models;

// TODO: This class demonstrates a second Enemy implementation.
public class SkeletonEnemy : Enemy
{
    public SkeletonEnemy(string name = "Skeleton")
        : base(name, maxHealth: 60, attackPower: 10, movementSpeed: 2)
    {
    }

    // TODO: Give skeletons their own attack behavior when the game rules are decided.
    public override void AttackPlayer(Player player)
    {
        // TODO: Use CombatSystem for the shared damage calculation.
    }

    public override string GetEnemyInformation() =>
        $"Skeleton: {GetCharacterInformation()}, Speed {MovementSpeed}";
}


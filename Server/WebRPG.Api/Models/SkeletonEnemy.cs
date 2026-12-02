namespace WebRPG.Api.Models;

// STEPS THIS CLASS DEMONSTRATES:
// 1. SkeletonEnemy inherits the common Enemy behavior.
// 2. The Skeleton has more health, stronger attacks, and slower movement.
// 3. It can be used through the Enemy type to demonstrate polymorphism.
public class SkeletonEnemy : Enemy
{
    public SkeletonEnemy(string name = "Skeleton")
        : base(name, maxHealth: 60, attackPower: 10, movementSpeed: 2)
    {
    }

    // STEPS TO CUSTOMIZE SKELETON ATTACKING:
    // 1. Decide what makes a Skeleton attack different from a Goblin.
    // 2. Use CombatSystem for the damage calculation.
    // 3. Keep this override small and specific to Skeleton behavior.
    public override void AttackPlayer(Player player)
    {
        // STEPS:
        // 1. Call the shared enemy attack rule from CombatSystem.
        // 2. Pass this Skeleton and the player as the two arguments.
    }

    public override string GetEnemyInformation() =>
        $"Skeleton: {GetCharacterInformation()}, Speed {MovementSpeed}";
}


namespace WebRPG.Api.Models;

// STEPS THIS CLASS DEMONSTRATES:
// 1. GoblinEnemy inherits shared fields and methods from Enemy.
// 2. The Goblin uses lower health, weaker attacks, and faster movement.
// 3. A Goblin can be stored in the same List<Enemy> as a SkeletonEnemy.
public class GoblinEnemy : Enemy
{
    public GoblinEnemy(string name = "Goblin")
        : base(name, maxHealth: 30, attackPower: 5, movementSpeed: 4)
    {
    }

    // STEPS TO CUSTOMIZE GOBLIN ATTACKING:
    // 1. Decide what makes a Goblin attack different from a Skeleton.
    // 2. Use CombatSystem for the damage calculation.
    // 3. Keep this override small and specific to Goblin behavior.
    public override void AttackPlayer(Player player)
    {
        // STEPS:
        // 1. Call the shared enemy attack rule from CombatSystem.
        // 2. Pass this Goblin and the player as the two arguments.
    }

    public override string GetEnemyInformation() =>
        $"Goblin: {GetCharacterInformation()}, Speed {MovementSpeed}";
}


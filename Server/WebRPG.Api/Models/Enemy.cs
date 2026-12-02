namespace WebRPG.Api.Models;

// STEPS TO UNDERSTAND THIS ABSTRACT CLASS:
// 1. Keep Enemy abstract so the game creates GoblinEnemy or SkeletonEnemy objects.
// 2. Store movementSpeed here because both enemy types need it.
// 3. Put differences between enemy types in their child classes.
public abstract class Enemy : Character
{
    private readonly int _movementSpeed;

    protected Enemy(string name, int maxHealth, int attackPower, int movementSpeed)
        : base(name, maxHealth, attackPower)
    {
        _movementSpeed = movementSpeed;
    }

    // STEPS TO USE POLYMORPHISM:
    // 1. Leave this method virtual so child classes can use override.
    // 2. Store GoblinEnemy and SkeletonEnemy in the same List<Enemy>.
    // 3. Call enemy.AttackPlayer(player) without checking the exact enemy type.
    public virtual void AttackPlayer(Player player)
    {
        // STEPS TO FINISH THIS METHOD:
        // 1. Move the actual damage calculation to CombatSystem.EnemyAttack.
        // 2. Call that method from Game.ProcessAction when an enemy attack is needed.
        // 3. Leave this method as the shared enemy behavior or override it in child classes.
    }

    // STEPS TO SEND ENEMY DATA:
    // 1. Include the enemy name, health, type, and movement speed in the returned data.
    // 2. Let GameState include this information in its API response.
    // 3. Let JavaScript use the data to draw the correct enemy.
    public virtual string GetEnemyInformation() =>
        $"{GetType().Name}: Speed {_movementSpeed}, {GetCharacterInformation()}";

    public int MovementSpeed => _movementSpeed;
}


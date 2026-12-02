namespace WebRPG.Api.Models;

// TODO: This class demonstrates inheritance and polymorphism.
public class GoblinEnemy : Enemy
{
    public GoblinEnemy(string name = "Goblin")
        : base(name, maxHealth: 30, attackPower: 5, movementSpeed: 4)
    {
    }

    // TODO: Give goblins their own attack behavior when the game rules are decided.
    public override void AttackPlayer(Player player)
    {
        // TODO: Use CombatSystem for the shared damage calculation.
    }

    public override string GetEnemyInformation() =>
        $"Goblin: {GetCharacterInformation()}, Speed {MovementSpeed}";
}


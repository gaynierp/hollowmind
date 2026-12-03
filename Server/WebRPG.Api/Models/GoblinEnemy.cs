namespace WebRPG.Api.Models;

public class GoblinEnemy : Enemy
{
    public GoblinEnemy(string name, int xPosition, int yPosition)
        : base(
            name,
            maxHealth: 30,
            attackPower: 5,
            movementSpeed: 4,
            xPosition,
            yPosition)
    {
    }

    public override string GetEnemyInformation() =>
        $"Goblin: {GetCharacterInformation()}, Speed {MovementSpeed}";
}


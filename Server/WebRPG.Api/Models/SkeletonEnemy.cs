namespace WebRPG.Api.Models;

public class SkeletonEnemy : Enemy
{
    public SkeletonEnemy(string name, int xPosition, int yPosition)
        : base(
            name,
            maxHealth: 60,
            attackPower: 10,
            movementSpeed: 2,
            xPosition,
            yPosition)
    {
    }

    public override string GetEnemyInformation() =>
        $"Skeleton: {GetCharacterInformation()}, Speed {MovementSpeed}";
}


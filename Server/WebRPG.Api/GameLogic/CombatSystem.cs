using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// TODO: Keep combat calculations here instead of putting them in the controller.
public class CombatSystem
{
    // TODO: Check both characters, apply the player's attack power, and report the result.
    public string PlayerAttack(Player player, Enemy enemy)
    {
        return "TODO: calculate a normal player attack.";
    }

    // TODO: Use a separate stomp rule, such as bonus damage or instant defeat.
    public string PlayerStomp(Player player, Enemy enemy)
    {
        return "TODO: calculate a stomp result.";
    }

    // TODO: Apply enemy damage, then decide when the player loses a life.
    public string EnemyAttack(Enemy enemy, Player player)
    {
        return "TODO: calculate an enemy attack.";
    }

    // TODO: Mark or remove defeated enemies without breaking the level's enemy list.
    public void DefeatEnemy(Enemy enemy)
    {
        // TODO: Add the defeated-enemy rule here.
    }
}


using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

public class CombatSystem
{
    public string PlayerAttack(Player player, Enemy enemy)
    {
        if (!player.IsAlive())
        {
            return "The player cannot attack because the current life is defeated.";
        }

        if (!enemy.IsAlive())
        {
            return "The enemy has already been defeated.";
        }

        player.Attack(enemy);

        if (!enemy.IsAlive())
        {
            DefeatEnemy(enemy);
            return $"{enemy.Name} was defeated by the sword slash.";
        }

        return $"The Knight slashed {enemy.Name}.";
    }

    public string EnemyAttack(Enemy enemy, Player player)
    {
        if (!enemy.IsAlive())
        {
            return "The enemy has already been defeated.";
        }

        if (!player.IsAlive())
        {
            return "The player is already defeated for this life.";
        }

        enemy.AttackPlayer(player);

        if (!player.IsAlive())
        {
            player.LoseLife();

            if (player.IsDefeated())
            {
                return "The Knight lost the final life.";
            }

            return $"The Knight lost a life. {player.Lives} lives remain.";
        }

        return $"{enemy.Name} attacked the Knight.";
    }

    public void DefeatEnemy(Enemy enemy)
    {
        // A defeated enemy remains in the level with zero health.
        // GameState uses IsAlive() to ignore it when checking victory.
    }
}


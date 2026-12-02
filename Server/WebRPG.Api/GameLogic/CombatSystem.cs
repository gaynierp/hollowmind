using WebRPG.Api.Models;

namespace WebRPG.Api.GameLogic;

// STEPS FOR THIS CLASS:
// 1. Put all health-changing combat rules in this class.
// 2. Let Game call these methods after receiving an important action.
// 3. Keep the controller limited to receiving HTTP requests and returning responses.
public class CombatSystem
{
    // STEPS TO WRITE THE SWORD SLASH:
    // 1. Check that player and enemy are alive.
    // 2. Treat the player's normal attack as a sword slash.
    // 3. Apply the player's attack power to the enemy with enemy.TakeDamage(...).
    // 4. Check enemy.IsAlive() after the damage.
    // 5. Return a message or result that tells Game whether the enemy was defeated.
    public string PlayerAttack(Player player, Enemy enemy)
    {
        if (!player.IsAlive())
        {
            return "The player cannot attack because they are defeated.";
        }
    
        if (!enemy.IsAlive())
        {
            return "The enemy has already been defeated.";
        }
    
        enemy.TakeDamage(player.AttackPower);
    
        if (!enemy.IsAlive())
        {
            DefeatEnemy(enemy);
            return "The enemy was defeated.";
        }
    
        return "The player attacked the enemy.";
    }

    // STEPS TO WRITE ENEMY ATTACK:
    // 1. Check that both the enemy and player are alive.
    // 2. Apply the enemy's attack power to the player.
    // 3. If the player is defeated, call player.LoseLife().
    // 4. Return a result that tells Game the player's new condition.
    public string EnemyAttack(Enemy enemy, Player player)
    {
        return "Not implemented: calculate an enemy attack.";
    }

    // STEPS TO FINISH ENEMY DEFEAT:
    // 1. Confirm enemy.IsAlive() is false.
    // 2. Decide whether to remove the enemy or leave it in the list as inactive.
    // 3. Make GameState ignore defeated enemies when checking victory.
    public void DefeatEnemy(Enemy enemy)
    {
        // Write the defeated-enemy rule here.
    }
}


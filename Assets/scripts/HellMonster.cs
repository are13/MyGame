

public class HellMonster : RemoteAttackEnemy
{
    
    public void attack(LivingEntity attacker, float damage)
    {

        hurt(damage);
    }
}
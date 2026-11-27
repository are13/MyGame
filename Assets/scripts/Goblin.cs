

using System.Collections.Generic;
using UnityEngine;

public class Goblin : enemy
{
    
    public float attackRange;

    public void setAttacking()
    {
        
        GameManager.manager.gameObjPoolManager.swordSlashPool.GetSlash(transform.position,Quaternion.identity,animator);
    }
    public void doDamage()
    {
        var livingEnetities = Physics2D.OverlapCircleAll(transform.position,attackRange);
        foreach (var e in livingEnetities)
        {
            
            if(e is IAttackAble attackAble)
            {
                attackAble.attack(this,damage);
            }
        }
    }

    public override void trackPlayer()
    {
        
        
    }

    public void endAttack(){}
    
}


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Goblin : enemy
{
    
    public float attackRange;
    public Grid grid;
    public Tilemap obstacles;
    public Tilemap ground;
    // public LivingEntity target;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (player != null)
        {
            
        }
    }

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

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    public void endAttack(){}
    
}
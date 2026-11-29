

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Goblin : enemy, IAttackAble
{
    
    public float attackRange;
    public Grid grid;
    public Tilemap obstacles;
    public Tilemap ground;
    public float HEALTH_BAR_OFFSET;
    List<Vector3Int> path;
    public float pathFindGap = 0.5f;
    float pathFindTimer;
    // public LivingEntity target;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (player != null && pathFindTimer <= 0)
        {
            searchTarget();
            path = AStarPathFinder.find(grid.WorldToCell(transform.position),grid.WorldToCell(player.transform.position),ground,obstacles);
            pathFindTimer = pathFindGap;
        }else pathFindTimer -= Time.fixedDeltaTime;
        trackAndAttackTarget();
        
    }

    protected override void Update()
    {
        base.Update();
        if(selfRb.linearVelocity.magnitude > 1E-3)
        {
            clearWalkingState();
            animator.SetBool(isWalking,true);
            if(selfRb.linearVelocityX < 0) animator.SetBool(isWalkingL,true);
            else if(selfRb.linearVelocityX > 0) animator.SetBool(isWalkingR,true);
            else if(selfRb.linearVelocityY < 0) animator.SetBool(isWalkingF,true);
            else if(selfRb.linearVelocityY > 0) animator.SetBool(isWalkingB,true);
        }else animator.SetBool(isWalking,false);
    }

    void LateUpdate()
    {
        if(healthBar != null && Camera.main != null) healthBar.transform.position = Camera.main.WorldToScreenPoint(transform.position);
    }

    void clearWalkingState()
    {
        
        animator.SetBool(isWalkingB,false);
        animator.SetBool(isWalkingR,false);
        animator.SetBool(isWalkingL,false);
        animator.SetBool(isWalkingF,false);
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

    public void tryAttack()
    {
        

    }

    public void searchTarget()
    {
        
        var playerFound = FindAnyObjectByType<Player>();
        // var near = Vector2.Distance(playerFound.transform.position,transform.position);
        // var others = FindObjectsByType<IPlayerHelper>();
        player = playerFound;
        // print(player);
    }

    public override void trackAndAttackTarget()
    {
        // print(path);
        if(path == null) return;
        if(path.Count <= 0)
        {
            animator.SetBool(isAttacking,true);
            selfRb.linearVelocity = Vector2.zero;
        }
        var nPos = grid.CellToWorld(path[0]);
        selfRb.linearVelocity = (new Vector2(nPos.x - transform.position.x , nPos.y - transform.position.y))*speed;
        path.RemoveAt(0);
    }

    public void attack(LivingEntity attacker,float damage)
    {
        
        hurt(damage);
    }

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    public void endAttack(){}
    
}
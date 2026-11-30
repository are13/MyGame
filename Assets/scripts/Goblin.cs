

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
        // print(player);
        if (pathFindTimer <= 0)
        {
            searchTarget();
            if (player != null)
            {
                path = AStarPathFinder.find(grid.WorldToCell(transform.position), grid.WorldToCell(player.transform.position), ground, obstacles);
                //******changed******* find 返回的路径首元素是小怪自己所在的格，先剔掉，否则第一帧会朝自己脚下走一步
                if (path != null && path.Count > 0 && path[0] == grid.WorldToCell(transform.position)) path.RemoveAt(0);
            }
            pathFindTimer = pathFindGap;
        }
        else pathFindTimer -= Time.fixedDeltaTime;
        trackAndAttackTarget();

    }

    protected override void Update()
    {
        base.Update();
        if (selfRb.linearVelocity.magnitude > 1E-3)
        {
            clearWalkingState();
            animator.SetBool(isWalking, true);
            if (selfRb.linearVelocityX < -1E-3) animator.SetBool(isWalkingL, true);
            else if (selfRb.linearVelocityX > 1E-3) animator.SetBool(isWalkingR, true);
            else if (selfRb.linearVelocityY < -1E-3) animator.SetBool(isWalkingF, true);
            if (selfRb.linearVelocityY > 1E-3) animator.SetBool(isWalkingB, true);
        }
        else animator.SetBool(isWalking, false);
    }

    void LateUpdate()
    {
        if (healthBar != null && Camera.main != null) healthBar.transform.position = Camera.main.WorldToScreenPoint(new Vector3(transform.position.x,transform.position.y+HEALTH_BAR_OFFSET,transform.position.z));
    }

    void clearWalkingState()
    {

        animator.SetBool(isWalkingB, false);
        animator.SetBool(isWalkingR, false);
        animator.SetBool(isWalkingL, false);
        animator.SetBool(isWalkingF, false);
    }

    public void setAttacking()
    {

        GameManager.manager.gameObjPoolManager.swordSlashPool.GetSlash(transform.position, Quaternion.identity, animator);
    }
    public void doDamage()
    {
        var livingEnetities = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (var e in livingEnetities)
        {

            if (e is IAttackAble attackAble)
            {
                attackAble.attack(this, damage);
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
        // print(path.Count);
        //******changed******* 原来 null 时直接 return，上一帧残留的 linearVelocity 会让小怪一直滑行；这里把速度归零
        if (path == null) { selfRb.linearVelocity = Vector2.zero; return; }
        if (path.Count <= 0)
        {
            animator.SetBool(isAttacking, true);
            selfRb.linearVelocity = Vector2.zero;
            //******changed******* 原来这里没有 return，路径耗尽后紧接着还会执行 path[0]，必然 IndexOutOfRangeException
            return;
        }
        //******changed******* CellToWorld 返回的是格子左下角（正好压在格子边界上，追击时会围着角点来回过冲）；改用格心（tileAnchor 为 0.5,0.5）
        var nPos = ground.GetCellCenterWorld(path[0]);
        // nPos.x -= grid.cellSize.x/2;
        // nPos.y -= grid.cellSize.y/2;
        selfRb.linearVelocity = new Vector2(nPos.x - transform.position.x, nPos.y - transform.position.y).normalized * speed;
        //******changed******* 原来每帧无条件 RemoveAt(0)，还没走到路点就把整条路吃光；改为进入该路点所在格后才删
        // if (isInCell(path[0],grid.cellSize,grid.WorldToCell(transform.position))) path.RemoveAt(0);
        var t = grid.WorldToCell(transform.position);
        // t.x -= (int)(grid.cellSize.x/2);
        // t.y -= (int)(grid.cellSize.y/2);

        if (t == path[0]) path.RemoveAt(0);
        print(path.Count);
    }

    bool isInCell(Vector3Int cell_left , Vector3 cell_size, Vector3 pos)
    {
        // print(path.Count);
        // print((pos.x >= cell_left.x && pos.x < cell_left.x + cell_size.x) && (pos.y >= cell_left.y && pos.y < cell_left.y + cell_size.y));
        return (pos.x >= cell_left.x && pos.x < cell_left.x + cell_size.x) && (pos.y >= cell_left.y && pos.y < cell_left.y + cell_size.y);
    }

    public void attack(LivingEntity attacker, float damage)
    {

        hurt(damage);
    }

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    public void endAttack() { }

}
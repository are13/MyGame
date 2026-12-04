

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class Goblin : enemy, IAttackAble
{

    public float attackRange;

    public float HEALTH_BAR_OFFSET;
    List<Vector3Int> path;
    public float pathFindGap = 0.5f;
    //******changed******* 到达路点的距离阈值：小于它就算到点，直接切下一个路点，避免在目标点附近来回过冲
    public float arriveDistance = 0.1f;
    public float slashPosition;
    // public float attackPoint = 0.3f;
    // public readonly int attackPointAnime = Animator.StringToHash("AttackPoint");
    float pathFindTimer;
    WalkingDirState walkingDir;
    // IObjectPool<Goblin> ownPool;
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
        updateWalkingState(false);
        if (!isAttackState && selfRb.linearVelocity.magnitude > 1E-3)
        {
            // animator.SetBool(isWalking, true);
            if (selfRb.linearVelocityX < -1E-3) walkingDir = WalkingDirState.LEFT;
            else if (selfRb.linearVelocityX > 1E-3) walkingDir = WalkingDirState.RIGHT;
            else if (selfRb.linearVelocityY < -1E-3) walkingDir = WalkingDirState.BACK;
            else if (selfRb.linearVelocityY > 1E-3) walkingDir = WalkingDirState.FRONT;
            updateWalkingState();
        }
        else walkingDir = WalkingDirState.STOP;
    }

    void LateUpdate()
    {
        if (healthBar != null && Camera.main != null) healthBar.transform.position = Camera.main.WorldToScreenPoint(new Vector3(transform.position.x, transform.position.y + HEALTH_BAR_OFFSET, transform.position.z));
    }

    void updateWalkingState(bool b = true)
    {

        if (walkingDir == WalkingDirState.STOP) return;
        animator.SetBool(walkingDirs[(int)walkingDir], b);
    }

    // public void beginAttackPoint()
    // {

    //     animator.SetBool(attackPointAnime,true);
    // }

    public void setAttacking()
    {

        isAttackState = true;

        var relatedDir = (player.transform.position - transform.position).normalized;

        var degAngle = Mathf.Atan2(relatedDir.y, relatedDir.x) * Mathf.Rad2Deg;
        var spawnPos = transform.position + relatedDir * slashPosition;
        GameManager.manager.gameObjPoolManager.swordSlashPool.GetSlash(spawnPos, Quaternion.Euler(0, 0, degAngle), animator);

        // animator.SetBool(attackPointAnime,false);
    }
    public void doDamage()
    {
        var livingEnetities = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (var e in livingEnetities)
        {
            if (e.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                if (e.gameObject == gameObject || attackAble is enemy) continue;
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
        if(isAttackState) return;
        if (path.Count <= 0)
        {

            var related = player.transform.position - transform.position;
            if (related.magnitude <= attackRange)
            {

                if (attackTimer > 0) return;
                attackTimer = attackCD;
            }else selfRb.linearVelocity = related.normalized * speed;

            //******changed******* attackTimer 在 LivingEntity.FixedUpdate 里已经每帧递减，这里不再重复减（否则 attackCD 实际只有一半）
            animator.SetBool(isAttacking, true);
            selfRb.linearVelocity = Vector2.zero;
            //******changed******* 原来这里没有 return，路径耗尽后紧接着还会执行 path[0]，必然 IndexOutOfRangeException
            return;
        }
        //******changed******* CellToWorld 返回的是格子左下角（正好压在格子边界上，追击时会围着角点来回过冲）；改用格心（tileAnchor 为 0.5,0.5）
        var nPos = ground.GetCellCenterWorld(path[0]);
        //******changed******* 固定 normalized*speed 在贴近目标时会一步迈过目标点（过冲），方向每帧反转；改成按距离限速 + 到达阈值
        var delta = new Vector2(nPos.x - transform.position.x, nPos.y - transform.position.y);
        if (delta.magnitude <= arriveDistance)
        {
            selfRb.linearVelocity = Vector2.zero;
            path.RemoveAt(0);
            return;
        }
        //******changed******* 远处仍以 speed 为上限，临近目标时按 dist/fixedDeltaTime 减速，一步正好落在目标上、不会迈过去
        selfRb.linearVelocity = delta.normalized * Mathf.Min(speed, delta.magnitude / Time.fixedDeltaTime);
        //******changed******* 原来每帧无条件 RemoveAt(0)，还没走到路点就把整条路吃光；改为进入该路点所在格后才删
        var t = grid.WorldToCell(transform.position);

        if (t == path[0]) path.RemoveAt(0);
        // print(path.Count);
    }

    bool isInCell(Vector3Int cell_left, Vector3 cell_size, Vector3 pos)
    {
        // print(path.Count);
        // print((pos.x >= cell_left.x && pos.x < cell_left.x + cell_size.x) && (pos.y >= cell_left.y && pos.y < cell_left.y + cell_size.y));
        return (pos.x >= cell_left.x && pos.x < cell_left.x + cell_size.x) && (pos.y >= cell_left.y && pos.y < cell_left.y + cell_size.y);
    }

    public void attack(LivingEntity attacker, float damage)
    {

        if (attacker == this) return;
        hurt(damage);
        // if (currentHealth <= 0) Destroy(gameObject, 0.4f);
    }

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    public void endAttack()
    {

        // print("Invoked");
        animator.SetBool(isAttacking, false);
        isAttackState = false;
    }



    // public void setPool(IObjectPool<Goblin> pool) => ownPool = pool;

    public override void onSpawn(Vector3 position, float hp=-1, float maxHp=-1)
    {

        base.onSpawn(position,hp,maxHp);
        isAttackState = false;
        updateWalkingState(false);
        walkingDir = WalkingDirState.STOP;
    }

    public override void hurt(float damage)
    {
        base.hurt(damage);
        if (currentHealth <= 0)
        {
            ownPool?.Release(this);
        }
    }

}
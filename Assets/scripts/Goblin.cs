

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class Goblin : enemy, IAttackAble, INearAttackable
{

    [field: SerializeField]
    public float attackRange { set; get; }

    List<Vector3Int> path;
    public float pathFindGap = 0.5f;
    //******changed******* 到达路点的距离阈值：小于它就算到点，直接切下一个路点，避免在目标点附近来回过冲
    public float arriveDistance = 0.1f;
    public float slashPosition;
    float pathFindTimer;

    //********changed********* 行走动画的 state 名（控制器里 state 还在，只是不再用 transition 过渡）
    static readonly int animWalkBack = Animator.StringToHash("walk_back");
    static readonly int animWalkRight = Animator.StringToHash("walk_right");
    static readonly int animWalkFront = Animator.StringToHash("walk_front");
    static readonly int animWalkLeft = Animator.StringToHash("walk_left");
    const int wanderTries = 5;

    // IObjectPool<Goblin> ownPool;
    // public LivingEntity target;

    //********changed********* 原来 FixedUpdate 里的寻路逻辑，挪成 TRACK 状态调用的动作
    public override void updatePath(float deltaTime)
    {
        if (pathFindTimer > 0f)
        {
            pathFindTimer -= deltaTime;
            return;
        }

        searchTarget();
        if (player != null)
        {
            path = AStarPathFinder.find(grid.WorldToCell(transform.position), grid.WorldToCell(player.transform.position), ground, obstacles);
            //******changed******* find 返回的路径首元素是小怪自己所在的格，先剔掉，否则第一帧会朝自己脚下走一步
            if (path != null && path.Count > 0 && path[0] == grid.WorldToCell(transform.position)) path.RemoveAt(0);
        }
        pathFindTimer = pathFindGap;
    }

    //********changed********* 方向 → 行走动画（去重交给 EnemyTrack：方向没变不会重复 Play）
    public override int getMoveAnim(WalkingDirState dir)
    {
        switch (dir)
        {
            case WalkingDirState.LEFT: return animWalkLeft;
            case WalkingDirState.RIGHT: return animWalkRight;
            case WalkingDirState.BACK: return animWalkBack;
            case WalkingDirState.FRONT: return animWalkFront;
            default: return idleAnim;
        }
    }

    //********changed********* 攻击距离交给状态机判（原来写在 moveToTarget 里）
    public override float getAttackRange() => attackRange;

    public override void setAttacking()
    {
        base.setAttacking();

        var relatedDir = (player.transform.position - transform.position).normalized;

        // var degAngle = Mathf.Atan2(relatedDir.y, relatedDir.x) * Mathf.Rad2Deg;
        var spawnPos = transform.position + relatedDir * slashPosition;
        GameManager.manager.gameObjPoolManager.swordSlashPool.GetSlash(spawnPos, Quaternion.Euler(0, 0, Maths.getAngleRelated(relatedDir)));

        // animator.SetBool(attackPointAnime,false);
    }

    public override void dealDamage()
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

    protected bool followPath(float deltaTime, float speedScale = 1f)
    {
        if (path == null || path.Count <= 0)
        {
            stopMove();
            return false;
        }

        var nPos = ground.GetCellCenterWorld(path[0]);
        var delta = new Vector2(nPos.x - transform.position.x, nPos.y - transform.position.y);

        if (delta.magnitude <= arriveDistance)
        {
            stopMove();
            path.RemoveAt(0);
            return path.Count > 0;
        }

        selfRb.linearVelocity = delta.normalized * Mathf.Min(speed * speedScale, delta.magnitude / Time.fixedDeltaTime);

        if (grid.WorldToCell(transform.position) == path[0]) path.RemoveAt(0);

        return true;
    }

    public override void moveToTarget(float deltaTime)
    {
        if (isAttackState) return;

        followPath(deltaTime);
    }

    public override bool beginWander()
    {
        if (grid == null || ground == null || obstacles == null) return false;

        var start = getPos();

        // wanderRadius 是世界单位，换算成格子偏移
        float cellSize = grid.cellSize.x > 0f ? grid.cellSize.x : 1f;
        int cellRadius = Mathf.Max(1, Mathf.CeilToInt(wanderRadius / cellSize));

        for (int i = 0; i < wanderTries; i++)
        {
            var target = new Vector3Int(
                start.x + Random.Range(-cellRadius, cellRadius + 1),
                start.y + Random.Range(-cellRadius, cellRadius + 1),
                0);

            if (target == start) continue;
            if (!AStarPathFinder.isValidCell(target, ground, obstacles)) continue;

            var newPath = AStarPathFinder.find(start, target, ground, obstacles);
            if (newPath == null || newPath.Count <= 0) continue;

            if (newPath[0] == start) newPath.RemoveAt(0);
            if (newPath.Count <= 0) continue;

            path = newPath;
            wanderTimer = wanderDuration;
            return true;
        }
        path = null;
        return false;
    }

    public override bool tryWander(float deltaTime)
    {
        wanderTimer -= deltaTime;
        if (wanderTimer <= 0f)
        {
            path = null;
            stopMove();
            return false;
        }

        return followPath(deltaTime, wanderSpeedScale);
    }
    public void attack(LivingEntity attacker, float damage)
    {

        if (attacker == this) return;
        hurt(damage);
        // if (currentHealth <= 0) Destroy(gameObject, 0.4f);
    }

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    // public void setPool(IObjectPool<Goblin> pool) => ownPool = pool;

    public override void onSpawn(Vector3 position, float hp = -1, float maxHp = -1)
    {

        base.onSpawn(position, hp, maxHp);
        isAttackState = false;
    }

    public override void hurt(float damage)
    {
        base.hurt(damage);
        // if (isDie)
        // {
        //     ownPool?.Release(this);
        // }
    }

}
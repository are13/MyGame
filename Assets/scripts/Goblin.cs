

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
    public float arriveDistance = 0.1f;
    public float slashPosition;
    public override bool hasAttackAnimation => false;
    float pathFindTimer;

    //walk directions
    static readonly int animWalkBack = Animator.StringToHash("walk_back");
    static readonly int animWalkRight = Animator.StringToHash("walk_right");
    static readonly int animWalkFront = Animator.StringToHash("walk_front");
    static readonly int animWalkLeft = Animator.StringToHash("walk_left");
    const int wanderTries = 5;

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        // print(stateMachine.currentType);
        // print(path?.Count);
        // print(isTargetDetected);
    }

    public override void updatePath(float deltaTime)
    {
        if (pathFindTimer > 0f)
        {
            pathFindTimer -= deltaTime;
            return;
        }
        // searchTarget();
        if (player != null)
        {
            path = AStarPathFinder.find(grid.WorldToCell(transform.position), grid.WorldToCell(player.transform.position), ground, obstacles);
            if (path != null && path.Count > 0 && path[0] == grid.WorldToCell(transform.position)) path.RemoveAt(0);
        }
        pathFindTimer = pathFindGap;
    }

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
        print("ff");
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

    //********changed********* 移动动作沿用老名字 trackTarget（TRACK 状态每物理帧调），deltaTime 由状态机传进来
    public override void trackTarget(float deltaTime)
    {
        if (isAttackState) return;

        followPath(deltaTime);
    }

    public override bool beginWander()
    {
        if (grid == null || ground == null || obstacles == null) return false;

        var start = getPos();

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
            pathFindTimer = 0f;
            wanderTimer = wanderGap;
            stopMove();
            return false;
        }

        return followPath(deltaTime, wanderSpeedScale);
    }
    public override void onWanderExit()
    {
        path = null;
        pathFindTimer = 0f;
        wanderTimer = wanderGap;
    }

    public void attack(LivingEntity attacker, float damage)
    {

        if (attacker == this) return;
        hurt(damage);
        // if (currentHealth <= 0) Destroy(gameObject, 0.4f);
    }

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    public override void onSpawn(Vector3 position, float hp = -1, float maxHp = -1)
    {

        base.onSpawn(position, hp, maxHp);
        isAttackState = false;
    }

    public override void hurt(float damage)
    {
        base.hurt(damage);
    }

}
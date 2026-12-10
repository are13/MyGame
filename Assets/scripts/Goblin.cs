

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class Goblin : enemy, IAttackAble, INearAttackable
{

    [field : SerializeField]
    public float attackRange {set;get;}

    List<Vector3Int> path;
    public float pathFindGap = 0.5f;
    //******changed******* 到达路点的距离阈值：小于它就算到点，直接切下一个路点，避免在目标点附近来回过冲
    public float arriveDistance = 0.1f;
    public float slashPosition;
    float pathFindTimer;
    WalkingDirState walkingDir;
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

    //********changed********* 原来 Update 里的行走动画，挪成表现层动作（enemy.Update 每帧调）
    public override void updateWalkAnimation()
    {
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


    void updateWalkingState(bool b = true)
    {

        if (walkingDir == WalkingDirState.STOP) return;
        animator.SetBool(walkingDirs[(int)walkingDir], b);
    }

    public override void beginAttack()
    {
        base.beginAttack();
        animator.SetBool(isAttacking, true);
    }

    //********changed********* 攻击距离交给状态机判（原来写在 moveToTarget 里）
    public override float getAttackRange() => attackRange;

    //********changed********* 动画事件 t=0：状态切换交给 base（进 ATTACK），这里只负责生成刀光
    public override void setAttacking()
    {
        base.setAttacking();

        var relatedDir = (player.transform.position - transform.position).normalized;

        // var degAngle = Mathf.Atan2(relatedDir.y, relatedDir.x) * Mathf.Rad2Deg;
        var spawnPos = transform.position + relatedDir * slashPosition;
        GameManager.manager.gameObjPoolManager.swordSlashPool.GetSlash(spawnPos, Quaternion.Euler(0, 0, Maths.getAngleRelated(relatedDir)), animator);

        // animator.SetBool(attackPointAnime,false);
    }

    //********changed********* 原来的 doDamage()，改成"伤害判定"动作：动画事件 doDamage 由 base 转发进来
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

    //********changed********* 原来是 trackTarget()（由 Goblin.FixedUpdate 每帧调），现在改成状态机调用的移动动作
    public override void moveToTarget(float deltaTime)
    {
        // print(path.Count);
        //******changed******* 原来 null 时直接 return，上一帧残留的 linearVelocity 会让小怪一直滑行；这里把速度归零
        if (path == null) { selfRb.linearVelocity = Vector2.zero; return; }
        if(isAttackState) return;
        if (path.Count <= 0)
        {
            //********changed********* 攻击决策挪到 EnemyTrack / canBeginAttack，这里只负责"到点了就停住"
            selfRb.linearVelocity = Vector2.zero;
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
    public void attack(LivingEntity attacker, float damage)
    {

        if (attacker == this) return;
        hurt(damage);
        // if (currentHealth <= 0) Destroy(gameObject, 0.4f);
    }

    public virtual Vector3Int getPos() => grid.WorldToCell(transform.position);

    //********changed********* endAttack() 挪到 enemy 基类（动画事件仍然绑同一个名字），收尾工作统一在 ATTACK.onExit 里做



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
        // if (isDie)
        // {
        //     ownPool?.Release(this);
        // }
    }

}
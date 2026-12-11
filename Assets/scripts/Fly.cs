
using System;
using UnityEngine;

public class Fly : enemy, IAttackAble, INearAttackable
{

    [field: SerializeField]
    public float attackRange { set; get; } = 1.5f;
    // public Rigidbody2D visionRb;

    //********changed********* searchGap / searchTimer 都在 enemy 基类了（prefab 里配的 searchGap: 0.3 会直接作用到基类字段）

    //********changed********* Fly 控制器里没有 idle，待机/移动都播 fly
    static readonly int animFly = Animator.StringToHash("fly");
    public override int idleAnim => animFly;

    protected override void Start()
    {
        base.Start();
        // visionRb.transform.position = transform.position;
    }

    //********changed********* 原来 Update 里的 searchTimer + trackTarget，现在由 IDLE / TRACK 状态驱动
    //********changed********* 原来 trackTarget()，现在改成状态机调用的移动动作（每物理帧一次，比原来 0.3s 一次更顺）

    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (doesHealthBarFollow)
        {

            healthBar.transform.rotation = Quaternion.identity;
            healthBar.transform.position = new Vector3(transform.position.x, transform.position.y + HEALTH_BAR_OFFSET, transform.position.z);
        }
    }

    public override void hurt(float damage)
    {
        base.hurt(damage);
        // if (isDie)
        // {
        //     ownPool?.Release(this);
        // }
    }

    public void attack(LivingEntity attacker, float damage)
    {

        base.hurt(damage);
        var related = attacker.transform.position - transform.position;
        if (!isDie)
        {
            selfRb.linearVelocity = -related.normalized * speed;
        }
    }

    //********changed********* 攻击距离交给状态机判（原来写在 moveToTarget 里）
    public override float getAttackRange() => attackRange;

    //********changed********* Fly 没有攻击动画：前摇/命中合并，伤害在 ATTACK.onEnter 里直接结算
    public override bool hasAttackAnimation => false;

    //********changed********* 原来的 beginAttack()（范围判定 + 伤害），改成"伤害判定"动作
    public override void dealDamage()
    {
        var livingEnetities = Physics2D.OverlapCircleAll(transform.position, attackRange);
        foreach (var e in livingEnetities)
        {
            if (e.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                if (e.gameObject == gameObject || attackAble is enemy) continue;
                attackAble.attack(this, damage);
                break;
            }
        }
    }

    public override void moveToTarget(float deltaTime)
    {
        if (attackTimer > 0 || player == null) return;

        var related = player.transform.position - transform.position;
        selfRb.linearVelocity = related.normalized * speed;
        selfRb.SetRotation(Quaternion.Euler(0, 0, Maths.getAngleRelated(related)));
    }

    //********changed********* ===== 游荡：没有路径，随机方向飞，隔一会儿换向 =====

    public float wanderTurnGap = 1.5f;   // 多久换一次方向

    Vector2 wanderDir;
    float wanderTurnTimer;

    public override bool beginWander()
    {
        wanderTimer = wanderDuration;
        wanderTurnTimer = 0f;            // 进状态立刻选一个方向

        return true;
    }

    public override bool tryWander(float deltaTime)
    {
        wanderTimer -= deltaTime;
        if (wanderTimer <= 0f)
        {
            stopMove();
            return false;
        }

        float targetSpeed = speed * wanderSpeedScale;

        // 上一帧的实际速度远小于目标速度 → 说明被墙/别的怪挡住了，立刻换方向
        bool stuck = selfRb.linearVelocity.magnitude < targetSpeed * 0.3f;

        wanderTurnTimer -= deltaTime;

        if (wanderTurnTimer <= 0f || stuck)
        {
            wanderTurnTimer = wanderTurnGap;

            // Fly.cs 里有 using System，Random 会和 System.Random 撞名，这里显式用 UnityEngine.Random
            wanderDir = UnityEngine.Random.insideUnitCircle.normalized;
            if (wanderDir.sqrMagnitude < 1e-4f) wanderDir = Vector2.right;
        }

        selfRb.linearVelocity = wanderDir * targetSpeed;
        selfRb.SetRotation(Quaternion.Euler(0, 0, Maths.getAngleRelated(wanderDir)));

        return true;
    }
}
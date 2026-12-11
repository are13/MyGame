
using System;
using UnityEngine;

public class Fly : enemy, IAttackAble, INearAttackable
{

    [field: SerializeField]
    public float attackRange { set; get; } = 1.5f;
    public float searchGap = 0.3f;
    // public Rigidbody2D visionRb;

    //********changed********* searchTimer 挪到 enemy 基类了（IDLE 状态用），这里只保留自己的间隔
    public override float getSearchInterval() => searchGap;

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
}
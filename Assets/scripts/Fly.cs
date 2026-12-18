
using System;
using UnityEngine;

public class Fly : enemy, IAttackAble, INearAttackable
{

    [field: SerializeField]
    public float attackRange { set; get; } = 1.5f;
    static readonly int animFly = Animator.StringToHash("fly");
    public override int idleAnim => animFly;

    public override bool hasAttackPoint => false;
    public override bool hasAttackAnimation => false;

    protected override void Start()
    {
        base.Start();
        // visionRb.transform.position = transform.position;
    }


    protected override void lateUpdateLogic()
    {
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

    public override float getAttackRange() => attackRange;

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

    public override void trackTarget(float deltaTime)
    {
        if (attackTimer > 0 || player == null) return;

        var related = player.transform.position - transform.position;
        selfRb.linearVelocity = related.normalized * speed;
        selfRb.SetRotation(Quaternion.Euler(0, 0, Maths.getAngleRelated(related)));
    }

    public float wanderTurnGap = 1.5f;

    Vector2 wanderDir;
    float wanderTurnTimer;

    public override bool beginWander()
    {
        wanderTimer = wanderDuration;
        wanderTurnTimer = 0f;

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

        bool stuck = selfRb.linearVelocity.magnitude < targetSpeed * 0.3f;

        wanderTurnTimer -= deltaTime;

        if (wanderTurnTimer <= 0f || stuck)
        {
            wanderTurnTimer = wanderTurnGap;

            wanderDir = UnityEngine.Random.insideUnitCircle.normalized;
            if (wanderDir.sqrMagnitude < 1e-4f) wanderDir = Vector2.right;
        }

        if (AStarPathFinder.isValidCell(grid.WorldToCell(transform.position), ground, obstacles)) wanderDir = Vector2.zero;
        selfRb.linearVelocity = wanderDir * targetSpeed;

        selfRb.SetRotation(Quaternion.Euler(0, 0, Maths.getAngleRelated(wanderDir)));

        return true;
    }
}
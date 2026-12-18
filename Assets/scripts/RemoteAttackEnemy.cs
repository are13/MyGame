
using System;
using UnityEngine;

public class RemoteAttackEnemy : enemy, IAttackAble
{
    public GameObject bullet;
    public float spawnHeight = 1.5f;
    public float walkCD = 2f;
    public float dirGap = 10;
    public int shouldShoot = 3;
    public float singleShootGap = 0.3f;

    public float attackRange = 30f;

    [SerializeField]
    float walkTimer;
    public override int idleAnim => Animator.StringToHash("idle");
    public override float getAttackRange() => attackRange;
    static readonly int animWalkBack = Animator.StringToHash("walk_back");
    static readonly int animWalkRight = Animator.StringToHash("walk_right");
    static readonly int animWalkFront = Animator.StringToHash("walk_front");
    static readonly int animWalkLeft = Animator.StringToHash("walk_left");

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
    protected bool isShooting = false;
    [SerializeField]
    protected int shoot;
    protected float singleShootTimer;

    protected override void updateFixedLogic()
    {
        base.updateFixedLogic();
    }

    protected virtual void fire()
    {

        if (singleShootTimer <= 0 && shoot > 0 && player != null && currentHealth > 0)
        {

            var angle = Maths.getAngleFromTo(transform.position, player.transform.position);
            GameManager.manager.spawnBullet(bullet, transform.position, angle, this);
            shoot--;
            // singleShootTimer = singleShootGap;
            if (shoot <= 0) isShooting = false;

        }
        // else singleShootTimer -= Time.deltaTime;

        // if (shoot <= 0)
        // {
        //     endAttack();
        // }
    }

    protected override void Start()
    {
        base.Start();
        attackTimer = attackCD;
    }

    protected override void updateLogic()
    {

        base.updateLogic();
        // print(stateMachine.currentType);
    }

    public override void setAttacking()
    {
        if (isAttackState) return;
        base.setAttacking();
    }

    public override void onAttackFinished()
    {
        if (shouldShoot > 0)
        {
            return;
        }
        base.onAttackFinished();
        isShooting = false;
    }

    public override void trackTarget(float deltaTime)
    {
        if (isShooting) return;

        walkTimer -= deltaTime;
        if (walkTimer > 0f) return;

        walkTimer = walkCD;
        if (UnityEngine.Random.Range(0, 100) > 60) return;

        walk();
    }

    public void walk()
    {
        if (player == null) return;

        var related = player.transform.position - transform.position;

        float sign = related.magnitude <= dirGap ? -1f : 1f;

        selfRb.linearVelocity = related.normalized * speed * sign;
    }

    public override void dealDamage()
    {
        base.dealDamage();

        isShooting = true;
        fire();

    }

    public void attack(LivingEntity attacker, float damage)
    {

        hurt(damage);
    }

    public override bool canAttack()
    {

        if (singleShootTimer <= 0 && isShooting && shouldShoot > 0)
        {
            singleShootTimer = singleShootGap;
            return true;
        }
        else { singleShootTimer -= Time.deltaTime; return false; }
    }

    public override bool shouldAttackEnd()
    {

        if (shoot <= 0 && !isShooting)
        {
            shoot = shouldShoot;
            return true;
        }

        return base.shouldAttackEnd();
    }
}
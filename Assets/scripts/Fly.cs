
using System;
using UnityEngine;

public class Fly : enemy, IAttackAble, INearAttackable
{

    [field: SerializeField]
    public float attackRange { set; get; } = 1.5f;
    public float searchGap = 0.3f;
    // public Rigidbody2D visionRb;

    protected float searchTimer;

    protected override void Start()
    {
        base.Start();
        // visionRb.transform.position = transform.position;
    }

    protected override void Update()
    {
        base.Update();

        if (searchTimer <= 0)
        {
            searchTarget();
            trackTarget();
            searchTimer = searchGap;
        }
        else searchTimer -= Time.deltaTime;
    }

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

    public override void beginAttack()
    {
        base.beginAttack();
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

    public override void trackTarget()
    {
        base.trackTarget();

        if (attackTimer > 0 || player == null) return;

        var related = player.transform.position - transform.position;
        if (related.magnitude <= attackRange)
        {
            attackTimer = attackCD;
            beginAttack();
        }
        else selfRb.linearVelocity = related.normalized * speed;
        selfRb.SetRotation(Quaternion.Euler(0, 0, Maths.getAngleRelated(related)));
    }
}
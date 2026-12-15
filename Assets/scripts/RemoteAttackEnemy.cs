
using UnityEngine;

public class RemoteAttackEnemy : enemy
{
    public GameObject bullet;
    public float spawnHeight = 1.5f;
    public float walkCD = 2f;
    public float dirGap = 10;

    public float attackRange = 30f;

    [SerializeField]
    float walkTimer;
    public override int idleAnim => Animator.StringToHash("idle");
    public override float getAttackRange() => attackRange;

    [SerializeField]
    int shouldShoot = 0;
    bool isShooting = false;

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
        if (Random.Range(0, 100) > 60) return;

        walk();
    }

    public void walk()
    {
        if (player == null) return;

        var related = player.transform.position - transform.position;

        float sign = related.magnitude <= dirGap ? -1f : 1f;

        selfRb.linearVelocity = related.normalized * speed * sign;

        if (selfRb.linearVelocityX > 0) transform.eulerAngles = new Vector3(0, 180, 0);
        else transform.eulerAngles = new Vector3(0, 0, 0);
    }

    public override void dealDamage()
    {
        base.dealDamage();
        if (player != null && currentHealth > 0)
        {

            var angle = Maths.getAngleFromTo(transform.position, player.transform.position);
            GameManager.manager.spawnBullet(bullet, transform.position, angle, this);
            shouldShoot--;
            if (shouldShoot <= 0)
            {
                onAttackFinished();
            }
        }
    }
}
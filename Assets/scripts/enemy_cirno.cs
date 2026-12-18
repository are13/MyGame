using UnityEngine;

public class enemy_cirno : enemy, IAttackAble, IFeetEntity
{

    public GameObject[] pillTypes;
    public float spawnHeight = 1.5f;
    public float walkCD = 2f;
    public float dirGap = 10;
    public int maxShoot = 5;
    public int minShoot = 2;

    public float attackRange = 30f;

    [field: SerializeField]
    public GameObject feetObj {set;get;}

    GameObject isReleasingIce;
    [SerializeField]
    float walkTimer;
    public override int idleAnim => Animator.StringToHash("idle");
    public override float getAttackRange() => attackRange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        attackTimer = attackCD;
        selfRb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    protected override void updateLogic()
    {

        base.updateLogic();
        print(stateMachine.currentType);
    }

    public override void onAttackFinished()
    {
        base.onAttackFinished();
        selfRb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public override void trackTarget(float deltaTime)
    {
        if (isReleasingIce != null) return;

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
        if (player != null && isReleasingIce == null && currentHealth > 0)
        {

            int type = Random.Range(0, 3);
            switch (type)
            {

                case 0:
                    {
                        Instantiate(pillTypes[0], new Vector3(transform.position.x, transform.position.y + spawnHeight, transform.position.z), Quaternion.identity);
                        break;
                    }
                case 1:
                    {
                        float dangle = 360f / 20f;
                        for (float angle = 360; angle >= 0; angle -= dangle)
                        {

                            float rad = Mathf.Deg2Rad * angle;
                            GameObject generated = Instantiate(pillTypes[1], new Vector3(transform.position.x, transform.position.y + spawnHeight, transform.position.z), Quaternion.identity);
                            generated.GetComponent<cirnoBullet2>().shoot(new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)));
                        }
                        break;
                    }
                case 2:
                    {
                        Vector2 temp = transform.position - player.transform.position;
                        isReleasingIce = Instantiate(pillTypes[2], transform.position, Quaternion.Euler(0, 0, Maths.getAngleRelated(temp)));
                        cirnoBullet3 bullet = isReleasingIce.GetComponent<cirnoBullet3>();
                        bullet.spin(Random.Range(0f, 8196f));
                        selfRb.constraints = RigidbodyConstraints2D.FreezePosition;
                        selfRb.linearVelocity = Vector2.zero;
                        break;
                    }
            }
        }
    }

    public override void hurt(float damage)
    {
        if (isReleasingIce != null) return;
        base.hurt(damage);
    }

    public void attack(LivingEntity attacker, float damage)
    {

        hurt(damage);
    }
}

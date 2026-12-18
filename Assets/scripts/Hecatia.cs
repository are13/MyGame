
using JetBrains.Annotations;
using UnityEngine;

public class Hecatia : RemoteAttackEnemy, IFeetEntity
{

    public float rX = 20f;
    public float rY = 10f;
    public float spawnGap;
    public float spawnTime = 3f;
    public GameObject spawningAnim;
    public Color[] ballColor;
    public float ballHeight = 10f;
    public float shootSpeed = 6;
    public override bool hasAttackPoint => true;
    public override bool hasAttackAnimation => false;
    [SerializeField]
    public float riseTime = 3f;

    [field: SerializeField]
    public GameObject feetObj { set; get; }
    float spawnTimer;
    [SerializeField]
    HecatiaBullet ball1;
    [SerializeField]
    HecatiaBullet ball2;
    [SerializeField]
    HecatiaBullet shootBall;
    float rose = 0;
    Vector3 riseStart;
    [SerializeField]
    bool isRising;
    protected override void Awake()
    {
        base.Awake();
        // shoot = 0;          
        stateMachine.register(EnemyStateTypes.SPAWN_BALL, new EnemySpawnBall(this));
    }

    protected override void updateFixedLogic()
    {
        base.updateFixedLogic();
        print(stateMachine.currentType);
        if (stateMachine.currentType != EnemyStateTypes.SPAWN_BALL)
        {
            spawnTimer -= Time.deltaTime;
        }

    }

    public override void dealDamage()
    {
        if (stateMachine.currentType != EnemyStateTypes.ATTACK) return;

        base.dealDamage();
    }


    public void generateBall(bool isRevoving)
    {
        if (isDie) return;
        if (ball1 != null && ball2 != null) return;

        var temp = (ball1 == null) ? ball2 : ball1;
        Vector3 offset = transform.position;
        if (temp != null)
        {
            offset = -(temp.transform.position - offset);
        }
        else offset = new Vector3(offset.x + rX, offset.y, offset.z);

        HecatiaBullet ball = (HecatiaBullet)GameManager.manager.spawnBullet(bullet, offset, 0, this);
        if (ball == null) return;
        ball.setRevove(isRevoving);
        ball.setOrbit(rX, rY);
        if (ball1 == null) { ball1 = ball; ball1.setColor(ballColor[1]); }
        else { ball2 = ball; ball2.setColor(ballColor[0]); }
    }

    public void onBallDespawn(HecatiaBullet ball)
    {
        if (ball == null) return;

        if (ball1 == ball) ball1 = null;
        if (ball2 == ball) ball2 = null;
        if (shootBall == ball) shootBall = null;
    }

    public override float beginAttack()
    {
        //         Debug.Log(
        //     $"shootBall ID: {(shootBall != null ? shootBall.GetInstanceID() : -1)} | " +
        //     $"ball1 ID: {(ball1 != null ? ball1.GetInstanceID() : -1)} | " +
        //     $"ball2 ID: {(ball2 != null ? ball2.GetInstanceID() : -1)} | " +
        //     $"ball1 == ball2: {ball1 != null && ball2 != null && ball1 == ball2}"
        // );

        if (shootBall != null)
        {
            Debug.LogWarning("beginAttack failed: shootBall is not null!");
            return 0;
        }

        if (ball1 == null) shootBall = ball2;
        else shootBall = ball1;

        if (shootBall == null)
        {
            Debug.LogWarning("beginAttack failed: no available ball!");
            return 0;
        }

        shootBall.setRevove(false);
        shootBall.rb.linearVelocity = Vector2.zero;

        riseStart = shootBall.transform.position;
        rose = 0f;
        isRising = true;

        Debug.Log("beginAttack success!");

        return attackWindup;
    }

    public void moveBall()
    {
        if (shootBall == null) { isRising = false; endAttack(); return; }

        rose += Time.deltaTime;

        float t = Mathf.Clamp01(rose / riseTime);
        Vector3 top = transform.position + new Vector3(0f, ballHeight, 0f);
        shootBall.transform.position = Vector3.Lerp(riseStart, top, t);

        if (t >= 1f)
        {
            isRising = false;
            isShooting = true;
        }
    }

    protected override void fire()
    {

        if (shootBall == null || !hasTarget) { endAttack(); return; }

        shootBall.rb.linearVelocity = (player.transform.position - shootBall.transform.position).normalized * shootSpeed;
        shoot--;
        endAttack();

    }

    public override void onAttackFinished()
    {
        if (isRising) return;
        base.onAttackFinished();
        releaseShoot();
    }

    public void releaseShoot()
    {
        if (shootBall == null) return;
        if (shootBall == ball1) ball1 = null;
        if (shootBall == ball2) ball2 = null;
        shootBall = null;
    }

    // public override void setAttacking()
    // {
    //     if (isRising)
    //     {
    //         return;
    //     }
    //     base.setAttacking();
    // }

    public override bool attackPoint()
    {

        if (isRising)
        {
            moveBall();
            return true;
        }
        else return false;
    }

    public float getSpawnGap() => spawnGap;
    public void setSpawnGap(float newGap) => spawnGap = newGap;
    public float getSpawnTime() => spawnTime;
    public void setSpawnTime(float newTime) => spawnTime = newTime;
    public bool canSpawn() => spawnTimer <= 0 && (ball1 == null || ball2 == null);
    public void resetSpawn() => spawnTimer = spawnGap;
    public void playSpawningAnim(bool play) => spawningAnim.SetActive(play);
    public void resetAttackTimer() => attackTimer = attackCD;
    public bool getIsRising() => isRising;
}

using JetBrains.Annotations;
using UnityEngine;

public class Hecatia : RemoteAttackEnemy
{

    public float rX = 20f;
    public float rY = 10f;
    public float spawnGap;
    public float spawnTime;
    public GameObject spawningAnim;
    public Color[] ballColor;
    public float ballHeight = 10f;
    public float shootSpeed = 6;
    [SerializeField]
    float spawnTimer;
    [SerializeField]
    HecatiaBullet ball1;
    [SerializeField]
    HecatiaBullet ball2;
    [SerializeField]
    HecatiaBullet shootBall;
    float riseTime = 3f;
    float rose = 0;
    Vector3 riseStart;

    protected override void Awake()
    {
        base.Awake();
        stateMachine.register(EnemyStateTypes.SPAWN_BALL, new EnemySpawnBall(this));
        // stateMachine.register(EnemyStateTypes.THROW_BALL, new EnemyB)
    }

    protected override void updateFixedLogic()
    {
        base.updateFixedLogic();
        print(stateMachine.currentType);
        if (stateMachine.currentType != EnemyStateTypes.SPAWN_BALL)
        {
            spawnTimer -= Time.deltaTime;
        }

        if (stateMachine.currentType == EnemyStateTypes.ATTACK)
        {
            moveBall();
        }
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

    //returns if attack continue
    public override bool beginAttack()
    {

        if (shootBall != null) return false;

        if (ball1 == null) shootBall = ball2;
        else shootBall = ball1;

        if (shootBall == null) return false;
        shootBall.setRevove(false);
        shootBall.rb.linearVelocity = Vector2.zero;
        return true;

    }

    void moveBall()
    {
        if(shootBall == null) {onAttackFinished(); return;}
        if (riseStart == null) riseStart = shootBall.transform.position;
        rose += Time.deltaTime;

        float t = Mathf.Clamp01(rose / riseTime);
        Vector3 top = transform.position + new Vector3(0f, ballHeight, 0f);
        shootBall.transform.position = Vector3.Lerp(riseStart, top, Mathf.SmoothStep(0f, 1f, t));

        if (t >= 1f)
        {
            stateMachine.changeState(EnemyStateTypes.ATTACK, false);
        }
    }

    protected override void fire()
    {

        if (shootBall == null || !hasTarget) { onAttackFinished(); return; }

        shootBall.rb.linearVelocity = (player.transform.position - shootBall.transform.position).normalized * shootSpeed;
        shouldShoot--;
        // onAttackFinished();
        stateMachine.changeState(EnemyStateTypes.IDLE);

    }

    public override void onAttackFinished()
    {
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

    public float getSpawnGap() => spawnGap;
    public void setSpawnGap(float newGap) => spawnGap = newGap;
    public float getSpawnTime() => spawnTime;
    public void setSpawnTime(float newTime) => spawnTime = newTime;
    public bool canSpawn() => spawnTimer <= 0 && (ball1 == null || ball2 == null);   
    public void resetSpawn() => spawnTimer = spawnGap;
    public void playSpawningAnim(bool play) => spawningAnim.SetActive(play);
    public void resetAttackTimer() => attackTimer = attackCD;
}
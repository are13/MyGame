using UnityEngine;
using UnityEngine.Events;

public abstract class enemy : LivingEntity
{
    public GameObject playerObject;
    public UnityEvent onEnemyDie;
    public GameObject healthBar;
    protected Player player;
    public bool isAttackState = false;

    protected static readonly int isWalking = Animator.StringToHash("isWalking");
    protected static readonly int[] walkingDirs = { Animator.StringToHash("isWalkingB"), Animator.StringToHash("isWalkingR"), Animator.StringToHash("isWalkingF"), Animator.StringToHash("isWalkingL") };
    protected static readonly int hasDie = Animator.StringToHash("hasDie");
    protected static readonly int isAttacking = Animator.StringToHash("isAttacking");


    protected override void Start()
    {

        base.Start();
        playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform.GetComponent<Player>();
        animator = GetComponent<Animator>();

        //UI
        healthBar.GetComponent<HealthBarUIController>().init(maxHealth, currentHealth);
    }

    // Update is called once per frame
    protected override void Update()
    {

    }

    protected override void FixedUpdate()
    {

        // base.FixedUpdate();
        HurtTimer -= Time.deltaTime;
        if(!isAttackState) attackTimer -= Time.deltaTime;
    }

    public virtual void attack()
    {


    }

    public override void hurt(float damage)
    {

        base.hurt(damage);

        if (currentHealth <= 0)
        {

            animator.SetBool(hasDie, true);
        }
    }

    public void stopOnPlayerDie()
    {

        gameObject.SetActive(false);
    }

    public virtual void trackAndAttackTarget() { }
}

public enum WalkingDirState
{
    BACK=0,RIGHT=1,FRONT=2,LEFT=3,STOP=-1
}
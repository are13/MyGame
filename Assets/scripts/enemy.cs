using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public abstract class enemy : LivingEntity
{
    public GameObject playerObject;
    public UnityEvent onEnemyDie;
    public GameObject healthBar;
    public Grid grid;
    public Tilemap obstacles;
    public Tilemap ground;
    protected Player player;
    public bool isAttackState = false;
    protected HealthBarUIController healthBarCs;


    protected static readonly int isWalking = Animator.StringToHash("isWalking");
    protected static readonly int[] walkingDirs = { Animator.StringToHash("isWalkingB"), Animator.StringToHash("isWalkingR"), Animator.StringToHash("isWalkingF"), Animator.StringToHash("isWalkingL") };
    protected static readonly int hasDie = Animator.StringToHash("hasDie");
    protected static readonly int isAttacking = Animator.StringToHash("isAttacking");


    //********changed********* 组件绑定挪到 Awake：Instantiate 时同步执行，池化对象第一次 onSpawn（早于 Start）也能拿到血条组件
    protected override void Awake()
    {
        base.Awake();
        healthBarCs = healthBar.GetComponent<HealthBarUIController>();
    }

    protected override void Start()
    {

        base.Start();
        playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform.GetComponent<Player>();

        //UI
        healthBarCs.init(maxHealth,currentHealth);
    }

    // Update is called once per frame
    protected override void Update()
    {

    }

    protected override void FixedUpdate()
    {

        // base.FixedUpdate();
        HurtTimer -= Time.deltaTime;
        if (!isAttackState) attackTimer -= Time.deltaTime;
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

    public void init(Grid grid, Tilemap ground, Tilemap obs)
    {
        this.grid = grid;
        this.ground = ground;
        obstacles = obs; 
    }

    public override void onSpawn(Vector3 position, float hp = -1, float maxHp = -1)
    {
        base.onSpawn(position, hp, maxHp);
        healthBarCs.init(maxHealth,currentHealth);
        healthBarCs.onSpawn();
    }
}

public enum WalkingDirState
{
    BACK = 0, RIGHT = 1, FRONT = 2, LEFT = 3, STOP = -1
}
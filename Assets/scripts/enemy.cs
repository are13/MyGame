using NUnit.Framework;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public abstract class enemy : LivingEntity
{
    public GameObject playerObject;
    public Grid grid;
    public Tilemap obstacles;
    public Tilemap ground;
    protected Player player;
    public bool isAttackState = false;
    public LootTable lootTable;

    public EnemyStateMachine stateMachine;


    protected static readonly int isWalking = Animator.StringToHash("isWalking");
    protected static readonly int[] walkingDirs = { Animator.StringToHash("isWalkingB"), Animator.StringToHash("isWalkingR"), Animator.StringToHash("isWalkingF"), Animator.StringToHash("isWalkingL") };
    protected static readonly int hasDie = Animator.StringToHash("hasDie");
    protected static readonly int isAttacking = Animator.StringToHash("isAttacking");


    //********changed********* 组件绑定挪到 Awake：Instantiate 时同步执行，池化对象第一次 onSpawn（早于 Start）也能拿到血条组件
    protected override void Awake()
    {
        base.Awake();
        healthBarCs = healthBar.GetComponent<HealthBarUIController>();

        //state machine
        stateMachine = new EnemyStateMachine();
        stateMachine.register(EnemyStateTypes.IDLE, new EnemyIdle(this));
        stateMachine.register(EnemyStateTypes.TRACK, new EnemyTrack(this));
        stateMachine.register(EnemyStateTypes.ATTACK_POINT, new EnemyAttackPoint(this));
        stateMachine.register(EnemyStateTypes.ATTACK, new EnemyAttack(this));
        stateMachine.register(EnemyStateTypes.HURT, new EnemyHurt(this));
        stateMachine.register(EnemyStateTypes.DIE, new EnemyDie(this));
    }

    protected override void Start()
    {

        base.Start();
        playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform.GetComponent<Player>();

        //UI
        healthBarCs.init(maxHealth, currentHealth);
    }

    // Update is called once per frame
    protected override void Update()
    {

    }

    protected override void FixedUpdate()
    {

        base.FixedUpdate();
        HurtTimer -= Time.deltaTime;
        if (!isAttackState) attackTimer -= Time.deltaTime;

        stateMachine.FixedUpdate(Time.deltaTime);
    }

    public virtual void beginAttack()
    {

        stateMachine.changeState(EnemyStateTypes.ATTACK_POINT);
    }

    public override void hurt(float damage)
    {

        base.hurt(damage);

        if (currentHealth <= 0)
        {

            // animator.SetBool(hasDie, true);
            stateMachine.changeState(EnemyStateTypes.DIE);
        }
        // else animator.SetBool(isHurting, true);
        else stateMachine.changeState(EnemyStateTypes.HURT);
    }

    public void stopOnPlayerDie()
    {

        gameObject.SetActive(false);
    }

    protected virtual void searchTarget()
    {

        var playerFound = FindAnyObjectByType<Player>();
        if (AStarPathFinder.isValidCell(ground.WorldToCell(playerFound.transform.position), ground, obstacles))
        {

            player = playerFound;
            return;
        }

        // var playerSides = FindObjectsByType<IPlayerSide>(FindObjectsSortMode.None);

        // int amount = playerSides.Length;
        // for(int i = 0 ; i < ((amount <= 5)?amount-1:4) ; i++)
        // {

        //     if (playerSides[i] is LivingEntity livingEntity && playerSides[i] is IAttackAble && AStarPathFinder.isValidCell(ground.WorldToCell(playerFound.transform.position),ground,obstacles))
        //     {
        //         player = livingEntity;
        //     }
        // }

    }

    public virtual void dropLoot()
    {
        if (lootTable == null || lootTable.loots.Count <= 0) return;
        LootData data = lootTable.loots[Random.Range(0, lootTable.loots.Count)];
        // if (Random.Range(0f, 1f) < data.chance)
        // {

        // print("loot");
        // GameObject loot = Instantiate(data.item.preFab, transform.position, Quaternion.identity);
        // ItemData itemData = loot.GetComponent<ItemData>();
        // itemData.create(new ItemStack(ItemDataInitializer.read[data.item.id], Random.Range(data.minAmount, data.maxAmount)));
        if (data != null)
        {
            print("to here enemy");
            GameManager.manager.spawnItem(data, transform.position);
        }
    }

    public override void afterDie()
    {
        // animator.SetBool(hasDie, false);
        stateMachine.changeState(EnemyStateTypes.DIE, true);
        dropLoot();
        base.afterDie();
    }

    public virtual void trackTarget() { }

    public void init(Grid grid, Tilemap ground, Tilemap obs)
    {
        this.grid = grid;
        this.ground = ground;
        obstacles = obs;
    }

    public override void onSpawn(Vector3 position, float hp = -1, float maxHp = -1)
    {
        base.onSpawn(position, hp, maxHp);
        stateMachine.changeState(EnemyStateTypes.IDLE, true);
        healthBarCs.init(maxHealth, currentHealth);
        // animator.SetBool(isAttacking, false);
        // animator.SetBool(hasDie, false);
        healthBarCs.onSpawn();
    }
}

public enum WalkingDirState
{
    BACK = 0, RIGHT = 1, FRONT = 2, LEFT = 3, STOP = -1
}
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

    //********changed********* 寻敌计时器：原来 Goblin.pathFindTimer / Fly.searchTimer 各存一份，现在统一交给 IDLE 状态用
    public float searchTimer;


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

        //********changed********* 场景里直接摆的敌人不会走 onSpawn，必须在这里给一个初始状态，否则 currentState 一直是 null
        stateMachine.changeState(EnemyStateTypes.IDLE, true);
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
        //********changed********* 表现层：状态机 onUpdate（每渲染帧）+ 行走动画（每帧都要调，用来清/切动画 bool）
        stateMachine.Update(Time.deltaTime);
        updateWalkAnimation();
    }

    protected override void FixedUpdate()
    {

        base.FixedUpdate();
        //********changed********* 删掉了原来这里重复递减的 HurtTimer / attackTimer（base.FixedUpdate 已经各减过一次，之前是 2 倍速）
        // 逻辑层：用固定步长驱动状态机
        stateMachine.FixedUpdate(Time.fixedDeltaTime);
    }

    //********changed********* 攻击节奏的兜底时间：正常情况下靠动画事件驱动，事件没触发时用这两个值强行推进，避免卡死
    [Header("Attack Timing (fallback)")]
    public float attackWindup = 0.3f;
    public float attackDuration = 0.6f;

    public virtual void beginAttack()
    {

    }

    //********changed********* ===== 攻击相关的状态机接口 =====

    /// <summary>有没有攻击动画。有：ATTACK_POINT 播动画 → setAttacking 事件进 ATTACK → endAttack 事件回 TRACK。
    /// 没有（Fly）：ATTACK_POINT 直接进 ATTACK，由状态自己调 dealDamage()。</summary>
    public virtual bool hasAttackAnimation => true;

    /// <summary>攻击距离，子类 override（Goblin / Fly 都是 INearAttackable.attackRange）。</summary>
    public virtual float getAttackRange() => 0f;

    public bool isTargetInAttackRange()
    {
        if (player == null) return false;

        return (player.transform.position - transform.position).magnitude <= getAttackRange();
    }

    /// <summary>TRACK 每帧问一次：现在能不能开打。</summary>
    public virtual bool canBeginAttack()
    {
        if (isAttackState) return false;
        if (attackTimer > 0f) return false;

        return isTargetInAttackRange();
    }

    /// <summary>动画事件（t=0）：挥到出手那一帧 → 进 ATTACK 命中窗口。</summary>
    public virtual void setAttacking()
    {
        isAttackState = true;
        stateMachine.changeState(EnemyStateTypes.ATTACK);
    }

    /// <summary>动画事件（命中帧）：只在 ATTACK 状态里生效，防止残留事件打出幽灵伤害。</summary>
    public virtual void doDamage()
    {
        if (stateMachine.currentType != EnemyStateTypes.ATTACK) return;

        dealDamage();
    }

    /// <summary>动画事件（最后一帧）：攻击动作结束。</summary>
    public virtual void endAttack()
    {
        stateMachine.changeState(hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    /// <summary>真正的伤害判定，子类实现。</summary>
    public virtual void dealDamage() { }

    /// <summary>离开 ATTACK 时的统一清理（动画 bool / 攻击标记 / 攻击冷却）。</summary>
    public virtual void onAttackFinished()
    {
        //********changed********* 没有攻击动画的怪（Fly）控制器里没有 isAttacking 参数，别去设它，否则每刀刷一条警告
        if (hasAttackAnimation) animator.SetBool(isAttacking, false);

        isAttackState = false;
        attackTimer = attackCD;
    }

    public override void hurt(float damage)
    {

        base.hurt(damage);

        //********changed********* 已经死了就别再切状态（LivingEntity.hurt 会 early-return，但这里仍然会被调用）
        if (isDie && stateMachine.IsDead) return;

        if (currentHealth <= 0)
        {

            stateMachine.changeState(EnemyStateTypes.DIE);
        }
        else stateMachine.changeState(EnemyStateTypes.HURT);
    }

    public void stopOnPlayerDie()
    {

        gameObject.SetActive(false);
    }

    //********changed********* 状态机（IDLE）要调它，所以从 protected 改成 public
    public virtual void searchTarget()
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

    //********changed********* ===== 状态机用的 virtual 动作（共用一套状态，子类只 override 这些）=====

    public virtual bool hasTarget => player != null;
    public virtual float getSearchInterval() => 0.5f;
    public virtual void updatePath(float deltaTime) { }
    public virtual void moveToTarget(float deltaTime) { }
    public virtual void updateWalkAnimation() { }
    public virtual void stopMove()
    {
        if (selfRb != null) selfRb.linearVelocity = Vector2.zero;
    }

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
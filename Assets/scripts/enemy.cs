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

    //********changed********* 寻敌 / 游荡的计时器（IDLE 与 WANDER 状态用）
    public float searchTimer;
    public float searchGap = 0.5f;        // IDLE 多久搜一次目标（Fly 的 prefab 里覆盖成 0.3）

    //********changed********* 目标检测：发现距离 + 追丢距离（滞回，避免在边界反复切状态）
    [Header("Detection")]
    public float detectRange = 8f;
    public float loseRange = 12f;

    //********changed********* 游荡参数
    [Header("Wander")]
    public float wanderGap = 3f;          // IDLE 站多久开始游荡
    public float wanderRadius = 6f;       // 游荡目标点的搜索半径（世界单位）
    public float wanderDuration = 5f;     // 单次游荡最长持续多久
    public float wanderSpeedScale = 0.6f; // 游荡时的速度倍率（比追人慢）
    public float wanderTimer;

    public bool isTargetDetected { get; private set; }


    protected static readonly int isWalking = Animator.StringToHash("isWalking");
    // protected static readonly int[] walkingDirs = { Animator.StringToHash("isWalkingB"), Animator.StringToHash("isWalkingR"), Animator.StringToHash("isWalkingF"), Animator.StringToHash("isWalkingL") };
    protected static readonly int isAttacking = Animator.StringToHash("isAttacking");

    //********changed********* ===== 动画播放：状态机直接 Play，控制器的 transition / 参数不再参与 =====
    protected static readonly int animIdle = Animator.StringToHash("idle");
    protected static readonly int animAttack = Animator.StringToHash("attack");
    protected static readonly int animHurt = Animator.StringToHash("hurt");
    protected static readonly int animDie = Animator.StringToHash("die");

    public virtual int idleAnim => animIdle;
    public virtual int attackAnim => animAttack;
    public virtual int hurtAnim => animHurt;
    public virtual int dieAnim => animDie;
    public void playAnimation(int stateHash, float fade = 0.1f)
    {
        if (animator == null) return;

        if (fade > 0f) animator.CrossFadeInFixedTime(stateHash, fade, 0);
        else animator.Play(stateHash, 0, 0f);
    }

    /// <summary>当前速度方向，静止返回 STOP。TRACK 用它决定播哪个方向的行走动画。</summary>
    public virtual WalkingDirState getWalkingDir()
    {
        if (selfRb == null) return WalkingDirState.STOP;

        var velocity = selfRb.linearVelocity;

        if (velocity.sqrMagnitude <= 1e-6f) return WalkingDirState.STOP;
        if (velocity.x < -1E-3f) return WalkingDirState.LEFT;
        if (velocity.x > 1E-3f) return WalkingDirState.RIGHT;
        if (velocity.y < -1E-3f) return WalkingDirState.BACK;
        if (velocity.y > 1E-3f) return WalkingDirState.FRONT;

        return WalkingDirState.STOP;
    }

    public virtual int getMoveAnim(WalkingDirState dir) => idleAnim;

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
        stateMachine.Update(Time.deltaTime);
    }

    protected override void FixedUpdate()
    {

        base.FixedUpdate();
        //********changed********* 删掉了原来这里重复递减的 HurtTimer / attackTimer（base.FixedUpdate 已经各减过一次，之前是 2 倍速）
        //********changed********* 每物理帧更新一次"是否看见玩家"，IDLE/TRACK/WANDER 都靠它决定去留
        updateTargetDetection();

        // 逻辑层：用固定步长驱动状态机
        stateMachine.FixedUpdate(Time.fixedDeltaTime);
    }

    /// <summary>距离检测（带滞回）：没看见时用 detectRange，已经看见时用 loseRange，避免在边界来回抖。</summary>
    void updateTargetDetection()
    {
        if (player == null)
        {
            isTargetDetected = false;
            return;
        }

        float range = isTargetDetected ? loseRange : detectRange;
        float sqrDistance = (player.transform.position - transform.position).sqrMagnitude;

        isTargetDetected = sqrDistance <= range * range;
    }

    [Header("Attack Timing (fallback)")]
    public float attackWindup = 0.3f;
    public float attackDuration = 0.6f;

    [Header("Hurt / Die Timing (fallback)")]
    public float hurtStateTime = 0.2f;
    public float dieStateTime = 2f;

    bool isReleased;

    public virtual void beginAttack()
    {

    }

    //attack
    public virtual bool hasAttackAnimation => true;
    public virtual float getAttackRange() => 0f;

    public bool isTargetInAttackRange()
    {
        if (player == null) return false;

        return (player.transform.position - transform.position).magnitude <= getAttackRange();
    }

    // invoked by EnemyTrack
    public virtual bool canBeginAttack()
    {
        if (isAttackState) return false;
        if (attackTimer > 0f) return false;

        return isTargetInAttackRange();
    }

    // animation use
    public virtual void setAttacking()
    {
        //********changed********* 门控：CrossFade 期间上一段 clip 的事件还会继续触发，别让"迟到的 setAttacking"把怪从受击/死亡里拽出来
        if (stateMachine.currentType != EnemyStateTypes.ATTACK_POINT &&
            stateMachine.currentType != EnemyStateTypes.ATTACK) return;

        isAttackState = true;
        stateMachine.changeState(EnemyStateTypes.ATTACK);
    }

    // animation use
    public virtual void doDamage()
    {
        if (stateMachine.currentType != EnemyStateTypes.ATTACK) return;

        dealDamage();
    }

    // animation use
    public virtual void endAttack()
    {
        if (stateMachine.currentType != EnemyStateTypes.ATTACK &&
            stateMachine.currentType != EnemyStateTypes.ATTACK_POINT) return;

        stateMachine.changeState(hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public virtual void dealDamage() { }

    public virtual void onAttackFinished()
    {
        isAttackState = false;
        attackTimer = attackCD;
    }

    public override void hurt(float damage)
    {

        base.hurt(damage);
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
        stateMachine.changeState(EnemyStateTypes.DIE, true);
        releaseToPool();
    }
    public void endHurting()
    {
        if (stateMachine.currentType != EnemyStateTypes.HURT) return;

        stateMachine.changeState(hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public override void releaseToPool()
    {
        if (isReleased) return;

        isReleased = true;
        base.releaseToPool();
    }

    public virtual void trackTarget() { }
    public virtual bool hasTarget => player != null && isTargetDetected;

    public virtual float getSearchInterval() => searchGap;
    public virtual void updatePath(float deltaTime) { }
    public virtual void moveToTarget(float deltaTime) { }
    public virtual bool beginWander() { return false; }
    public virtual bool tryWander(float deltaTime) { return false; }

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

        isReleased = false;
        searchTimer = 0f;

        stateMachine.changeState(EnemyStateTypes.IDLE, true);
        healthBarCs.init(maxHealth, currentHealth);
        healthBarCs.onSpawn();
    }
}

public enum WalkingDirState
{
    BACK = 0, RIGHT = 1, FRONT = 2, LEFT = 3, STOP = -1
}
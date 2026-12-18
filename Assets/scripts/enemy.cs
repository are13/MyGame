
using UnityEngine;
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

    [Header("Find Target")]
    public float searchTimer;
    public float searchGap = 0.5f;
    public float detectRange = 8f;
    public float loseRange = 12f;

    [Header("Track")]
    public float pathFindGap = 0.5f;
    protected float pathFindTimer;

    [Header("Wander")]
    public float wanderGap = 3f;
    public float wanderRadius = 6f;
    public float wanderDuration = 5f;
    public float wanderSpeedScale = 0.6f;
    public float wanderTimer;

    public bool isTargetDetected { get; private set; }

    [Header("Attack")]
    public virtual bool hasAttackAnimation => false;
    public virtual bool hasAttackPoint => false;
    public virtual float getAttackRange() => loseRange;



    protected static readonly int isWalking = Animator.StringToHash("isWalking");
    // protected static readonly int[] walkingDirs = { Animator.StringToHash("isWalkingB"), Animator.StringToHash("isWalkingR"), Animator.StringToHash("isWalkingF"), Animator.StringToHash("isWalkingL") };
    protected static readonly int isAttacking = Animator.StringToHash("isAttacking");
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

    public void onAttackPointEnd() => stateMachine.changeState(EnemyStateTypes.ATTACK);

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
        stateMachine.register(EnemyStateTypes.WANDER, new EnemyWander(this));
        stateMachine.register(EnemyStateTypes.TRACK, new EnemyTrack(this));
        stateMachine.register(EnemyStateTypes.ATTACK_POINT, new EnemyAttackPoint(this));
        stateMachine.register(EnemyStateTypes.ATTACK, new EnemyAttack(this));
        stateMachine.register(EnemyStateTypes.HURT, new EnemyHurt(this));
        stateMachine.register(EnemyStateTypes.DIE, new EnemyDie(this));

        //manual positioned
        stateMachine.changeState(EnemyStateTypes.IDLE, true);
    }

    protected override void Start()
    {

        base.Start();
        // playerObject = GameObject.FindGameObjectWithTag("Player");
        // player = playerObject.transform.GetComponent<Player>();

        //UI
        healthBarCs.init(maxHealth, currentHealth);
    }

    // Update is called once per frame
    protected override void updateLogic()
    {
        stateMachine.Update(Time.deltaTime);
    }

    protected override void updateFixedLogic()
    {
        // updateTrackDetection();
        base.updateFixedLogic();
        stateMachine.FixedUpdate(Time.fixedDeltaTime);
    }

    public void updateTrackDetection()
    {
        if (player == null)
        {
            isTargetDetected = false;
            return;
        }

        float sqrDistance = (player.transform.position - transform.position).sqrMagnitude;

        isTargetDetected = sqrDistance <= loseRange * loseRange;
    }

    [Header("Attack Timing (fallback)")]
    public float attackWindup = 0.3f;
    public float attackDuration = 0.6f;

    [Header("Hurt / Die Timing (fallback)")]
    public float hurtStateTime = 0.2f;
    public float dieStateTime = 2f;

    bool isReleased;

    //attack point
    public virtual float beginAttack()
    {
        return attackWindup;
    }


    public bool isTargetInAttackRange()
    {
        if (player == null) return false;

        return (player.transform.position - transform.position).magnitude <= getAttackRange();
    }

    // invoked by EnemyTrack
    public virtual bool canBeginAttack()
    {
        if (isAttackState) return false;
        // print($"{this} to here");
        if (attackTimer > 0f) return false;

        return isTargetInAttackRange();
    }

    // animation use
    public virtual void setAttacking()
    {
        if (stateMachine.currentType != EnemyStateTypes.ATTACK_POINT &&
            stateMachine.currentType != EnemyStateTypes.ATTACK) return;

        isAttackState = true;
        // if(!hasAttackAnimation) stateMachine.changeState(EnemyStateTypes.ATTACK);
    }

    // animation use
    // public virtual void doDamage()
    // {


    // dealDamage();
    // }

    // animation use
    public virtual void endAttack()
    {
        if (stateMachine.currentType != EnemyStateTypes.ATTACK &&
            stateMachine.currentType != EnemyStateTypes.ATTACK_POINT) return;


        stateMachine.changeState(hasTarget ? EnemyStateTypes.TRACK : EnemyStateTypes.IDLE);
    }

    public virtual void dealDamage()
    {

        if (stateMachine.currentType != EnemyStateTypes.ATTACK) return;

    }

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

        Player found = FindFirstObjectByType<Player>();
        if (found == null) return;
        float sqrDistance = (found.transform.position - transform.position).sqrMagnitude;

        // print("f");
        isTargetDetected = sqrDistance <= detectRange * detectRange;
        if (isTargetDetected) this.player = found;
        return;

        // foreach (var target in SceneManager.GetActiveScene().GetRootGameObjects())
        // {

        //     var found = target.GetComponentInChildren<Player>();
        //     if (found != null)
        //     {
        //         float sqrDistance = (found.transform.position - transform.position).sqrMagnitude;

        //         print("f");
        //         isTargetDetected = sqrDistance <= detectRange * detectRange;
        //         if (isTargetDetected) this.player = found;
        //         return;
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

    public virtual bool hasTarget => player != null && isTargetDetected;

    public virtual float getSearchInterval() => searchGap;
    public virtual void updatePath(float deltaTime) {
        
        if (pathFindTimer > 0 || !hasTarget)
        {
            pathFindTimer -= Time.deltaTime;
            return;
        }
    }

    public virtual void trackTarget(float deltaTime) { }
    public virtual bool beginWander() { return false; }
    public virtual bool tryWander(float deltaTime) { return false; }
    public virtual void onWanderExit() { }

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

    public virtual bool attackPoint()
    {
        
        return false;
    }

    public virtual bool canAttack()
    {
        return true;
    }

    public virtual bool shouldAttackEnd()
    {
        
        return true;
    }
}

public enum WalkingDirState
{
    BACK = 0, RIGHT = 1, FRONT = 2, LEFT = 3, STOP = -1
}
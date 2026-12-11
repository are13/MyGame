using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

public class LivingEntity : MonoBehaviour
{

    public UnityEvent<float, float> onEntityHealthChanged;
    public UnityEvent<LivingEntity> onEntityDie;
    public float speed;
    public float damage;
    public float maxHealth;
    public float hurtCD;
    public float attackCD;
    public string PreFab;
    public GameObject healthBar;
    public bool doesHealthBarFollow = false;
    public float HEALTH_BAR_OFFSET;
    public Camera cameraCache;
    public Rigidbody2D selfRb;
    public Animator animator;


    protected HealthBarUIController healthBarCs;
    protected IObjectPool<LivingEntity> ownPool;
    protected float currentHealth;
    protected float HurtTimer;
    protected float attackTimer;
    protected bool isDie = false;
    //********changed********* 动画相关的转换逻辑（isHurting / endHurting / 死亡计时）已经下放到 Player 和敌人的状态机，
    // 基类只保留"数值 + 池 + 生死标记"这些和表现无关的东西


    public float getMaxHealth => maxHealth;

    protected virtual void Awake()
    {
        if (selfRb == null) selfRb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        cameraCache = Camera.main;
        if (doesHealthBarFollow) healthBar.transform.position = new Vector3(transform.position.x, transform.position.y + HEALTH_BAR_OFFSET, transform.position.z);
    }

    protected virtual void Update()
    {
    }

    protected virtual void LateUpdate()
    {

        // if (doesHealthBarFollow && healthBar != null && Camera.main != null)
        // {

        //     var targetPos = cameraCache.WorldToScreenPoint(new Vector3(transform.position.x, transform.position.y + HEALTH_BAR_OFFSET, transform.position.z));
        //     healthBar.transform.position = Vector3.Lerp(healthBar.transform.position, targetPos, 0.5f);
        // }
    }



    protected virtual void FixedUpdate()
    {

        if (!GameManager.manager.isFrozen)
        {

            HurtTimer -= Time.deltaTime;
            attackTimer -= Time.deltaTime;
        }

        // if(isDie) afterDie();
    }

    public float getHealth()
    {

        return currentHealth;
    }

    public virtual float getDamage()
    {

        return damage;
    }

    public virtual void hurt(float _damage)
    {
        // print("hurt");
        if (isDie || HurtTimer > 0) return;
        currentHealth -= _damage;
        onEntityHealthChanged?.Invoke(currentHealth, _damage);
        HurtTimer = hurtCD;

        if (currentHealth <= 0)
        {
            onEntityDie?.Invoke(this);
            isDie = true;

        }
    }

    public virtual void setAttack(float attack)
    {

        damage = attack;
    }

    public virtual void setSpeed(float speed)
    {

        this.speed = speed;
    }

    public virtual void setHealth(float newHealth)
    {

        onEntityHealthChanged?.Invoke(newHealth, newHealth - currentHealth);
        currentHealth = newHealth;
    }

    public void setPool(IObjectPool<LivingEntity> pool) => ownPool = pool;

    public virtual void onSpawn(Vector3 position, float hp = -1, float maxHp = -1)
    {
        selfRb.linearVelocity = Vector2.zero;

        gameObject.SetActive(true);

        isDie = false;

        transform.position = position;
        if (maxHp > 0) { maxHealth = maxHp; }

        if (hp > 0 && hp <= maxHealth) setHealth(hp);
        else setHealth(maxHealth);
    }

    public virtual void afterDie()
    {
        releaseToPool();
    }

    public virtual void releaseToPool()
    {
        if (ownPool != null) ownPool.Release(this);
        else gameObject.SetActive(false);
    }

    public void onDespawn()
    {

        // print("die");
        gameObject.SetActive(false);
    }
}
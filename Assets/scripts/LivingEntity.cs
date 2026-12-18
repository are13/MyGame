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
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    public Color initColor;
    public Vector3 initScale;


    protected HealthBarUIController healthBarCs;
    protected IObjectPool<LivingEntity> ownPool;
    protected float currentHealth;
    protected float HurtTimer;
    [SerializeField]
    protected float attackTimer;
    protected bool isDie = false;

    public float getMaxHealth => maxHealth;

    protected virtual void Awake()
    {
        if (selfRb == null) selfRb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();

        initColor = spriteRenderer.color;
        initScale = transform.localScale;
    }

    protected virtual void Start()
    {

        currentHealth = maxHealth;
        cameraCache = Camera.main;
        if (doesHealthBarFollow) healthBar.transform.position = new Vector3(transform.position.x, transform.position.y + HEALTH_BAR_OFFSET, transform.position.z);

        GameManager.manager.onGameFrozen.AddListener(onGamePause);
        GameManager.manager.onGameResume.AddListener(onGameResume);
    }
    protected virtual void OnDestroy()
    {
        GameManager.manager.onGameFrozen.RemoveListener(onGamePause);
        GameManager.manager.onGameResume.RemoveListener(onGameResume);
    }

    protected void Update()
    {
        updateForced();
        if (GameManager.manager.isFrozen) return;
        updateLogic();
    }

    protected void LateUpdate()
    {
        lateUpdateForced();
        if (GameManager.manager.isFrozen) return;
        lateUpdateLogic();
    }

    protected void FixedUpdate()
    {
        updateFixedForced();
        if (GameManager.manager.isFrozen) return;
        updateFixedLogic();
    }

    protected virtual void updateForced() { }
    protected virtual void updateLogic() { }
    protected virtual void updateFixedForced() { }
    protected virtual void updateFixedLogic()
    {

        if (GameManager.manager.isFrozen) return;

        // print(HurtTimer);
        HurtTimer -= Time.deltaTime;
        attackTimer -= Time.deltaTime;


        // if(isDie) afterDie();
    }
    protected virtual void lateUpdateForced() { }
    protected virtual void lateUpdateLogic() { }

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

        float actual = Mathf.Clamp(newHealth, 0, maxHealth);
        onEntityHealthChanged?.Invoke(actual, actual - currentHealth);
        currentHealth = actual;
    }

    public virtual void setMaxHealth(float maxHealth)
    {

        this.maxHealth = maxHealth;
    }

    public void setPool(IObjectPool<LivingEntity> pool) => ownPool = pool;

    public virtual void onSpawn(Vector3 position, float hp = -1, float maxHp = -1)
    {
        transform.localScale = initScale;
        spriteRenderer.color = initColor;

        gameObject.SetActive(true);

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }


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

        transform.localScale = initScale;
        spriteRenderer.color = initColor;
        gameObject.SetActive(false);
    }

    public void onGamePause()
    {

        selfRb.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    public void onGameResume()
    {
        selfRb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
}
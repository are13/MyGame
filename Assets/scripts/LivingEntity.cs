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
    
    protected IObjectPool<LivingEntity> ownPool;
    protected float currentHealth;
    protected Animator animator;
    protected float HurtTimer;
    protected float attackTimer;
    protected Rigidbody2D selfRb;
    protected bool isDie = false;

    public float getMaxHealth => maxHealth;

    protected virtual void Awake()
    {
        selfRb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    protected virtual void Start()
    {

        
        currentHealth = maxHealth;
    }

    protected virtual void Update()
    {
    }



    protected virtual void FixedUpdate()
    {

        if (!GameManager.manager.isFrozen)
        {

            HurtTimer -= Time.deltaTime;
            attackTimer -= Time.deltaTime;
        }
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
        if (maxHp > 0) { maxHealth = maxHp;}

        if (hp > 0 && hp <= maxHealth) setHealth(hp);
        else setHealth(maxHealth);
    }

    public void onDespawn()
    {
        gameObject.SetActive(false);
    }
}
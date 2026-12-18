

using UnityEngine;
using UnityEngine.Pool;

public abstract class Bullet : MonoBehaviour
{
    public GameObject pillPrefab;
    public LivingEntity owner;
    public float speed = 5f;
    public float baseDamage = 20;
    public float lifeTime = 2f;
    public Rigidbody2D rb;
    [SerializeField]
    protected string tagToCmp = "Player";
    protected float timer;
    protected bool isDead;
    protected Vector2 velocity;
    protected IObjectPool<Bullet> pool;

    protected virtual void Start()
    {


    }

    protected virtual void FixedUpdate()
    {

        // if (GameManager.manager.isFrozen) return;
        FixedUpdateLogic();
    }

    protected virtual void FixedUpdateLogic()
    {
        if (isDead) return;

        timer -= Time.fixedDeltaTime;
        // print(timer);
        if (timer <= 0f)
        {
            // despawn();
            pool?.Release(this);
            return;
        }

        // if (rb == null) transform.position += (Vector3)(velocity * Time.fixedDeltaTime);
    }

    public void setPool(IObjectPool<Bullet> pool) => this.pool = pool;
    public virtual void onDespawn()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;

        owner = null;
        // baseDamage = 0f;
        timer = 0f;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(tagToCmp))
        {
            if (collision.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                // if (collision.gameObject == gameObject) return;
                // print("aaasss");
                attackAble.attack(owner, baseDamage * owner.getDamage());
                pool?.Release(this);
            }
        }
    }

    // public virtual void init(LivingEntity owner, Vector2 direction, float speed, float damage, float lifeTime = -1f)
    // {
    //     setOwner(owner);
    //     baseDamage = damage;

    //     if (lifeTime > 0f) this.lifeTime = lifeTime;

    //     timer = this.lifeTime;
    //     isDead = false;

    //     velocity = direction.normalized * speed;

    //     if (rb != null) rb.linearVelocity = velocity;
    //     else Debug.LogWarning($"{name} no rb");
    // }

    public virtual void onSpawn(LivingEntity owner, Vector3 position, float angle, float speed, float baseDamage, float lifeTime = -1f)
    {

        setOwner(owner);
        transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0, angle));
        if (speed > 0) this.speed = speed;
        if (rb != null) rb.linearVelocity = Maths.getDirection(angle).normalized * this.speed;
        else Debug.LogWarning($"{name} no rb");

        if (baseDamage > 0) this.baseDamage = baseDamage;
        if (lifeTime > 0f) this.lifeTime = lifeTime;

        timer = this.lifeTime;
        isDead = false;
    }

    protected virtual void despawn()
    {

        isDead = true;
        onDespawn();
    }

    public virtual void setOwner(LivingEntity owner)
    {

        this.owner = owner;
        if (owner is Player)
        {
            tagToCmp = "enemy";
        }
    }
}
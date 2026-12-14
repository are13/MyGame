

using UnityEngine;
using UnityEngine.Pool;

public abstract class Bullet : MonoBehaviour
{
    public GameObject pillPrefab;
    public GameObject ownerObj;
    public LivingEntity owner;
    public float speed = 5f;
    public float baseDamage = 20;
    public float lifeTime = 2f;
    public Rigidbody2D rb;
    string tagToCmp = "Player";
    protected float timer;
    protected bool isDead;
    protected Vector2 velocity;
    protected IObjectPool<Bullet> pool;

    protected virtual void Start()
    {

        owner = ownerObj.GetComponent<LivingEntity>();
        if (owner is Player)
        {
            tagToCmp = "Enemy";
        }
    }

    protected virtual void FixedUpdate()
    {

        if (GameManager.manager.isFrozen) return;
        FixedUpdateLogic();
    }

    protected virtual void FixedUpdateLogic()
    {
        if (isDead) return;

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f)
        {
            despawn();
            return;
        }

        if (rb == null) transform.position += (Vector3)(velocity * Time.fixedDeltaTime);
    }

    public void setPool(IObjectPool<Bullet> pool) => this.pool = pool;
    public void onDespawn()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;

        owner = null;
        baseDamage = 0f;
        timer = 0f;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        // print(collision.gameObject.GetComponent<Player>());
        if (collision.gameObject.CompareTag(tagToCmp))
        {
            if (collision.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                if (collision.gameObject == gameObject || attackAble is enemy) return;
                attackAble.attack(owner, baseDamage * owner.getDamage());
                despawn();
            }
        }
    }

    public virtual void init(LivingEntity owner, Vector2 direction, float speed, float damage, float lifeTime = -1f)
    {
        this.owner = owner;
        baseDamage = damage;

        if (lifeTime > 0f) this.lifeTime = lifeTime;

        timer = this.lifeTime;
        isDead = false;

        velocity = direction.normalized * speed;

        if (rb != null) rb.linearVelocity = velocity;
        else Debug.LogWarning($"{name} no rb");
    }

    public virtual void onSpawn(Vector3 position, float angle, float lifeTime = -1, float speed = -1, float baseDamage = -1)
    {

        transform.SetPositionAndRotation(transform.position, Quaternion.Euler(0, 0, angle));
        rb.linearVelocity = Maths.getDirection(angle).normalized * speed;
        if (baseDamage != -1) this.baseDamage = baseDamage;
        if (lifeTime != -1) this.lifeTime = lifeTime;
    }

    protected virtual void despawn()
    {

    }
}
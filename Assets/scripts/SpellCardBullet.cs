using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

/// <summary>
/// 符卡弹体：直线飞行，命中敌人走 IAttackAble.attack(owner, damage)，命中地形或超时后消失。
/// 由 SpellCardItem 生成并 init()；prefab 上必须有 Rigidbody2D（Kinematic 也行）+ 一个 IsTrigger 的 Collider2D，
/// 否则 OnTriggerEnter2D 不会触发。
/// </summary>
public class SpellCardBullet : MonoBehaviour
{
    public float lifeTime = 2.5f;

    LivingEntity owner;
    float damage;
    float timer;
    bool isDead;

    Rigidbody2D rb;
    Vector2 velocity;

    //********changed********* 对象池引用：由 SpellCardBulletPool 创建时注入；为空说明是手动摆在场景里的，退化成 Destroy
    IObjectPool<SpellCardBullet> pool;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void setPool(IObjectPool<SpellCardBullet> pool) => this.pool = pool;

    //********changed********* 回池前由池子调用：清速度、丢掉 owner 引用，避免下一发带着上一发的状态
    public void onDespawn()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;

        owner = null;
        damage = 0f;
        timer = 0f;
    }

    //********changed********* 由 GameManager.spawnSpellCardBullet 调用：owner 用来结算伤害和排除自己人
    // direction 必须是已归一化的方向；lifeTime 传负数表示沿用 prefab 上配的值
    public void init(LivingEntity owner, Vector2 direction, float speed, float damage, float lifeTime = -1f)
    {
        this.owner = owner;
        this.damage = damage;

        if (lifeTime > 0f) this.lifeTime = lifeTime;

        timer = this.lifeTime;
        isDead = false;

        velocity = direction.normalized * speed;

        if (rb != null) rb.linearVelocity = velocity;
        else Debug.LogWarning($"{name} 上没有 Rigidbody2D，符卡不会移动也不会命中（预制体要加 Rigidbody2D + IsTrigger 碰撞体）");
    }

    void FixedUpdate()
    {
        if (isDead) return;

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f)
        {
            despawn();
            return;
        }

        //********changed********* 有刚体就交给物理积分；没有刚体时退化成手动位移，至少能飞
        if (rb == null) transform.position += (Vector3)(velocity * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        //********changed********* 出膛瞬间不要打到自己
        if (owner != null && other.gameObject == owner.gameObject) return;

        if (other.TryGetComponent<IAttackAble>(out var target))
        {
            //********changed********* 玩家的符卡只打怪：不打玩家自己，也先不打 NPC / 可交互物
            if (!(target is enemy)) return;

            target.attack(owner, damage);
            despawn();
            return;
        }

        //********changed********* 撞到地形（tilemap 碰撞体）就消失，别穿墙飞
        if (other.TryGetComponent<TilemapCollider2D>(out _)) despawn();
    }

    void despawn()
    {
        if (isDead) return;
        isDead = true;

        //********changed********* 池化：回池（池子负责清速度 + SetActive(false)）；没有池就直接销毁
        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }
}

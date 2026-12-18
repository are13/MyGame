

using UnityEngine;
using UnityEngine.Tilemaps;

public class FireBallBullet : Bullet
{

    public Animator animator;
    public override void onSpawn(LivingEntity owner, Vector3 position, float angle, float speed, float baseDamage, float lifeTime = -1)
    {
        base.onSpawn(owner, position, angle, speed, baseDamage, lifeTime);
        // animator.Play();
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (owner != null && other.gameObject == owner.gameObject) return;

        base.OnTriggerEnter2D(other);

        if (other.TryGetComponent<TilemapCollider2D>(out _)) pool?.Release(this);
    }
}
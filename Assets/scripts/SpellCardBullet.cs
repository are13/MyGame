using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;

public class SpellCardBullet : Bullet
{

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (owner != null && other.gameObject == owner.gameObject) return;

        base.OnTriggerEnter2D(other);

        if (other.TryGetComponent<TilemapCollider2D>(out _)) pool?.Release(this);
    }
}

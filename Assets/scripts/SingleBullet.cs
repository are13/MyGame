

using UnityEngine;

public class SingleBullet : Bullet
{

    
    
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        // print(collision.gameObject.GetComponent<Player>());
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                if (collision.gameObject == gameObject || attackAble is enemy) return;
                attackAble.attack(owner, baseDamage * owner.getDamage());
                Destroy(gameObject);
            }
        }
    }
}
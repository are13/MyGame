

using System.Collections.Generic;
using UnityEngine;

public class LavaFloor : MonoBehaviour
{

    public float damage;
    Dictionary<Collider2D, IAttackAble> stayed = new Dictionary<Collider2D, IAttackAble>();

    public void OnTriggerStay2D(Collider2D collision)
    {

        if (stayed.TryGetValue(collision, out var target))
        {

            target.attack(null, damage);
            return;
        }

        var attackAble = collision.gameObject.GetComponentInParent<IAttackAble>();

        if (attackAble != null)
        {
            if (attackAble is IFeetEntity)
            {

                attackAble.attack(null, damage);
                stayed[collision] = attackAble;
            }
        }
    }
}
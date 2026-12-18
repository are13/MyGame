

using System.Collections.Generic;
using UnityEngine;

public class LavaFloor : MonoBehaviour
{

    public float damage;
    Dictionary<Collider2D,IAttackAble> stayed = new Dictionary<Collider2D, IAttackAble>();

    public void OnTriggerStay2D(Collider2D collision)
    {

        if(stayed.TryGetValue(collision,out var target))
        {
            
            target.attack(null,damage);
            return;
        }
        
        if(collision.gameObject.TryGetComponent<IFeetEntity>(out _) && collision.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
        {
            
            attackAble.attack(null,damage);
            stayed[collision] = attackAble;
        }
    }

    
}
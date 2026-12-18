

using UnityEngine;

public class HellMonster : RemoteAttackEnemy, IFeetEntity
{
    
    [field: SerializeField]
    public GameObject feetObj {set;get;}
}
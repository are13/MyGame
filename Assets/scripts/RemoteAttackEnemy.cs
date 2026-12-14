
using UnityEngine;

public class RemoteAttackEnemy : enemy
{
    public GameObject[] pillTypes;
    public float spawnHeight = 1.5f;
    public float walkCD = 2f;
    public float dirGap = 10;

    public float attackRange = 30f;

    [SerializeField]
    float walkTimer;
    public override int idleAnim => Animator.StringToHash("idle");
    public override float getAttackRange() => attackRange;

    protected override void Start()
    {
        base.Start();
        attackTimer = attackCD;
    }
}

using UnityEngine;

/// <summary>
/// 死亡（终态）。第 3 步只负责"进状态时把死亡动画开起来"，掉落/回收仍然由动画事件 afterDie 走原来的路。
/// 第 5 步会把 dropLoot / 回收统一收进这个状态。
/// </summary>
public class EnemyDie : EnemyStateBase
{
    
    static readonly int hasDieHash = Animator.StringToHash("hasDie");

    public EnemyDie(enemy enemy) : base(enemy){}
    
    public override void onEnter()
    {
        //********changed********* enemy.hurt 现在只切状态、不再自己 SetBool(hasDie)，所以死亡动画要在 onEnter 里开
        enemyController.stopMove();
        enemyController.animator.SetBool(hasDieHash, true);
    }

    public override void onExit()
    {
        //********changed********* 池化复用时要把死亡标记清掉
        enemyController.animator.SetBool(hasDieHash, false);
    }
}

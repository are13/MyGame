

using UnityEngine;

public class EnemyTrack : EnemyMoveState
{

    public EnemyTrack(enemy enemy) : base(enemy) { }

    public override void onEnter()
    {
        resetDir();
        animPlay();
    }

    public override void onFixedUpdate(float deltaTime)
    {
        enemyController.updateTrackDetection();
        if (!enemyController.hasTarget)
        {

            // Debug.Log("asdadadaaefefaf");
            stateMachine.changeState(EnemyStateTypes.IDLE);
            return;
        }


        enemyController.updatePath(deltaTime);

        enemyController.trackTarget(deltaTime);

        if (enemyController is Hecatia hecatia)
        {
            if (hecatia.canSpawn())
            {

                // Debug.Print($"here");
                stateMachine.changeState(EnemyStateTypes.SPAWN_BALL);

                return;
            }
        }
        if (enemyController.canBeginAttack()) stateMachine.changeState(EnemyStateTypes.ATTACK_POINT);
    }

    public override void onExit()
    {
    }
}

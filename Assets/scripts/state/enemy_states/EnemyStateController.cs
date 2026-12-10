
// using UnityEngine;

// public class EnemyStateController
// {

//     [Header("Refs")]
//     public Transform player;
//     public Rigidbody2D selfRb;
//     public Animator animator;

//     [Header("Params")]
//     public float detectRange = 6f;
//     public float attackRange = 1.2f;
//     public float attackCD = 1f;
//     public float speed = 2f;

//     public float AttackTimer { get; set; }
//     public bool IsDead { get; private set; }

//     public EnemyStateMachine stateMachine { get; private set; }

//     void Awake()
//     {
//         stateMachine = new EnemyStateMachine();
//         stateMachine.register(EnemyStateTypes.IDLE, new EnemyIdle(this));
//         stateMachine.register(EnemyStateTypes.TRACK, new EnemyTrack(this));
//         stateMachine.register(EnemyStateTypes.ATTACK_POINT, new EnemyAttackPoint(this));
//         stateMachine.register(EnemyStateTypes.ATTACK, new EnemyAttack(this));
//         stateMachine.register(EnemyStateTypes.HURT, new EnemyHurt(this));
//         stateMachine.register(EnemyStateTypes.DIE, new EnemyDie(this));

//         stateMachine.changeState(EnemyStateTypes.IDLE, true);
//     }

//     public void FixedUpdate(float deltaTime) => stateMachine.FixedUpdate(deltaTime);
// }
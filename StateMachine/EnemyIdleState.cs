using UnityEngine;

[CreateAssetMenu(menuName = "EnemyStates/Idle")]

public class EnemyIdleState : NewBaseState<EnemyCharacter>
{
    EnemyCharacter enemyChar;

    static float minTimeInIdleState = 0.2f;

    private float minTimeTimer;

    public override void Enter(EnemyCharacter character)
    {
        enemyChar = character;
        enemyChar.Path.simulateMovement = true;
        enemyChar.FindBestTarget();

        minTimeTimer = minTimeInIdleState;
        if(enemyChar.animatorController)
        enemyChar.animatorController.SwitchAnimation(AnimationsToSwtichTo.Idle);
    }

    public override void Exit()
    {

    }

    public override void FixedTick(float fixedDeltaTime)
    {
    }

    public override void Tick(float deltaTime)
    {
        minTimeTimer -= deltaTime;

        if (minTimeTimer > 0)
            return;

        minTimeTimer = minTimeInIdleState; // reset the timer

        // Try to find a new target
        enemyChar.FindBestTarget();

        if (enemyChar.targetDamageable != null && enemyChar.targetDamageable.Transform != null)
        {
            // Found a valid target, switch to moving/attacking
            enemyChar.enemyStateMachine.SwitchState(enemyChar.moveToTargetState, enemyChar);
        }
        // else: stay idle until next check
    }

}

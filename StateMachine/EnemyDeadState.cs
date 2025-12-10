using UnityEngine;

[CreateAssetMenu(menuName = "EnemyStates/Dead")]
public class EnemyDeadState : NewBaseState<EnemyCharacter>
{
    private EnemyCharacter enemyChar;
    public override void Enter(EnemyCharacter character)
    {
        Debug.Log("Etnered dead");
        enemyChar = character;
        if(enemyChar.animatorController)
        enemyChar.animatorController.SwitchAnimation(AnimationsToSwtichTo.Dead);

        if(enemyChar.WeaponDeath)
            Instantiate(enemyChar.WeaponDeath,enemyChar.transform.position, Quaternion.identity);
    }

    public override void Exit()
    {

    }

    public override void FixedTick(float fixedDeltaTime)
    {
    }

    public override void Tick(float deltaTime)
    {
        if (IsAnimationFinished())
        {
            Debug.Log("done");
            // animation done — do something
           enemyChar.ReturnToPool();
        }

    }

    public bool IsAnimationFinished()
    {
        if(!enemyChar.animatorController) return true;
        if(!enemyChar.animatorController.animator) return true;
        AnimatorStateInfo info = enemyChar.animatorController.animator.GetCurrentAnimatorStateInfo(0);

        if(info.loop) return true; //is a looping animation.(They never end therfore just say its ended)
        // just check if current animation reached the end
        return info.normalizedTime >= 1f;
    }


}
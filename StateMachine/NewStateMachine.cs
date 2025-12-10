using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewStateMachine<T> where T : BaseAICharacter
{
    public NewBaseState<T> CurrentState { get; private set; }

    public bool canSwtichState = true;
    public virtual void SwitchState(NewBaseState<T> newState, T characterContext)
    {
        if (!canSwtichState)
        {
            Debug.Log("Trying to switch state but cannt");
             return;
        }
        
        CurrentState?.Exit();
        CurrentState = newState;
        //Debug.Log("Switching to state: " + CurrentState.name);
        CurrentState?.Enter(characterContext);
    }
}

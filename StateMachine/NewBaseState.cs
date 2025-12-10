using UnityEngine;


public abstract class NewBaseState<T> : ScriptableObject where T : BaseAICharacter
{
    public abstract void Enter(T character);
    public abstract void Tick (float deltaTime);
    public abstract void FixedTick(float fixedDeltaTime);
    public abstract void Exit();
}

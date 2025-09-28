using UnityEngine;

public abstract class BaseState
{
    public EnemyBase enemy;
    public MonoBehaviour stateMachine;

    public abstract void Enter();
    public abstract void Perform();
    public abstract void Exit();
}

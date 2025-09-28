using UnityEngine;

public class FloatingRockStateMachine : MonoBehaviour
{
    private BaseState currentState;
    private FloatingRockEnemy enemy;

    public void Initialize(FloatingRockEnemy enemyRef)
    {
        enemy = enemyRef;
        ChangeState(new FloatingRockAttackState());
    }

    public void ChangeState(BaseState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.enemy = enemy; // BaseState.enemy is EnemyBase
        currentState.stateMachine = this;
        currentState.Enter();
    }

    public void Perform()
    {
        currentState?.Perform();
    }
}

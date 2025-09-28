using UnityEngine;

public class SlimeStateMachine : MonoBehaviour
{
    private BaseState currentState;
    private SlimeEnemy enemy;
    public BaseState CurrentState => currentState;

    public void Initialize(SlimeEnemy enemyRef)
    {
        enemy = enemyRef;
        ChangeState(new SlimeAttackState());
    }

    public void ChangeState(BaseState newState)
    {
        if (currentState != null)
            currentState.Exit();

        currentState = newState;

        if (currentState != null)
        {
            currentState.enemy = enemy;
            currentState.stateMachine = this;
            currentState.Enter();
        }
    }

    public void Perform()
    {
        if (currentState != null)
            currentState.Perform();
    }
}

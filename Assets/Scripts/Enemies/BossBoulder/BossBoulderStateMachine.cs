using UnityEngine;

public class BossBoulderStateMachine : MonoBehaviour
{
    private BaseState currentState;
    private BossBoulderEnemy enemy;
    public BaseState CurrentState => currentState;

    public void Initialize(BossBoulderEnemy enemyRef)
    {
        enemy = enemyRef;
        ChangeState(new BossRollState());
    }

    public void ChangeState(BaseState newState)
    {
        currentState?.Exit();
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
        currentState?.Perform();
    }
}

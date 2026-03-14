using UnityEngine;

/// <summary>
/// State Machine Core - Quản lý các trạng thái của Player
/// </summary>
public class StateMachine : MonoBehaviour
{
    [Header("Debug")]
    [SerializeField] private string currentStateName;
    
    private IState currentState;
    private IState previousState;
    
    public IState CurrentState => currentState;
    public IState PreviousState => previousState;
    
    public void ChangeState(IState newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
            previousState = currentState;
        }
        
        currentState = newState;
        currentStateName = currentState.GetType().Name;
        
        if (currentState != null)
        {
            currentState.Enter();
        }
    }
    
    private void Update()
    {
        if (currentState != null)
        {
            currentState.Update();
        }
    }
    
    private void FixedUpdate()
    {
        if (currentState != null)
        {
            currentState.FixedUpdate();
        }
    }
    
    public bool IsInState<T>() where T : IState
    {
        return currentState is T;
    }
}

/// <summary>
/// Interface cho tất cả các State
/// </summary>
public interface IState
{
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
}

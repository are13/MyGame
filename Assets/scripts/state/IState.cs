
public interface IState
{
    
    void onEnter();
    void onFixedUpdate(float deltaTime);

    void onUpdate(float deltaTime);

    void onExit();
}

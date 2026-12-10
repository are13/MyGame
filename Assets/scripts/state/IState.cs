

public interface IState
{
    
    void onEnter();

    void onUpdate(float deltaTime);

    void onExit();
}
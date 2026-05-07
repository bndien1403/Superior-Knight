using UnityEngine;

public interface IState
{
    int Priority { get; }
    bool ReadyToRun();
    bool IsRunning { get; }
    void OnEnter();
    void OnUpdate();
    void OnExit();

}

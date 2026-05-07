using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class StateManager : MonoBehaviour
{
    [SerializeField] private IState CurrentState;
    private List<IState> _states = new List<IState>();
    public event Action<IState> OnStateChanged;

    public void RegisterState(IState state)
    {
        if(!_states.Contains(state))
             _states.Add(state);
    }

    void Update()
    {
        CurrentState?.OnUpdate();   // 1. Update state hiện tại
        CheckState(); 
    }

    public void ChangeState(IState newState)
    {
        CurrentState?.OnExit();
        CurrentState = newState;
        CurrentState?.OnEnter();
        
        OnStateChanged?.Invoke(CurrentState);
    }

    private void CheckState()
    {
        IState next = null;

        foreach (IState state in _states)
        {
          
            if (!state.ReadyToRun()) continue;

            if (next == null || state.Priority > next.Priority)
                next = state;
        }
     

        // Không có state nào ReadyToRun → giữ nguyên
        if (next == null) return;

        // State hiện tại vẫn là tốt nhất → không đổi
        if (next == CurrentState) return;

        // State hiện tại đang chạy và priority cao hơn hoặc bằng → không chen ngang
        if (CurrentState != null 
            && CurrentState.IsRunning 
            && CurrentState.Priority >= next.Priority) return;

        ChangeState(next);
    }
}

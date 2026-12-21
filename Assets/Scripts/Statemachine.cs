using System;
using System.Collections.Generic;
using UnityEngine;

public  class State {
    public List<Action> enterActions { get; set; }
    public List<Action> updateActions { get; set; }
    public List<Action> fixedUpdateActions { get; set; }
    public List<Action> exitActions { get; set; }

    public State() {
        enterActions = new();
        updateActions = new();
        fixedUpdateActions = new();
        exitActions = new();
    }

    public virtual void OnEnterState() {
        RunFunctions(enterActions);
    }
    public virtual void OnUpdateState() {
        RunFunctions(updateActions);
    }
    
    public virtual void OnFixedUpdateState() {
        RunFunctions(fixedUpdateActions);
    }
    public virtual void OnExitState() {
        RunFunctions(exitActions);
    }

    protected void RunFunctions(List<Action> actions) {
        if (actions.Count <= 0) return;

        foreach(Action action in actions) {
            action?.Invoke();
        }
    }
}

public class Statemachine : MonoBehaviour
{
    protected List<State> allStates = new();
    protected State currentState;
    public void ChangeState(State state) {
        if (allStates.Count <= 0) return;


        if(currentState != state && allStates.Contains(state)) {
            currentState?.OnExitState();
            currentState = state;
            currentState.OnEnterState();
        }
    }

    public void UpdateStatemachine() {
        if (currentState == null) return;

        currentState.OnUpdateState();
    }

    public void FixedUpdateStatemachine() {
        if (currentState == null) return;

        currentState.OnFixedUpdateState();
    }




}

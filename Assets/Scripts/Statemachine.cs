using System;
using System.Collections.Generic;
using UnityEngine;

public  class State {
    //This is my attempt just keeping certain actions in lists and then firing them of, no need to inherit anything
    //Also kept in mind that if you want it to look a bit cleaner you can inherit and write what happens in the different states.
    //I just think this was a cool way of doing it. Performance better or worse? probably ?better? but messier to read.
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
    //Wanted to try and make a more versatile statemachine without states having monobehaviour and being able to modified at run time
    protected List<State> allStates = new();
    protected State currentState;
    public void ChangeState(State state) {
        if (allStates.Count <= 0) return;


        if(currentState != state && allStates.Contains(state)) {
            currentState?.OnExitState();
            currentState = state;
            currentState?.OnEnterState();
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

using System;
using System.Collections.Generic;

namespace Xuan
{
    public enum EStateMachine
    {
        Root,
        OutGame,
        InGame

    }
    public interface IState
    {
        void OnEnter();
        void OnUpdate(float dt);
        void OnExit();
    }
    public interface IFSM
    {
        void RegisterState(IState state);
        void AddTransition(string from, string to);
        void TransferState(string to);
    }
    public class FSM : IFSM
    {
        public Dictionary<string, IState> states;
        public Dictionary<string, HashSet<string>> transitions;
        public IState curState;
        public string entryState;

        #region IStateMachine
        public void AddTransition(string from, string to)
        {
            if (!transitions.ContainsKey(from))
                transitions.Add(from, new HashSet<string>());
            transitions[from].Add(to);
        }
        public void RegisterState(IState state)
        {
            states.Add(state.GetType().ToString(), state);
        }


        public void TransferState(string to)
        {
            if (states[to] == null)
                throw new Exception("No such state!");
            if (curState != null && (!transitions.TryGetValue(curState.GetType().ToString(), out var tos) || !tos.Contains(to)))
                throw new Exception("No such transition");
            curState?.OnExit();
            curState = states[to];
            curState.OnEnter();
        }
        #endregion
    }
}
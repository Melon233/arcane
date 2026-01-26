using System;
using System.Collections.Generic;
using UnityEditorInternal;
using Xuan.Common;

namespace Xuan
{
    public interface IState
    {
        void OnEnter();
        void OnTick(float dt);
        void OnExit();
    }
    public interface IStateMachine
    {
        void RegisterState(IState state);
        void AddTransition(IState from, IState to);
        void TransferState(IState to);
    }
    public class StateMachine : IModule, IStateMachine
    {
        public HashSet<IState> states;
        public Dictionary<IState, IState> transitions;
        public IState curState;

        #region IStateMachine
        public void AddTransition(IState from, IState to)
        {
            transitions.Add(from, to);
        }
        public void RegisterState(IState state)
        {
            states.Add(state);
        }

        public void TransferState(IState to)
        {
            if (!states.Contains(to))
                throw new Exception("No such state!");
            if (!transitions.TryGetValue(to, out var state) || state == null)
                throw new Exception("No such transition");
            curState.OnExit();
            curState = to;
            curState.OnEnter();
        }
        #endregion
        #region IModule
        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnFixedUpdate()
        {
            throw new NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            curState.OnTick(dt);
        }


        #endregion

    }
}
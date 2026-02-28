using Xuan.Infra;

namespace Xuan
{
    public enum EGameState
    {
        PreludeState,

        EntryState,

        InGameState
    }
    public class GameFSM : FSM, IModule
    {
        public GameFSM()
        {
            RegisterState(new PreludeState());
            RegisterState(new EntryState());
            RegisterState(new InGameState());

            AddTransition(EGameState.PreludeState.ToString(), EGameState.EntryState.ToString());
            AddTransition(EGameState.EntryState.ToString(), EGameState.InGameState.ToString());
            AddTransition(EGameState.InGameState.ToString(), EGameState.EntryState.ToString());

            entryState = "PreludeState";
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnStart()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate()
        {
            throw new System.NotImplementedException();
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Xuan.Infra;

namespace Xuan.Input
{
    public interface IInputModule
    {
        List<int> GetActions(int tick);
    }
    public class InputModule : IModule, IInputModule
    {
        private List<List<int>> actions = new List<List<int>>();
        private Keyboard keyboard = new Keyboard();
        private Mouse mouse = new Mouse();

        public List<int> GetActions(int tick)
        {
            return actions[tick];
        }

        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnFixedUpdate()
        {
            throw new System.NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {
            if (keyboard.wKey.wasPressedThisFrame)
            {
                Debug.Log("W key was pressed");
            }
        }
        public void OnMove(InputAction.CallbackContext context)
        {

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
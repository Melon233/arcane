using System;
using System.Collections.Generic;
using UnityEngine;

namespace Xuan
{
    public class ViewModel
    {
        public Dictionary<string, Action> binds = new();
        public void Bind()
        {
            binds.Add("MainMenuUI_Button_Down_StartGame", () => { Debug.Log("Start Game"); });
        }
    }
}
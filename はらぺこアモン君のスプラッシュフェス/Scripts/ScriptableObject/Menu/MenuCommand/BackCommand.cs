using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BackCommand", menuName = "MenuCommands/BackCommand")]

public class BackCommand : MenuCommandBase
{
    public event Action<bool> BackToGame;
    public override void Execute()
    {
        Time.timeScale = 1f;
        BackToGame?.Invoke(false);
    }

}

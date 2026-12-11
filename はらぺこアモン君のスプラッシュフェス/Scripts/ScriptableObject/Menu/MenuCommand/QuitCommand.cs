using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "QuitCommand", menuName = "MenuCommands/QuitCommand")]
public class QuitCommand : MenuCommandBase
{
    public override void Execute()
    {
        Application.Quit();
        Debug.Log("ゲームを終了しました。");
    }
}

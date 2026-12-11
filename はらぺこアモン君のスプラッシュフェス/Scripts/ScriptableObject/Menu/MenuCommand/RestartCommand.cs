using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "RestartCommand", menuName = "MenuCommands/RestartCommand")]
public class RestartCommand : MenuCommandBase
{
    public override void Execute()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}

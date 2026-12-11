using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "LoadSceneCommand", menuName = "MenuCommands/LoadSceneCommand")]
public class LoadSceneCommand : MenuCommandBase
{
    public string sceneName;

    public event Action<string> OnSceneLoadRequested;
    public override void Execute()
    {
       OnSceneLoadRequested?.Invoke(sceneName);
    }
}

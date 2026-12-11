using UnityEngine;

/// <summary>
/// LoadSceneを用いてリスタートを行うクラス。
/// PublicMethodで呼び出す。
/// </summary>

public class LoadSceneRestart : MonoBehaviour
{
    public void RestartScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}

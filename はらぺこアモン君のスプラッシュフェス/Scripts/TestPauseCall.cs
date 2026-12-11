using UnityEngine;
using UnityEngine.InputSystem;

public class TestPauseCall : MonoBehaviour
{

    [SerializeField]
    private CallPause callPause;

    private bool isPaused = false;

    private void OnEnable()
    {
        CallPause.Pause += OnPauseChanged;
    }

    private void OnDisable()
    {
        CallPause.Pause -= OnPauseChanged;
    }

    private void OnPauseChanged(bool paused)
    {
        isPaused = paused;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.pKey.wasPressedThisFrame) {
            if (!isPaused) { 
              callPause.OnCallPause();
            }
            else {
              callPause.OnCallResume();
            }
        }
    }
}

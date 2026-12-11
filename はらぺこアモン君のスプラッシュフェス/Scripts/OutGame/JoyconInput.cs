using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Joyconおよびキーボードの入力制御と抽象化
/// </summary>
public class JoyconInput : MonoBehaviour
{
    [SerializeField]
    private float m_stickDeadZone = 0.2f;

    private List<Joycon> m_joycon;
    private bool m_isKeyBoard = true;

    public enum JoyconAction
    {
        None,
        Up,
        Down,
        Left,
        Right,
        Select,
    }

    public enum InputType
    {
        None,
        KeyDown,
        KeyStay,
        KeyUp,
    }

    private static readonly Dictionary<JoyconAction, Key> keyMap = new Dictionary<JoyconAction, Key>
    {
        { JoyconAction.Up, Key.W},
        { JoyconAction.Left, Key.A},
        { JoyconAction.Right, Key.D},
        { JoyconAction.Down, Key.S},
        { JoyconAction.Select, Key.Space }
    };

    /// <summary>
    /// Joyconリストの取得
    /// </summary>
    private void Start()
    {
        m_joycon = JoyconManager.Instance.j;
    }

    /// <summary>
    /// 接続デバイスの判定
    /// </summary>
    private void Update()
    {
        m_isKeyBoard = (m_joycon == null || m_joycon.Count <= 0);
    }

    /// <summary>
    /// 指定されたアクションと入力タイプに基づく入力判定
    /// </summary>
    public bool JoyconPress(JoyconAction action, InputType inputType)
    {
        if (m_isKeyBoard)
        {
            return action == GetKeyType(inputType);
        }
        else
        {
            return EvaluateJoyconInput(action);
        }
    }

    /// <summary>
    /// Joyconの実機入力に基づくアクション判定
    /// </summary>
    private bool EvaluateJoyconInput(JoyconAction action)
    {
        if (m_joycon == null || m_joycon.Count == 0) return false;
        Joycon joycon = m_joycon[0];

        if (action == JoyconAction.Select)
        {
            return joycon.GetButton(Joycon.Button.SHOULDER_2);
        }

        Vector2 stick = GetStickValue();
        if (stick == Vector2.zero) return false;

        float absX = Mathf.Abs(stick.x);
        float absY = Mathf.Abs(stick.y);

        if (absX > absY)
        {
            return (stick.x > 0 && action == JoyconAction.Right) ||
                   (stick.x < 0 && action == JoyconAction.Left);
        }
        else
        {
            return (stick.y > 0 && action == JoyconAction.Up) ||
                   (stick.y < 0 && action == JoyconAction.Down);
        }
    }

    /// <summary>
    /// デッドゾーンを適用したスティック入力値の取得
    /// </summary>
    public Vector2 GetStickValue()
    {
        if (m_isKeyBoard || m_joycon == null || m_joycon.Count == 0)
        {
            return Vector2.zero;
        }

        Joycon joycon = m_joycon[0];

        float[] stickRaw = joycon.GetStick();
        Vector2 stickValue = new Vector2(stickRaw[0], stickRaw[1]);

        if (Mathf.Abs(stickValue.x) < m_stickDeadZone &&
            Mathf.Abs(stickValue.y) < m_stickDeadZone)
        {
            return Vector2.zero;
        }

        return stickValue.normalized;
    }

    /// <summary>
    /// キーボードの入力状態からのアクション変換
    /// </summary>
    private static JoyconAction GetKeyType(InputType type)
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return JoyconAction.None;
        }

        foreach (var keyValue in keyMap)
        {
            switch (type)
            {
                case InputType.KeyDown:
                    if (keyboard[keyValue.Value].wasPressedThisFrame) return keyValue.Key;
                    break;
                case InputType.KeyStay:
                    if (keyboard[keyValue.Value].isPressed) return keyValue.Key;
                    break;
                case InputType.KeyUp:
                    if (keyboard[keyValue.Value].wasReleasedThisFrame) return keyValue.Key;
                    break;
            }
        }
        return JoyconAction.None;
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerManager : MonoBehaviour
{
    [SerializeField]
    private ControllerData m_controllerData = null;

    [SerializeField]
    private MousePosition m_mousePosition = null;

    [SerializeField]
    private PlayerState m_playerState = null;

    private List<Joycon> m_joycon;

    private bool m_isKeyBoard = true;

    private int m_shakeStock = 0;

    public static ControllerManager InstanceController = null;


    public enum ActionType 
    {
        None,
        Shot,
        Select,
        Cancel,
        Left,
        Right,
        MenuPlus,
        MenuMinus,
    }

    public enum InputType
    {
        None,
        KeyDown,
        KeyStay,
        KeyUp,
    }

    private static readonly Dictionary<ActionType, Key> KeyBoardMap = new Dictionary<ActionType, Key>
    {
        { ActionType.Shot, Key.Space},
        { ActionType.Left, Key.A},
        { ActionType.Right, Key.D},
        { ActionType.Select, Key.Space},
        //{ ActionType.Select, Key.Enter},
        { ActionType.Cancel, Key.Escape},
        { ActionType.MenuPlus, Key.Escape},
    };

    private static readonly Dictionary<ActionType, Joycon.Button> JoyconMap = new Dictionary<ActionType, Joycon.Button>
    {
        {ActionType.Shot, Joycon.Button.SHOULDER_1},
        //z{ActionType.Shot, Joycon.Button.SHOULDER_2},
        {ActionType.Select, Joycon.Button.SHOULDER_1},
        //{ActionType.Select, Joycon.Button.SHOULDER_2},
        {ActionType.Cancel, Joycon.Button.DPAD_DOWN},
        //{ActionType.MenuPlus, Joycon.Button.MINUS},
        {ActionType.MenuMinus, Joycon.Button.PLUS},
    };


    private void Start()
    {
        m_joycon = JoyconManager.Instance.j;

        if (InstanceController == null)
        {
            InstanceController = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    private void Update()
    {
        
        if (m_joycon.Count <= 0)
        {
            m_isKeyBoard = true;
        }
        else
        {
            m_isKeyBoard = false;
        }
    }

    /// <summary>
    /// ジョイコンの振り（加速度）の総量を返します
    /// </summary>
    public float GetJoyconShake()
    {
        if (!m_isKeyBoard)
        {
            Joycon joycon = m_joycon[0];
            var joyconShake = Mathf.Abs(joycon.GetAccel().x) +
                              Mathf.Abs(joycon.GetAccel().y) +
                              Mathf.Abs(joycon.GetAccel().z);

            if (joyconShake > m_controllerData.ShakeValueMin)
            {
                return joyconShake / m_controllerData.FixValueShake;
            }
            return 0.0f;

        }

        if (GetKeyType(InputType.KeyDown) == ActionType.Left)
        {
            m_shakeStock++;
        }
        else if (GetKeyType(InputType.KeyDown) == ActionType.Right)
        {
            m_shakeStock++;
        }

        if (m_shakeStock > m_controllerData.RequestKeyShakeValue)
        {
            m_shakeStock = 0;

            return m_controllerData.KeyShakeValue;
        }
        return 0.0f;
    }

    /// <summary>
    /// ジョイコンのボタンが押されている状態ならTrueを返します。
    /// </summary>
    public bool GetJoyconButton(ActionType action, InputType input)
    {
        if (!m_isKeyBoard)
        {
            Joycon joycon = m_joycon[0];
            if (GetJoyconType(input) == action)
            {
                return true;
            }
            return false;
        }

        if (GetKeyType(input) == action)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// ジョイコンのスティック入力の値を返します。
    /// </summary>
    /// <returns>正規化されたスティック入力</returns>
    public Vector2 GetJoyconStickValue()
    {
        if (!m_isKeyBoard)
        {
            Joycon joycon = m_joycon[0];
            Vector2 stickValue = new Vector2(joycon.GetStick()[0], joycon.GetStick()[1]);
            if (Mathf.Abs(stickValue.x) < m_controllerData.StickDeadLine &&
                Mathf.Abs(stickValue.y) < m_controllerData.StickDeadLine)
            {
                return Vector2.zero;
            }

            return stickValue.normalized;
        }
        var mousePos = m_mousePosition.CurrentMousePosition();
        Vector3 mouseVector = mousePos - m_playerState.SelfPosition();
        return mouseVector.normalized;
    }

    private ActionType GetJoyconType(InputType type)
    {
        Joycon joycon = m_joycon[0];
        foreach (var joyconValue in JoyconMap)
        {
            switch (type)
            {
                case InputType.KeyDown:
                     if (joycon.GetButtonDown(joyconValue.Value))
                         return joyconValue.Key;
                    break;
                case InputType.KeyStay:
                    if (joycon.GetButton(joyconValue.Value))
                        return joyconValue.Key;
                    break;
                case InputType.KeyUp:
                    if (joycon.GetButtonUp(joyconValue.Value))
                        return joyconValue.Key;
                    break;
            }
        }
        return ActionType.None;
    }

    private static ActionType GetKeyType(InputType type)
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return ActionType.None;
        }

        foreach (var keyValue in KeyBoardMap)
        {
            switch (type)
            {
                case InputType.KeyDown:
                    if (keyboard[keyValue.Value].wasPressedThisFrame)
                        return keyValue.Key;
                    break;
                case InputType.KeyStay:
                    if (keyboard[keyValue.Value].isPressed)
                        return keyValue.Key;
                    break;
                case InputType.KeyUp:
                    if (keyboard[keyValue.Value].wasReleasedThisFrame)
                        return keyValue.Key;
                    break;
            }
        }
        return ActionType.None;
    }
}

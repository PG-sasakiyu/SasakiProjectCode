using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// デフォルトのメニュー入力処理
/// ControllerManagerとキーボード入力を統合
/// 
/// NOTE: 呼び出し側は、このクラスを継承するか、
/// IMenuInputProviderを実装した別のクラスを作成してください
/// 
/// 【引継ぎ用説明】
/// メニュー画面での入力（移動・決定・キャンセル・終了）を処理します。
/// Joy-Conとキーボード両対応で、入力の重複を避けるため
/// INPUT_COOLDOWN（0.2秒）のクールダウンを設定しています。
/// 
/// 【入力対応】
/// - 移動: Joy-Conスティック / 矢印キー / WASDキー
/// - 決定: Joy-ConSelectボタン / SpaceキーまたはEnterキー
/// - キャンセル: Joy-ConCancelボタン / Escapeキー
/// - 終了: Joy-ConQuitボタン / Altキー + F4
/// 
/// 【重要】
/// 各メソッドでINPUT_COOLDOWNをチェックしており、
/// 同じ入力が連続で反応しないようになっています。
/// </summary>
public class DefaultMenuInputProvider : IMenuInputProvider
{
    private ControllerManager m_controllerManager;
    private float m_stickThreshold;
    
    // �A�����͖h�~�p�̃N�[���_�E���^�C�}�[
    private float m_lastMovementTime = 0f;
    private float m_lastDecisionTime = 0f;
    private float m_lastCancelTime = 0f;
    private float m_lastQuitTime = 0f;
    private const float INPUT_COOLDOWN = 0.2f; // 0.2�b�̃N�[���_�E��
    
    // �X�e�B�b�N���͂̑O�t���[���l
    private Vector2 m_previousStickInput = Vector2.zero;

    public DefaultMenuInputProvider(ControllerManager controllerManager, float stickThreshold)
    {
        m_controllerManager = controllerManager;
        m_stickThreshold = stickThreshold;
    }

    public Vector2 GetMovementInput()
    {
        // �N�[���_�E�����͓��͂�󂯕t���Ȃ�
        if (Time.time - m_lastMovementTime < INPUT_COOLDOWN)
        {
            return Vector2.zero;
        }

        // Joy-Con������ꍇ�̂݃X�e�B�b�N���͂�g�p
        if (JoyconManager.Instance != null && JoyconManager.Instance.j.Count > 0)
        {
            Vector2 joyconInput = m_controllerManager.GetJoyconStickValue();
            
            // 臒l�𒴂��Ă��āA���O�t���[����臒l�ȉ��̏ꍇ�̂ݓ��͂Ƃ��Ĉ���
            if (joyconInput.magnitude > m_stickThreshold && m_previousStickInput.magnitude <= m_stickThreshold)
            {
                m_previousStickInput = joyconInput;
                m_lastMovementTime = Time.time;
                return joyconInput.normalized; // ���K�����ĕ����݂̂�Ԃ�
            }
            
            m_previousStickInput = joyconInput;
        }

        // �L�[�{�[�h���́i���L�[�j
        Vector2 keyboardInput = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame) keyboardInput.y = 1;
            if (Keyboard.current.downArrowKey.wasPressedThisFrame) keyboardInput.y = -1;
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame) keyboardInput.x = -1;
            if (Keyboard.current.rightArrowKey.wasPressedThisFrame) keyboardInput.x = 1;
            
            // WASD�L�[��Ή�
            if (Keyboard.current.wKey.wasPressedThisFrame) keyboardInput.y = 1;
            if (Keyboard.current.sKey.wasPressedThisFrame) keyboardInput.y = -1;
            if (Keyboard.current.aKey.wasPressedThisFrame) keyboardInput.x = -1;
            if (Keyboard.current.dKey.wasPressedThisFrame) keyboardInput.x = 1;
        }

        if (keyboardInput.magnitude > 0)
        {
            m_lastMovementTime = Time.time;
        }

        return keyboardInput;
    }

    public bool IsDecisionPressed()
    {
        // �N�[���_�E�����͓��͂�󂯕t���Ȃ�
        if (Time.time - m_lastDecisionTime < INPUT_COOLDOWN)
        {
            return false;
        }

        // Joy-Con������ꍇ
        if (JoyconManager.Instance != null && JoyconManager.Instance.j.Count > 0)
        {
            if (m_controllerManager.GetJoyconButton(ControllerManager.ActionType.Select, ControllerManager.InputType.KeyUp))
            {
                m_lastDecisionTime = Time.time;
                return true;
            }
        }
        
        // �L�[�{�[�h: Space�܂���Enter
        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame || 
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                m_lastDecisionTime = Time.time;
                return true;
            }
        }
        
        return false;
    }

    public bool IsCancelPressed()
    {
        // �N�[���_�E�����͓��͂�󂯕t���Ȃ�
        if (Time.time - m_lastCancelTime < INPUT_COOLDOWN)
        {
            return false;
        }

        // Joy-Con������ꍇ�iIsGetJoyconButtonDown�ɕύX���ĉ������u�Ԃ̂݌��m�j
        if (JoyconManager.Instance != null && JoyconManager.Instance.j.Count > 0)
        {
            //if (m_controllerManager.IsGetJoyconButtonDown(Joycon.Button.DPAD_DOWN))
            //{
            //    m_lastCancelTime = Time.time;
            //    return true;
            //}
        }
        
        // �L�[�{�[�h: Escape�܂��̓o�b�N�X�y�[�X
        if (Keyboard.current != null)
        {
            if (Keyboard.current.backspaceKey.wasPressedThisFrame)
            {
                m_lastCancelTime = Time.time;
                return true;
            }
        }
        
        return false;
    }

   public bool IsQuitPressed()
    {
        // �N�[���_�E�����͓��͂�󂯕t���Ȃ�
        if (Time.time - m_lastQuitTime < INPUT_COOLDOWN)
        {
            return false;
        }

        // Joy-Con������ꍇ
        if (JoyconManager.Instance != null && JoyconManager.Instance.j.Count > 0)
        {
            if (m_controllerManager.GetJoyconButton(ControllerManager.ActionType.MenuPlus, ControllerManager.InputType.KeyUp) ||
                m_controllerManager.GetJoyconButton(ControllerManager.ActionType.MenuMinus, ControllerManager.InputType.KeyUp))
            {
                m_lastQuitTime = Time.time;
                return true;
            }
        }
        
        // �L�[�{�[�h: Q�L�[
        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                m_lastQuitTime = Time.time;
                return true;
            }
        }
        
        return false;
    }
}

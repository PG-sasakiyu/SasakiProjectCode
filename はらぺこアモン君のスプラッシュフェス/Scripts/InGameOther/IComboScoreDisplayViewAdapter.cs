using System.Collections;

/// <summary>
/// ComboScoreDisplayAnimationController が使用するViewのインターフェース
/// Sprite版とAnimator版の両方に対応するためのアダプター
/// </summary>
internal interface IComboScoreDisplayViewAdapter
{
    bool HasComboDisplay { get; }
    bool HasScoreDisplay { get; }
    bool HasRateDisplay { get; }
    bool IsComboBlinking { get; }

    void ApplyComboUIData(ComboUIObjectData comboUIData);
    void ResetComboRotation();
    void ClearCombo();
    void ClearRate();
    void SetComboActive(bool isActive);
    void SetRateActive(bool isActive);
    void SetComboNumber(int combo, bool playAnimation);
    void SetRateNumber(int rate, bool playAnimation);
    void SetScoreNumber(int score, bool playAnimation);
    bool TryShowScoreDisplay(int score);
    void HideScoreDisplay();
    bool TryGetComboDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine);
    bool TryGetComboIconRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine);
    bool TryGetScoreDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine);
    void StartComboBlink(int combo, int rate);
    void StopComboBlink();
}

/// <summary>
/// ComboScoreDisplayView のアダプター（暗黙的にインターフェースを実装）
/// </summary>
internal static class ComboScoreDisplayViewExtensions
{
    public static IComboScoreDisplayViewAdapter AsAdapter(this ComboScoreDisplayView view)
    {
        return new SpriteViewAdapter(view);
    }

    private class SpriteViewAdapter : IComboScoreDisplayViewAdapter
    {
        private readonly ComboScoreDisplayView m_view;

        public SpriteViewAdapter(ComboScoreDisplayView view)
        {
            m_view = view;
        }

        public bool HasComboDisplay => m_view.HasComboDisplay;
        public bool HasScoreDisplay => m_view.HasScoreDisplay;
        public bool HasRateDisplay => m_view.HasRateDisplay;
        public bool IsComboBlinking => m_view.IsComboBlinking;

        public void ApplyComboUIData(ComboUIObjectData comboUIData) => m_view.ApplyComboUIData(comboUIData);
        public void ResetComboRotation() => m_view.ResetComboRotation();
        public void ClearCombo() => m_view.ClearCombo();
        public void ClearRate() => m_view.ClearRate();
        public void SetComboActive(bool isActive) => m_view.SetComboActive(isActive);
        public void SetRateActive(bool isActive) => m_view.SetRateActive(isActive);
        public void SetComboNumber(int combo, bool playAnimation) => m_view.SetComboNumber(combo, playAnimation);
        public void SetRateNumber(int rate, bool playAnimation) => m_view.SetRateNumber(rate, playAnimation);
        public void SetScoreNumber(int score, bool playAnimation) => m_view.SetScoreNumber(score, playAnimation);
        public bool TryShowScoreDisplay(int score) => m_view.TryShowScoreDisplay(score);
        public void HideScoreDisplay() => m_view.HideScoreDisplay();
        public bool TryGetComboDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine) 
            => m_view.TryGetComboDigitRotation(fromAngle, toAngle, duration, out routine);
        public bool TryGetComboIconRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine) 
            => m_view.TryGetComboIconRotation(fromAngle, toAngle, duration, out routine);
        public bool TryGetScoreDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine) 
            => m_view.TryGetScoreDigitRotation(fromAngle, toAngle, duration, out routine);
        public void StartComboBlink(int combo, int rate) => m_view.StartComboBlink(combo, rate);
        public void StopComboBlink() => m_view.StopComboBlink();
    }
}

/// <summary>
/// AnimatedComboScoreDisplayView 用のアダプター
/// </summary>
internal class ComboScoreDisplayViewAdapter : IComboScoreDisplayViewAdapter
{
    private readonly AnimatedComboScoreDisplayView m_view;

    public ComboScoreDisplayViewAdapter(AnimatedComboScoreDisplayView view)
    {
        m_view = view;
    }

    public bool HasComboDisplay => m_view.HasComboDisplay;
    public bool HasScoreDisplay => m_view.HasScoreDisplay;
    public bool HasRateDisplay => m_view.HasRateDisplay;
    public bool IsComboBlinking => m_view.IsComboBlinking;

    public void ApplyComboUIData(ComboUIObjectData comboUIData) => m_view.ApplyComboUIData(comboUIData);
    public void ResetComboRotation() => m_view.ResetComboRotation();
    public void ClearCombo() => m_view.ClearCombo();
    public void ClearRate() => m_view.ClearRate();
    public void SetComboActive(bool isActive) => m_view.SetComboActive(isActive);
    public void SetRateActive(bool isActive) => m_view.SetRateActive(isActive);
    public void SetComboNumber(int combo, bool playAnimation) => m_view.SetComboNumber(combo, playAnimation);
    public void SetRateNumber(int rate, bool playAnimation) => m_view.SetRateNumber(rate, playAnimation);
    public void SetScoreNumber(int score, bool playAnimation) => m_view.SetScoreNumber(score, playAnimation);
    public bool TryShowScoreDisplay(int score) => m_view.TryShowScoreDisplay(score);
    public void HideScoreDisplay() => m_view.HideScoreDisplay();
    public bool TryGetComboDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine) 
        => m_view.TryGetComboDigitRotation(fromAngle, toAngle, duration, out routine);
    public bool TryGetComboIconRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine) 
        => m_view.TryGetComboIconRotation(fromAngle, toAngle, duration, out routine);
    public bool TryGetScoreDigitRotation(float fromAngle, float toAngle, float duration, out IEnumerator routine) 
        => m_view.TryGetScoreDigitRotation(fromAngle, toAngle, duration, out routine);
    public void StartComboBlink(int combo, int rate) => m_view.StartComboBlink(combo, rate);
    public void StopComboBlink() => m_view.StopComboBlink();
}

/// <summary>
/// AnimatedComboScoreDisplayView のアダプター拡張メソッド
/// </summary>
internal static class AnimatedComboScoreDisplayViewExtensions
{
    public static IComboScoreDisplayViewAdapter AsAdapter(this AnimatedComboScoreDisplayView view)
    {
        return new ComboScoreDisplayViewAdapter(view);
    }
}

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    [SerializeField] private Image fadeImage; // フェード用のImageコンポーネント

    /// <summary>
    /// フェードイン（透明→不透明）
    /// </summary>
    /// <param name="fadeDuration">フェードの継続時間</param>
    public IEnumerator FadeIn(float fadeDuration)
    {
        float t = fadeDuration;
        while (t > 0f)
        {
            t -= Time.deltaTime;
            float alpha = t / fadeDuration;
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(0f); // 完全に透明
    }

    /// <summary>
    /// フェードアウト（不透明→透明）
    /// </summary>
    /// <param name="fadeDuration">フェードの継続時間</param>
    public IEnumerator FadeOut(float fadeDuration)
    {
        yield return new WaitForSeconds(1.0f);
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = t / fadeDuration;
            SetAlpha(alpha);
            yield return null;
        }
        SetAlpha(1f); // 完全に不透明
    }

    /// <summary>
    /// フェード画像のアルファ値を設定
    /// </summary>
    /// <param name="alpha">アルファ値（0:透明、1:不透明）</param>
    private void SetAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
}

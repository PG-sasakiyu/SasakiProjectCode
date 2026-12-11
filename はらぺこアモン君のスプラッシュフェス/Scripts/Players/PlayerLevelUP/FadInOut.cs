using System.Collections;
using UnityEngine;
/// <summary>
/// フェードイン、アウトを管理するクラス
/// </summary>

public class FadeInOut : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float alpha = 0f;

    [SerializeField] private float fadeSpeed = 0f;
    [SerializeField] private Renderer m_renderer;

    private MaterialPropertyBlock m_mbp;
    private Coroutine m_fadeCoroutine;

    private static readonly int TransparencyID =
        Shader.PropertyToID("_Tweak_transparency");

    private void Awake()
    {
        if (m_renderer == null)
            m_renderer = GetComponent<Renderer>();

        m_mbp = new MaterialPropertyBlock();
        ApplyAlpha();
    }
    public void FadeIN()
    {
        Debug.Log("あ");
        StartFade(1f);
    }

    public void FadeOUT()
    {
        StartFade(0f);
    }
    private void StartFade(float target)
    {
        if (m_fadeCoroutine != null)
            StopCoroutine(m_fadeCoroutine);

        m_fadeCoroutine = StartCoroutine(FadeRoutine(target));
    }

    private IEnumerator FadeRoutine(float target)
    {
        while (!Mathf.Approximately(alpha, target))
        {
            alpha = Mathf.MoveTowards(
                alpha,
                target,
                fadeSpeed * Time.deltaTime
            );

            ApplyAlpha();
            yield return null;
        }

        m_fadeCoroutine = null;
    }

    private void ApplyAlpha()
    {
        if (m_renderer == null) return;

        m_renderer.GetPropertyBlock(m_mbp);
        m_mbp.SetFloat(TransparencyID, alpha);
        m_renderer.SetPropertyBlock(m_mbp);
    }
}

using UnityEngine;
using System;

/// <summary>
/// 汎用的な連番スプライトアニメーション再生クラス（SpriteRenderer版）
/// 任意のSprite配列を受け取って順次再生
/// </summary>
public class SpriteAnimator : MonoBehaviour
{
    public enum AnimationEndBehavior
    {
        KeepLastFrame,      // 最後のフレームを維持
        ReturnToFirst,      // 最初のフレームに戻る
        ClearSprite,        // スプライトをクリア
        HideObject          // オブジェクトを非表示
    }

    [SerializeField]
    private SpriteRenderer m_targetRenderer;
    
    [SerializeField]
    private float m_frameRate = 12f;
    
    [SerializeField]
    private bool m_loop = false;
    
    [SerializeField]
    [Tooltip("ワンショット再生終了時の動作")]
    private AnimationEndBehavior m_endBehavior = AnimationEndBehavior.KeepLastFrame;
    
    private Sprite[] m_currentSprites;
    private int m_currentFrame = 0;
    private float m_timer = 0f;
    private bool m_isPlaying = false;
    private Sprite m_originalSprite;

    public event Action OnAnimationComplete;

    public bool IsPlaying => m_isPlaying;
    public float FrameRate { get => m_frameRate; set => m_frameRate = value; }
    public bool Loop { get => m_loop; set => m_loop = value; }
    public AnimationEndBehavior EndBehavior { get => m_endBehavior; set => m_endBehavior = value; }

    private void Awake()
    {
        if (m_targetRenderer == null)
        {
            m_targetRenderer = GetComponent<SpriteRenderer>();
        }
        
        if (m_targetRenderer != null)
        {
            m_originalSprite = m_targetRenderer.sprite;
        }
    }

    private void Update()
    {
        if (!m_isPlaying || m_currentSprites == null || m_currentSprites.Length == 0)
        {
            return;
        }

        m_timer += Time.deltaTime;
        float frameInterval = 1f / m_frameRate;

        while (m_timer >= frameInterval)
        {
            m_timer -= frameInterval;
            
            if (m_currentFrame < m_currentSprites.Length)
            {
                if (m_targetRenderer != null)
                {
                    m_targetRenderer.sprite = m_currentSprites[m_currentFrame];
                }
                m_currentFrame++;
            }
            else
            {
                if (m_loop)
                {
                    m_currentFrame = 0;
                }
                else
                {
                    CompleteAnimation();
                    break;
                }
            }
        }
    }

    /// <summary>
    /// アニメーションを再生
    /// </summary>
    public void Play(Sprite[] sprites, bool loop = false)
    {
        if (sprites == null || sprites.Length == 0)
        {
            Stop();
            return;
        }

        m_currentSprites = sprites;
        m_loop = loop;
        m_currentFrame = 0;
        m_timer = 0f;
        m_isPlaying = true;
    }

    /// <summary>
    /// アニメーション完了時の処理
    /// </summary>
    private void CompleteAnimation()
    {
        m_isPlaying = false;
        
        switch (m_endBehavior)
        {
            case AnimationEndBehavior.KeepLastFrame:
                // 何もしない（最後のフレームを維持）
                break;
                
            case AnimationEndBehavior.ReturnToFirst:
                if (m_targetRenderer != null && m_currentSprites != null && m_currentSprites.Length > 0)
                {
                    m_targetRenderer.sprite = m_currentSprites[0];
                }
                break;
                
            case AnimationEndBehavior.ClearSprite:
                if (m_targetRenderer != null)
                {
                    m_targetRenderer.sprite = m_originalSprite;
                }
                break;
                
            case AnimationEndBehavior.HideObject:
                gameObject.SetActive(false);
                break;
        }
        
        OnAnimationComplete?.Invoke();
    }

    /// <summary>
    /// アニメーションを停止
    /// </summary>
    public void Stop()
    {
        m_isPlaying = false;
        m_currentFrame = 0;
        m_timer = 0f;
    }

    /// <summary>
    /// アニメーションを一時停止
    /// </summary>
    public void Pause()
    {
        m_isPlaying = false;
    }

    /// <summary>
    /// アニメーションを再開
    /// </summary>
    public void Resume()
    {
        if (m_currentSprites != null && m_currentSprites.Length > 0)
        {
            m_isPlaying = true;
        }
    }

    /// <summary>
    /// 特定のフレームを表示
    /// </summary>
    public void SetFrame(int frameIndex)
    {
        if (m_currentSprites != null && frameIndex >= 0 && frameIndex < m_currentSprites.Length)
        {
            m_currentFrame = frameIndex;
            if (m_targetRenderer != null)
            {
                m_targetRenderer.sprite = m_currentSprites[frameIndex];
            }
        }
    }

    /// <summary>
    /// 元のスプライトに戻す
    /// </summary>
    public void RestoreOriginalSprite()
    {
        if (m_targetRenderer != null && m_originalSprite != null)
        {
            m_targetRenderer.sprite = m_originalSprite;
        }
    }
}

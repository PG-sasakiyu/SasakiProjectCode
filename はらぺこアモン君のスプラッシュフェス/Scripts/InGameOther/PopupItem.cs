using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// ポップアップアイテムの制御クラス
/// スプライトまたはテキストをアニメーション付きで表示し、
/// ワールド座標またはスクリーン座標で管理する
/// </summary>
public class PopupItem : MonoBehaviour
{
    public enum PopupType
    {
        Image,
        Text
    }

    [SerializeField]
    private GameObject m_imageChild;
    [SerializeField]
    private GameObject m_textChild;

    private PopupType m_type;
    private Image m_image;
    private TextMeshProUGUI m_text;
    private RectTransform m_rectTransform;
    private RectTransform m_imageRectTransform;
    private RectTransform m_textRectTransform;
    private Coroutine m_animationCoroutine;
    private Camera m_camera;
    
    /// <summary>連番アニメーション用のコルーチン</summary>
    private Coroutine m_spriteAnimationCoroutine;
    
    /// <summary>ワールド座標に固定されているか</summary>
    private Vector3 m_fixedWorldPosition;
    private bool m_useFixedWorldPosition = false;

    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();
        m_camera = Camera.main;
        
        // 画像コンポーネントの取得
        if (m_imageChild != null)
        {
            m_image = m_imageChild.GetComponent<Image>();
            m_imageRectTransform = m_imageChild.GetComponent<RectTransform>();
        }
        else
        {
            m_image = GetComponentInChildren<Image>(true);
            if (m_image != null)
            {
                m_imageChild = m_image.gameObject;
                m_imageRectTransform = m_image.GetComponent<RectTransform>();
            }
        }
        
        // テキストコンポーネントの取得
        if (m_textChild != null)
        {
            m_text = m_textChild.GetComponent<TextMeshProUGUI>();
            m_textRectTransform = m_textChild.GetComponent<RectTransform>();
        }
        else
        {
            m_text = GetComponentInChildren<TextMeshProUGUI>(true);
            if (m_text != null)
            {
                m_textChild = m_text.gameObject;
                m_textRectTransform = m_text.GetComponent<RectTransform>();
            }
        }
    }

    /// <summary>
    /// ワールド座標を固定位置として設定
    /// </summary>
    /// <param name="worldPosition">固定するワールド座標</param>
    public void SetFixedWorldPosition(Vector3 worldPosition)
    {
        m_fixedWorldPosition = worldPosition;
        m_useFixedWorldPosition = true;
    }

    /// <summary>
    /// 画像アニメーションを開始
    /// </summary>
    /// <param name="sprite">表示するスプライト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="screenPosition">スクリーン座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示持続時間</param>
    public void StartImageAnimation(
        Sprite sprite,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_image == null)
        {
            return;
        }

        m_type = PopupType.Image;

        // テキストは非表示、画像は表示
        if (m_textChild != null) m_textChild.SetActive(false);
        if (m_imageChild != null) m_imageChild.SetActive(true);

        // 前のアニメーションがあれば停止
        if (m_animationCoroutine != null)
        {
            StopCoroutine(m_animationCoroutine);
        }

        m_image.sprite = sprite;
        if (m_imageRectTransform != null)
        {
            m_imageRectTransform.sizeDelta = size;
        }

        m_animationCoroutine = StartCoroutine(AnimateCoroutine(
            screenPosition,
            startPointOffset,
            endPointOffset,
            moveSpeed,
            stayDuration));
    }

    /// <summary>
    /// テキストアニメーションを開始
    /// </summary>
    /// <param name="text">表示するテキスト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="screenPosition">スクリーン座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    public void StartTextAnimation(
        string text,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_text == null)
        {
            return;
        }

        m_type = PopupType.Text;

        // 画像は非表示、テキストは表示
        if (m_imageChild != null) m_imageChild.SetActive(false);
        if (m_textChild != null) m_textChild.SetActive(true);

        // 前のアニメーションがあれば停止
        if (m_animationCoroutine != null)
        {
            StopCoroutine(m_animationCoroutine);
        }

        m_text.text = text;
        if (m_textRectTransform != null)
        {
            m_textRectTransform.sizeDelta = size;
        }

        m_animationCoroutine = StartCoroutine(AnimateCoroutine(
            screenPosition,
            startPointOffset,
            endPointOffset,
            moveSpeed,
            stayDuration));
    }

    /// <summary>
    /// ポップアップアニメーション処理
    /// 移動フェーズ → 停止フェーズ → 破棄
    /// </summary>
    private IEnumerator AnimateCoroutine(
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        float totalDistance = Vector2.Distance(startPointOffset, endPointOffset);
        float traveledDistance = 0f;

        // 移動フェーズ
        while (traveledDistance < totalDistance)
        {
            // ワールド座標固定モード: 毎フレームワールド座標をスクリーン座標に変換
            if (m_useFixedWorldPosition && m_camera != null)
            {
                screenPosition = m_camera.WorldToScreenPoint(m_fixedWorldPosition);
            }
            
            float step = moveSpeed * Time.deltaTime;
            traveledDistance += step;
            float t = Mathf.Clamp01(traveledDistance / totalDistance);

            Vector2 currentOffset = Vector2.Lerp(startPointOffset, endPointOffset, t);
            m_rectTransform.position = screenPosition + currentOffset;

            yield return null;
        }

        // 停止フェーズ
        float stayTimer = 0f;
        while (stayTimer < stayDuration)
        {
            if (m_useFixedWorldPosition && m_camera != null)
            {
                screenPosition = m_camera.WorldToScreenPoint(m_fixedWorldPosition);
            }
            m_rectTransform.position = screenPosition + endPointOffset;
            
            stayTimer += Time.deltaTime;
            yield return null;
        }

        // ポップアップを破棄
        Destroy(gameObject);
    }

    /// <summary>
    /// 連番スプライトアニメーションを開始
    /// </summary>
    /// <param name="sprites">アニメーション用のスプライト配列</param>
    /// <param name="frameRate">フレームレート（FPS）</param>
    /// <param name="loop">ループするか</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="screenPosition">スクリーン座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示持続時間</param>
    public void StartSpriteSequenceAnimation(
        Sprite[] sprites,
        float frameRate,
        bool loop,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_image == null || sprites == null || sprites.Length == 0)
        {
            return;
        }

        m_type = PopupType.Image;

        // テキストは非表示、画像は表示
        if (m_textChild != null) m_textChild.SetActive(false);
        if (m_imageChild != null) m_imageChild.SetActive(true);

        // 前のアニメーションがあれば停止
        if (m_animationCoroutine != null)
        {
            StopCoroutine(m_animationCoroutine);
        }
        if (m_spriteAnimationCoroutine != null)
        {
            StopCoroutine(m_spriteAnimationCoroutine);
        }

        // 初期スプライトを設定
        m_image.sprite = sprites[0];
        if (m_imageRectTransform != null)
        {
            m_imageRectTransform.sizeDelta = size;
        }

        // 連番アニメーション開始
        m_spriteAnimationCoroutine = StartCoroutine(SpriteSequenceCoroutine(sprites, frameRate, loop));

        // 移動アニメーション開始
        m_animationCoroutine = StartCoroutine(AnimateCoroutine(
            screenPosition,
            startPointOffset,
            endPointOffset,
            moveSpeed,
            stayDuration));
    }

    /// <summary>
    /// 連番スプライトアニメーションコルーチン
    /// </summary>
    private IEnumerator SpriteSequenceCoroutine(Sprite[] sprites, float frameRate, bool loop)
    {
        if (sprites == null || sprites.Length == 0 || frameRate <= 0)
        {
            yield break;
        }

        float frameTime = 1f / frameRate;
        int currentFrame = 0;

        do
        {
            for (currentFrame = 0; currentFrame < sprites.Length; currentFrame++)
            {
                if (m_image != null && sprites[currentFrame] != null)
                {
                    m_image.sprite = sprites[currentFrame];
                }
                yield return new WaitForSeconds(frameTime);
            }
        }
        while (loop);
    }
}

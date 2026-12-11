using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ShowPictureOnPlayer : MonoBehaviour
{
    private PlayerState m_playerState;
    [SerializeField]
    private GameObject m_imageObject;
    [SerializeField]
    private Image m_UIImage;
    [SerializeField]
    private RectTransform m_imageRectTransform;
    [SerializeField]
    private Vector2 m_startPointOffset = new Vector2(0, 50);
    [SerializeField]
    private Vector2 m_endPointOffset = new Vector2(0, 100);
    [SerializeField]
    private float imageMoveSpeed = 50.0f;
    [SerializeField]
    private float m_stayDuration = 1.0f;

    private Camera m_mainCamera;

    /// <summary>
    /// 初期化処理
    /// ShowLevelUpなどから呼び出される
    /// </summary>
    public void Initialize()
    {

        m_playerState = FindFirstObjectByType<PlayerState>();
        if (m_playerState == null)
        {
            Debug.LogError("PlayerState component not found in the scene.");
            return;
        }

        m_mainCamera = Camera.main;

        if (m_UIImage != null && m_imageRectTransform == null)
        {
            m_imageRectTransform = m_UIImage.GetComponent<RectTransform>();
        }
    }

    /// <summary>
    /// スプライト画像を表示してアニメーション開始
    /// </summary>
    /// <param name="sprite">表示するスプライト</param>
    /// <param name="size">画像のサイズ</param>
    public void ShowImage(Sprite sprite,Vector2 size)
    {

        if ( m_imageRectTransform == null || m_mainCamera == null)
        {
            return;
        }
        m_imageObject.SetActive(true);
        m_UIImage.sprite = sprite;
        m_imageRectTransform.sizeDelta = size;

        // プレイヤーのワールド座標をスクリーン座標に変換
        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(m_playerState.SelfPosition());

        // 画像の移動アニメーションを開始
        StartCoroutine(AnimateImage(screenPosition));
    }

    /// <summary>
    /// 画像をスライドアップするアニメーション
    /// </summary>
    /// <param name="screenPosition">スクリーン座標での基準位置</param>
    private IEnumerator AnimateImage(Vector3 screenPosition)
    {
        // 開始位置と終了位置を計算
        Vector2 startPosition = (Vector2)screenPosition + m_startPointOffset;
        Vector2 endPosition = (Vector2)screenPosition + m_endPointOffset;

        // 初期位置を設定
        m_imageRectTransform.position = startPosition;

        // 移動距離を計算
        float totalDistance = Vector2.Distance(startPosition, endPosition);
        float traveledDistance = 0f;

        // 画像を移動
        while (traveledDistance < totalDistance)
        {
            float step = imageMoveSpeed * Time.deltaTime;
            traveledDistance += step;
            float t = Mathf.Clamp01(traveledDistance / totalDistance);

            // 線形補間で位置を更新
            m_imageRectTransform.position = Vector2.Lerp(startPosition, endPosition, t);

            yield return null;
        }

        // 最終位置を設定
        m_imageRectTransform.position = endPosition;

        // 終点で一定時間待機
        yield return new WaitForSeconds(m_stayDuration);

        // 画像を非表示
        m_imageObject.SetActive(false);
    }
}

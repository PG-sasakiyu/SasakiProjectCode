using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ポップアップUIを表示・管理するクラス
/// ワールド座標またはスクリーン座標からポップアップを表示し、
/// アニメーション付きで画像またはテキストを画面に表示する
/// </summary>
public class PopupView : MonoBehaviour
{
    [SerializeField]
    private GameObject m_popupItemPrefab;
    [SerializeField]
    private Transform m_canvasTransform;

    private Camera m_mainCamera;

    /// <summary>
    /// 初期化処理
    /// メインカメラとCanvasを取得
    /// </summary>
    public void Initialize()
    {
        m_mainCamera = Camera.main;

        if (m_canvasTransform == null)
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas != null)
            {
                m_canvasTransform = canvas.transform;
            }
        }
    }

    /// <summary>
    /// ワールド座標にスプライトを表示
    /// </summary>
    /// <param name="sprite">表示するスプライト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="worldPosition">ワールド座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    public void ShowPopup(
        Sprite sprite,
        Vector2 size,
        Vector3 worldPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_mainCamera == null || m_popupItemPrefab == null)
        {
            return;
        }

        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(worldPosition);

        CreateImagePopupItem(sprite, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
    }

    /// <summary>
    /// ワールド座標にスプライトを表示し、PopupItemオブジェクトを返す
    /// </summary>
    /// <param name="sprite">表示するスプライト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="worldPosition">ワールド座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    /// <returns>生成されたPopupItem</returns>
    public PopupItem ShowPopupWithItem(
        Sprite sprite,
        Vector2 size,
        Vector3 worldPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_mainCamera == null || m_popupItemPrefab == null)
        {
            return null;
        }

        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(worldPosition);

        return CreateImagePopupItemAndReturn(sprite, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
    }

    /// <summary>
    /// スクリーン座標にスプライトを表示
    /// </summary>
    /// <param name="sprite">表示するスプライト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="screenPosition">スクリーン座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    public void ShowPopupAtScreenPosition(
        Sprite sprite,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_popupItemPrefab == null)
        {
            return;
        }

        CreateImagePopupItem(sprite, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
    }

    /// <summary>
    /// ワールド座標にテキストを表示
    /// </summary>
    /// <param name="text">表示するテキスト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="worldPosition">ワールド座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    public void ShowTextPopup(
        string text,
        Vector2 size,
        Vector3 worldPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_mainCamera == null || m_popupItemPrefab == null)
        {
            return;
        }

        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(worldPosition);

        CreateTextPopupItem(text, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
    }

    /// <summary>
    /// スクリーン座標にテキストを表示
    /// </summary>
    /// <param name="text">表示するテキスト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="screenPosition">スクリーン座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    public void ShowTextPopupAtScreenPosition(
        string text,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_popupItemPrefab == null)
        {
            return;
        }

        CreateTextPopupItem(text, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
    }

    /// <summary>
    /// ワールド座標に固定されたスプライトを表示
    /// ワールド座標が動いても、ポップアップはその位置に追従する
    /// </summary>
    /// <param name="sprite">表示するスプライト</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="worldPosition">ワールド座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示継続時間</param>
    /// <returns>生成されたPopupItem</returns>
    public PopupItem ShowPopupWithFixedWorldPosition(
        Sprite sprite,
        Vector2 size,
        Vector3 worldPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_mainCamera == null || m_popupItemPrefab == null)
        {
            return null;
        }

        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(worldPosition);

        if (m_canvasTransform == null || sprite == null)
        {
            return null;
        }

        GameObject popupObject = Instantiate(m_popupItemPrefab, m_canvasTransform);
        PopupItem popupItem = popupObject.GetComponent<PopupItem>();

        if (popupItem != null)
        {
            popupItem.SetFixedWorldPosition(worldPosition);
            popupItem.StartImageAnimation(sprite, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
            return popupItem;
        }

        return null;
    }

    /// <summary>
    /// ワールド座標に固定された位置に連番スプライトアニメーションを表示
    /// </summary>
    /// <param name="sprites">アニメーション用のスプライト配列</param>
    /// <param name="frameRate">フレームレート（FPS）</param>
    /// <param name="loop">ループするか</param>
    /// <param name="size">ポップアップのサイズ</param>
    /// <param name="worldPosition">ワールド座標</param>
    /// <param name="startPointOffset">アニメーション開始時のオフセット</param>
    /// <param name="endPointOffset">アニメーション終了時のオフセット</param>
    /// <param name="moveSpeed">移動速度</param>
    /// <param name="stayDuration">表示持続時間</param>
    /// <returns>生成されたPopupItem</returns>
    public PopupItem ShowSpriteSequenceWithFixedWorldPosition(
        Sprite[] sprites,
        float frameRate,
        bool loop,
        Vector2 size,
        Vector3 worldPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_mainCamera == null || m_popupItemPrefab == null)
        {
            return null;
        }

        Vector3 screenPosition = m_mainCamera.WorldToScreenPoint(worldPosition);

        if (m_canvasTransform == null || sprites == null || sprites.Length == 0)
        {
            return null;
        }

        GameObject popupObject = Instantiate(m_popupItemPrefab, m_canvasTransform);
        PopupItem popupItem = popupObject.GetComponent<PopupItem>();

        if (popupItem != null)
        {
            popupItem.SetFixedWorldPosition(worldPosition);
            popupItem.StartSpriteSequenceAnimation(sprites, frameRate, loop, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
            return popupItem;
        }

        return null;
    }

    /// <summary>
    /// 画像ポップアップアイテムを作成
    /// </summary>
    private void CreateImagePopupItem(
        Sprite sprite,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_canvasTransform == null || sprite == null)
        {
            return;
        }

        GameObject popupObject = Instantiate(m_popupItemPrefab, m_canvasTransform);
        PopupItem popupItem = popupObject.GetComponent<PopupItem>();

        if (popupItem != null)
        {
            popupItem.StartImageAnimation(sprite, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
        }
    }

    /// <summary>
    /// 画像ポップアップアイテムを作成して返す
    /// </summary>
    private PopupItem CreateImagePopupItemAndReturn(
        Sprite sprite,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_canvasTransform == null || sprite == null)
        {
            return null;
        }

        GameObject popupObject = Instantiate(m_popupItemPrefab, m_canvasTransform);
        PopupItem popupItem = popupObject.GetComponent<PopupItem>();

        if (popupItem != null)
        {
            popupItem.StartImageAnimation(sprite, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
            return popupItem;
        }

        return null;
    }

    /// <summary>
    /// テキストポップアップアイテムを作成
    /// </summary>
    private void CreateTextPopupItem(
        string text,
        Vector2 size,
        Vector2 screenPosition,
        Vector2 startPointOffset,
        Vector2 endPointOffset,
        float moveSpeed,
        float stayDuration)
    {
        if (m_canvasTransform == null)
        {
            return;
        }

        GameObject popupObject = Instantiate(m_popupItemPrefab, m_canvasTransform);
        PopupItem popupItem = popupObject.GetComponent<PopupItem>();

        if (popupItem != null)
        {
            popupItem.StartTextAnimation(text, size, screenPosition, startPointOffset, endPointOffset, moveSpeed, stayDuration);
        }
    }
}

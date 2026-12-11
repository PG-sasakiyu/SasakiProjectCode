using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MissionCounter : MonoBehaviour
{
    [SerializeField]
    private Collider m_wall = null;

    [SerializeField]
    private SpawnWall m_spawnWall = null;

    /// <summary>
    /// 魚オブジェクト
    /// </summary>
    [SerializeField]
    private List<GameObject> m_fishObject = new List<GameObject>();

    /// <summary>
    /// 壁オブジェクト
    /// </summary>
    [SerializeField]
    private List<GameObject> m_wallObject = new List<GameObject>();

    /// <summary>
    /// 表示する壁オブジェクト
    /// </summary>
    [SerializeField]
    private List<GameObject> m_spawnWalls = new List<GameObject>();

    /// <summary>
    /// 数字を表示させたいImageコンポーネント魚用
    /// 配列の0が一の位、1が十の位…のように管理
    /// </summary>
    [SerializeField]
    private List<Image> m_fishScoreImage = new List<Image>();

    /// <summary>
    /// 数字を表示させたいImageコンポーネント壁用
    /// 配列の0が一の位、1が十の位…のように管理
    /// </summary>
    [SerializeField]
    private List<Image> m_wallScoreImage = new List<Image>();

    /// <summary>
    /// 数字のScpiteデータScriptableObject
    /// </summary>
    [SerializeField]
    private ScoreUIData m_numberUI = null;

    /// <summary>
    /// 魚の目標取得数
    /// </summary>
    [SerializeField]
    private int m_fishTargetNumber = 0;

    /// <summary>
    /// 壁の目標破壊数
    /// </summary>
    [SerializeField]
    private int m_wallTargetNumber = 0;

    /// <summary>
    /// 壁を表示する際に使うflag
    /// </summary>
    private bool m_wallActivated = false;

    // Fish用UI白バージョン
    [SerializeField] 
    private List<Image> m_fishWhiteUI = new List<Image>();
    
    // Fish用UI緑バージョン
    [SerializeField]
    private List<Image> m_fishGreenUI = new List<Image>();
    
    // Wall用UI白バージョン
    [SerializeField]
    private List<Image> m_wallWhiteUI = new List<Image>();
    
    // Wall用UI緑バージョン
    [SerializeField]
    private List<Image> m_wallGreenUI = new List<Image>();  

    private bool m_wallCleared = false;

    // 壁クリア後に表示するUI
    [SerializeField]
    private GameObject m_clearUI;

    // シーン切り替えトリガーになるオブジェクト
    [SerializeField]
    private GameObject m_sceneTriggerObject;

    // 右壁を隠しているオブジェクト
    [SerializeField]
    private GameObject m_rightWallCover;

    /// <summary>
    /// 魚の目標達成状態
    /// </summary>
    private bool m_fishCleared = false;

    private bool m_sceneChanging = false;

    // 右矢印UIを表示するためのフィールドを追加
    [SerializeField]
    private GameObject m_rightArrowUI;

    private void Start()
    {
        if (m_spawnWalls != null)
        {
            foreach (var wall in m_spawnWalls)
            {
                if (wall != null)
                {
                    wall.SetActive(false);
                }
            }
        }
        if (m_fishWhiteUI != null)
        {
            foreach (var img in m_fishWhiteUI)
            {
                if (img != null && img.gameObject != null)
                {
                    img.gameObject.SetActive(true);
                }
            }
        }
        if (m_fishGreenUI != null)
        {
            foreach (var img in m_fishGreenUI)
            {
                if (img != null && img.gameObject != null)
                {
                    img.gameObject.SetActive(false);
                }
            }
        }
        if (m_wallWhiteUI != null)
        {
            foreach (var img in m_wallWhiteUI)
            {
                if (img != null)
                    img.gameObject.SetActive(true);
            }
        }

        if (m_wallGreenUI != null)
        {
            foreach (var img in m_wallGreenUI)
            {
                if (img != null)
                    img.gameObject.SetActive(false);
            }
        }
        if (m_clearUI != null)
        {
            m_clearUI.SetActive(false);
        }
    }
    private IEnumerator FishClearSequence()
    {
        // ① 魚UIを緑に
        foreach (var img in m_fishWhiteUI)
            if (img) img.gameObject.SetActive(false);

        foreach (var img in m_fishGreenUI)
            if (img) img.gameObject.SetActive(true);

        // ② 0.7秒待つ
        yield return new WaitForSeconds(0.7f);

        // ③ 壁を生成
        foreach (var wall in m_spawnWalls)
            if (wall) wall.SetActive(true);
    }

    private IEnumerator WallClearSequence()
    {
        // ① UI切り替え
        foreach (var img in m_wallWhiteUI)
        {
            if (img)
            {
                img.gameObject.SetActive(false);
            }
        }
        foreach (var img in m_wallGreenUI)
        {
            if (img)
            {
                img.gameObject.SetActive(true);
            }
        }
        // ② 0.7秒待つ
        yield return new WaitForSeconds(0.7f);

        // ③ 矢印表示
        if (m_rightArrowUI)
        {
            m_rightArrowUI.SetActive(true);
        }
        // ④ 壁カバー解除
        if (m_rightWallCover)
        {
            m_rightWallCover.SetActive(false);
        }

    }
    private IEnumerator SceneChangeDelay()
    {
        yield return new WaitForSeconds(2f); // ← 好きな秒数に変更OK

        SceneManager.LoadScene("MainScene");
    }

    private void Update()
    {
        if (m_fishCleared && m_wallCleared && m_wall != null)
        {
            m_wall.isTrigger = true;
        }

        if (m_fishCleared)
        {
            m_spawnWall.ActiveWall();
        }


        int fishCount = IsObjectDestory(m_fishObject);
        SetNumberUI(fishCount, m_fishScoreImage);

        int wallCount = IsObjectDestory(m_wallObject);
        SetNumberUI(wallCount, m_wallScoreImage);

        // 魚クリア
        if (fishCount >= m_fishTargetNumber && !m_fishCleared)
        {
            StartCoroutine(FishClearSequence());
            m_fishCleared = true;
        }

        // 壁クリア
        if (wallCount >= m_wallTargetNumber && !m_wallCleared)
        {
            StartCoroutine(WallClearSequence());
            m_wallCleared = true;
        }

        ChangeScene();
    }
    private void ChangeScene()
    {
        if (m_fishCleared && m_wallCleared && !m_sceneChanging)
        {
            if (m_sceneTriggerObject == null && m_wall == null)
            {
                StartCoroutine(SceneChangeDelay());
                m_sceneChanging = true;
            }
        }
    }

    /// <summary>
    /// オブジェクトが存在しない数を数えています。
    /// </summary>
    /// <param name="gameObj">配列型のオブジェクト変数</param>
    /// <returns>存在しないオブジェクト数を返します</returns>
    private int IsObjectDestory(List<GameObject> gameObj)
    {
        int count = gameObj.Count;
        int total = 0;

        for (int i = 0; i < count; i++)
        {
            if (gameObj[i] == null)
            {
                total++;
            }
        }
        return total;
    }

    /// <summary>
    /// UIにNumberUIを適応させます
    /// </summary>
    /// <param name="number">適応させたい数字</param>
    /// <param name="images">更新をするImageコンポーネント</param>
    private void SetNumberUI(int number, List<Image> images)
    {
        //桁確認用
        int digit = images.Count;
        int[] monoNumber = new int[digit];

        //一桁ずつ分解しimageに適応
        for (int i = 0; i < digit; i++)
        {
            if (i == 0)
            {
                images[i].sprite = m_numberUI.SpritesInfo.ScoreSprite[number % 10];
            }
            else
            {
                images[i].sprite = m_numberUI.SpritesInfo.ScoreSprite[(number / (int)Mathf.Pow(10, i)) % 10];
            }
        }
    }
}
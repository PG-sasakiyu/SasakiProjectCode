using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShowTutorialImage : MonoBehaviour
{
    [SerializeField]
    private Image[] tutorialImages;

    [SerializeField]
    private MenuManager m_menuManager;

    [SerializeField]
    [Tooltip("チュートリアル画像を表示する対象のMenuData（階層順）")]
    private MenuData[] m_targetMenuData;

    private void Awake()
    {
        HideAllTutorials();
    }

    private void OnEnable()
    {
        m_menuManager.OnHierarchyChanged += OnHierarchyChanged;
    }

    private void OnDisable()
    {
        m_menuManager.OnHierarchyChanged -= OnHierarchyChanged;
    }

    private void OnHierarchyChanged(int depth, MenuData currentMenuData)
    {
        // depth=0（ルート）の場合は全て非表示
        if (depth == 0)
        {
            HideAllTutorials();
            return;
        }

        // 配列の範囲チェック
        int targetIndex = depth - 1;
        if (targetIndex < 0 || targetIndex >= m_targetMenuData.Length)
        {
            HideAllTutorials();
            return;
        }

        // 特定のMenuDataの時のみ該当する階層のチュートリアル画像を表示
        if (currentMenuData == m_targetMenuData[targetIndex])
        {
            ShowTutorial(targetIndex);
        }
        else
        {
            HideAllTutorials();
        }
    }

    private void ShowTutorial(int targetImageID)
    {
        // 範囲チェック
        if (targetImageID < 0 || targetImageID >= tutorialImages.Length)
        {
            return;
        }

        // 全て非表示にしてから、対象のみ表示
        HideAllTutorials();
        tutorialImages[targetImageID].gameObject.SetActive(true);
    }

    private void HideAllTutorials()
    {
        for (int i = 0; i < tutorialImages.Length; i++)
        {
            if (tutorialImages[i] != null)
            {
                tutorialImages[i].gameObject.SetActive(false);
            }
        }
    }
}

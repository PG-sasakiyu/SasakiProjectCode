//プレイヤーがゴールに到達した際にsceneを切り替える処理

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerGoal : MonoBehaviour
{
    public static event Action<string> GoalEvent;

    [SerializeField] private float timeToNextScene = 2.0f;
    [SerializeField] int playerCount = 2;
    [SerializeField] private GameObject goalUI;
    [SerializeField] private StageData stageData;
    private int playerGoalcount;

    bool isGoaled;
    bool isPlayerStopped;
    float timeAfterStop = 0f;
    SoundManager soundManager;

    private void Start()
    {
        isGoaled = false;
        isPlayerStopped = false;
        playerGoalcount = 0;
        timeAfterStop = 0f;
        goalUI.SetActive(false);
        //soundManager = FindAnyObjectByType<SoundManager>();

    }
    private void Update()
    {
        if (!isGoaled) return;
        goalUI.SetActive(true);
        timeAfterStop += Time.deltaTime;
        if (timeAfterStop >= timeToNextScene)
        {
            GoalEvent?.Invoke(stageData.NextSceneName);
            isGoaled = false; // これ以上Updateで処理しないようにする
        }
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerGoalcount++;
            Debug.Log("プレイヤーがゴールエリアに入りました！");
        }
        if (playerGoalcount >= playerCount)
        {
            //soundManager.OnPlay((int)SoundManager.Sound.SE_Goal);
            isGoaled = true;
        }

    }
    private void OnTriggerExit(Collider collision)
    {
        if(collision.CompareTag("Player"))
        {
            playerGoalcount--;
            Debug.Log("プレイヤーがゴールエリアから出ました！");
        }
    }
}

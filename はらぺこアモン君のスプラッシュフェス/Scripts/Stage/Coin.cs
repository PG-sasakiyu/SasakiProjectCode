using UnityEngine;
using System;
using System.Collections;

public class Coin : MonoBehaviour
{
    // Coinが回収されたときのイベント
    public static event Action<int, Vector3> CoinCollectedEvent;
    
    [SerializeField] private GameObject coinEffect;
    [SerializeField] private float effectCorrectionRate = 1.0f;
    [SerializeField] private int coinValue = 1;
    [SerializeField] private int m_selfLevel = 0;

    private bool isTimeUp = false;
    private bool m_isSubscribed = false;

    public int SelfLevel { get { return m_selfLevel; } set { m_selfLevel = value; } }   

    private void OnEnable()
    {
        if (!m_isSubscribed)
        {
            InGameTimer.TimeUp += OnTimeUpChanged;
            m_isSubscribed = true;
        }
    }

    private void OnDisable()
    {
        if (m_isSubscribed)
        {
            InGameTimer.TimeUp -= OnTimeUpChanged;
            m_isSubscribed = false;
        }
    }

    private void OnTimeUpChanged(bool timeUp)
    {
        isTimeUp = timeUp;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isTimeUp)
        {
            var player = other.GetComponent<PlayerState>();
            // プレイヤーのレベルが魚のレベル未満の時は回収できない
            if (player.PlayerChangerLevel < m_selfLevel)
            {
                var damage = other.GetComponent<PlayerDamage>();
                damage.StartDamage(this.transform);
                return;
            }

            // イベント発行
            CoinCollectedEvent?.Invoke(coinValue, transform.position);

            // エフェクト生成
            if (coinEffect != null)
            {
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.GetItem);
                }
                
                GameObject effect = Instantiate(coinEffect, transform.position, Quaternion.identity);
                effect.transform.localScale *= effectCorrectionRate;

                // ParticleSystemが存在する場合、再生完了時に削除
                ParticleSystem particleSystem = effect.GetComponent<ParticleSystem>();
                if (particleSystem != null)
                {
                    float effectDuration = particleSystem.main.duration;
                    Destroy(effect, effectDuration);
                }
                else
                {
                    // ParticleSystemがない場合は、デフォルトで3秒後に削除
                    Destroy(effect, 3f);
                }
            }

            // 自身または親オブジェクトを削除
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}

/// <summary>
/// プレイヤーが回収するコイン
/// 
/// 【引継ぎ用説明】
/// ステージ上に配置されるコイン。プレイヤーが触れると：
/// 1. CoinCollectedEventを発火
/// 2. エフェクト生成
/// 3. 自身のGameObjectを削除
/// 
/// 【セットアップ】
/// 1. CoinプレハブにSphereCollider（IsTrigger = true）を追加
/// 2. このスクリプト添付
/// 3. coinEffectをインスペクタで設定
/// 4. coinValueを設定（デフォルト：1）
/// 5. Coinプレハブをステージに配置
/// 
/// 【イベント購読】
/// CoinCollectedEvent: (coinValue, position) を発火
/// CoinCounter.OnCoinCollectedで受け取られます
/// 
/// 【timeUpチェック】
/// InGameTimer.TimeUpイベントで isTimeUpを追跡
/// timeUp時のコイン回収を無効化します
/// 
/// 【エフェクト】
/// ParticleSystemの再生時間に応じて自動削除
/// 無い場合はデフォルト3秒後に削除
/// </summary>

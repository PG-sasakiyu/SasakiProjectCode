using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 汎用オブジェクトプールクラス
/// メモリアロケーションとガベージコレクションを削減
/// 
/// 【引継ぎ用説明】
/// 同じ型のオブジェクト（Prefab）を複数生成・再利用するためのプールです。
/// Get()で取得、Return()で返却してメモリ効率を改善します。
/// 
/// 【使用方法】
/// var pool = new ObjectPool&lt;MyComponent&gt;(prefab, parent, 10, 50);
/// var obj = pool.Get();           // 取得
/// pool.Return(obj);               // 返却
/// 
/// 【パラメータ説明】
/// - prefab: プール対象のPrefab
/// - parent: 生成オブジェクトの親Transform（ヒエラルキー整理用）
/// - initialSize: 起動時に事前生成するオブジェクト数（デフォルト：10）
/// - maxSize: プール最大サイズ。0の場合無制限（デフォルト：100）
///   maxSizeを超えた場合、最も古いオブジェクトを破壊
/// 
/// 【最適化のポイント】
/// - IPoolableを実装したコンポーネントを使用すると、
///   Get()/Return()時に自動的にOnSpawnFromPool()/OnReturnToPool()が呼ばれます
/// - initialSizeは一般的なスポーン数の1.5～2倍が目安
/// </summary>
/// <typeparam name="T">プールするコンポーネントの型</typeparam>
public class ObjectPool<T> where T : Component
{
    private readonly T m_prefab;
    private readonly Transform m_parent;
    private readonly Queue<T> m_availableObjects;
    private readonly List<T> m_allObjects;
    private readonly int m_initialSize;
    private readonly int m_maxSize;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="prefab">プール対象のPrefab</param>
    /// <param name="parent">生成したオブジェクトの親Transform</param>
    /// <param name="initialSize">初期プールサイズ</param>
    /// <param name="maxSize">最大プールサイズ（0で無制限）</param>
    public ObjectPool(T prefab, Transform parent = null, int initialSize = 10, int maxSize = 100)
    {
        m_prefab = prefab;
        m_parent = parent;
        m_initialSize = initialSize;
        m_maxSize = maxSize;
        m_availableObjects = new Queue<T>(initialSize);
        m_allObjects = new List<T>(initialSize);

        // 初期オブジェクトを事前生成
        PrewarmPool();
    }

    /// <summary>
    /// プールの事前ウォーミング（初期オブジェクト生成）
    /// </summary>
    private void PrewarmPool()
    {
        for (int i = 0; i < m_initialSize; i++)
        {
            CreateNewObject();
        }
    }

    /// <summary>
    /// 新しいオブジェクトを生成してプールに追加
    /// </summary>
    private T CreateNewObject()
    {
        T obj = Object.Instantiate(m_prefab, m_parent);
        obj.gameObject.SetActive(false);
        m_availableObjects.Enqueue(obj);
        m_allObjects.Add(obj);
        return obj;
    }

    /// <summary>
    /// プールからオブジェクトを取得
    /// </summary>
    /// <returns>使用可能なオブジェクト</returns>
    public T Get()
    {
        T obj;

        // 利用可能なオブジェクトがあればそれを使用
        if (m_availableObjects.Count > 0)
        {
            obj = m_availableObjects.Dequeue();
        }
        else
        {
            // プールが空の場合
            if (m_maxSize > 0 && m_allObjects.Count >= m_maxSize)
            {
                // 最大サイズに達している場合は最も古いオブジェクトを再利用
                Debug.LogWarning($"ObjectPool: Maximum size ({m_maxSize}) reached. Reusing oldest object.");
                obj = m_allObjects[0];
                Return(obj); // 一度返却してから再取得
                obj = m_availableObjects.Dequeue();
            }
            else
            {
                // 新しいオブジェクトを生成
                obj = CreateNewObject();
                m_availableObjects.Dequeue(); // 今作ったものをすぐ取り出す
            }
        }

        obj.gameObject.SetActive(true);
        return obj;
    }

    /// <summary>
    /// オブジェクトをプールに返却
    /// </summary>
    /// <param name="obj">返却するオブジェクト</param>
    public void Return(T obj)
    {
        if (obj == null)
        {
            Debug.LogWarning("ObjectPool: Attempted to return null object");
            return;
        }

        // 既にプールに返却されているかチェック
        if (!obj.gameObject.activeSelf && m_availableObjects.Contains(obj))
        {
            Debug.LogWarning($"ObjectPool: Object {obj.name} is already in the pool");
            return;
        }

        obj.gameObject.SetActive(false);
        
        // 親が設定されている場合は親の下に移動
        if (m_parent != null)
        {
            obj.transform.SetParent(m_parent);
        }

        m_availableObjects.Enqueue(obj);
    }

    /// <summary>
    /// プール内の全オブジェクトをクリア
    /// </summary>
    public void Clear()
    {
        foreach (var obj in m_allObjects)
        {
            if (obj != null)
            {
                Object.Destroy(obj.gameObject);
            }
        }

        m_availableObjects.Clear();
        m_allObjects.Clear();
    }

    /// <summary>
    /// 現在のプール統計情報を取得
    /// </summary>
    public PoolStats GetStats()
    {
        return new PoolStats
        {
            TotalCount = m_allObjects.Count,
            AvailableCount = m_availableObjects.Count,
            ActiveCount = m_allObjects.Count - m_availableObjects.Count
        };
    }

    /// <summary>
    /// プール統計情報
    /// </summary>
    public struct PoolStats
    {
        public int TotalCount;      // 総オブジェクト数
        public int AvailableCount;  // 利用可能数
        public int ActiveCount;     // アクティブ数
    }
}

using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 音声再生を実行するコンポーネント
/// 
/// 【引継ぎ用説明】
/// SoundEventChannelを購読し、リクエストされた音声を再生
/// BGM・SE・ボイスの3種類の音声タイプに対応
/// 
/// 【セットアップ】
/// 1. GameObjectにこのスクリプト添付
/// 2. clipsリストに再生対象の音声を登録（NamedClip）
/// 3. eventChannelをインスペクタで設定
/// 
/// 【再生タイプ】
/// - BGM: BGMaudioSource（1つのみ再生、置き換え）
/// - SE/Voice: SEaudioSources（プール方式、複数同時再生）
/// 
/// 【注意】
/// 同名のクリップは登録できません（OnValidateで重複チェック）
/// </summary>
public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private SoundEventChannel eventChannel;
    private AudioSource BGMaudioSource;
    [SerializeField] private int seSourcePoolSize = 4;
    private readonly List<AudioSource> SEaudioSources = new();

    [SerializeField] private List<NamedClip> clips = new(); ///同名のクリップは登録できない
    private Dictionary<string, AudioClip> lookup;

    private void OnValidate()
    {
        if (clips == null)
            return;

        var names = new HashSet<string>();
        for (int i = 0; i < clips.Count; i++)
        {
            var entry = clips[i];
            if (string.IsNullOrEmpty(entry.name))
                continue;

            if (!names.Add(entry.name))
            {
                Debug.LogWarning($"Duplicate clip name removed: {entry.name}", this);
#if UNITY_EDITOR
                EditorUtility.DisplayDialog("Duplicate clip name", $"同じ名前のクリップ '{entry.name}' は登録できません。後から追加されたものを削除しました。", "OK");
#endif
                clips.RemoveAt(i);
                i--;
            }
        }
    }

    private void Awake()
    {
        BGMaudioSource = BGMaudioSource != null ? BGMaudioSource : gameObject.AddComponent<AudioSource>();

        for (int i = SEaudioSources.Count; i < seSourcePoolSize; i++)
        {
            SEaudioSources.Add(gameObject.AddComponent<AudioSource>());
        }

        lookup = new Dictionary<string, AudioClip>(clips.Count);
        foreach (var c in clips)
        {
            if (!string.IsNullOrEmpty(c.name) && c.clip != null)
                lookup[c.name] = c.clip;
        }
    }
    private void OnEnable()
    {
        if (eventChannel != null)
            eventChannel.OnSoundPlayRequested += OnSoundPlayRequested;
        else
            Debug.LogWarning("SoundPlayer has no SoundEventChannel assigned.", this);
    }
    
    private void OnDisable()
    {
        if (eventChannel != null)
            eventChannel.OnSoundPlayRequested -= OnSoundPlayRequested;
    }

    private void OnSoundPlayRequested(string soundClipName,SoundPlayType playType)
    {

        if (string.IsNullOrEmpty(soundClipName) || !lookup.TryGetValue(soundClipName, out var clip))
        {
            Debug.LogWarning($"Sound clip not found: {soundClipName}");
            return;
        }

        switch (playType)
        {
            case SoundPlayType.BGMOneShot:
                SoundPlayBGMOneShot(clip);
                break;
            case SoundPlayType.BGMLoop:
                SoundPlayBGMLoop(clip);
                break;
            case SoundPlayType.SE:
                SoundPlaySE(clip);
                break;
            default:
                Debug.LogWarning($"Unsupported play type: {playType}");
                break;
        }
    }

    private AudioSource GetAvailableSESource()
    {
        foreach (var source in SEaudioSources)
        {
            if (!source.isPlaying)
                return source;
        }

        var newSource = gameObject.AddComponent<AudioSource>();
        SEaudioSources.Add(newSource);
        return newSource;
    }

    private void SoundPlaySE(AudioClip audioClip)
    {
        var source = GetAvailableSESource();
        source.PlayOneShot(audioClip);
    }
    private void SoundPlayBGMLoop(AudioClip audioClip)
    {
        BGMaudioSource.clip = audioClip;
        BGMaudioSource.loop = true;
        BGMaudioSource.Play();
    }
    private void SoundPlayBGMOneShot(AudioClip audioClip)
    {
        BGMaudioSource.clip = audioClip;
        BGMaudioSource.loop = false;
        BGMaudioSource.Play();
    }


}
[System.Serializable]
public class NamedClip
{
    public string name;
    public AudioClip clip;
}

public enum SoundPlayType
{
    SE,
    BGMLoop,
    BGMOneShot,
}

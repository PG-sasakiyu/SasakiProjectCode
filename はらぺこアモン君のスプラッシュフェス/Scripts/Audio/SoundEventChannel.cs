using System;
using UnityEngine;

/// <summary>
/// 音声再生リクエストを仲介するイベントチャンネル（ScriptableObject）
/// 
/// 【引継ぎ用説明】
/// Publisher（ISoundEventPublisher実装オブジェクト）から
/// Subscriber（SoundPlayer）へ、音声再生リクエストを仲介します。
/// 
/// 【使用フロー】
/// 1. ISoundEventPublisherが RequestSound() を呼び出す
/// 2. 内部で EventChannel.Raise() を呼ぶ
/// 3. SoundPlayerが OnSoundPlayRequested で受け取る
/// 4. SoundPlayerが実際の再生を実行
/// 
/// 【パラメータ】
/// - soundClipName: 再生する音声ファイル名
/// - playType: 再生タイプ（BGM、SE、ボイス）
/// 
/// 【セットアップ】
/// Assets > Create > Audio > Sound Event Channel
/// で新しいインスタンスを作成してプロジェクトに配置
/// </summary>
[CreateAssetMenu(menuName = "Audio/Sound Event Channel", fileName = "SoundEventChannel")]
public class SoundEventChannel : ScriptableObject
{
    public event Action<string, SoundPlayType> OnSoundPlayRequested;

    public void Raise(string soundClipName, SoundPlayType playType)
    {
        OnSoundPlayRequested?.Invoke(soundClipName, playType);
    }
}

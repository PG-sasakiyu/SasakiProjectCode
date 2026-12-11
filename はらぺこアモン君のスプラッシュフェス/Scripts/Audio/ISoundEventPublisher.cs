using System;

/// <summary>
/// 音声再生リクエストを発火する側が保持するイベントチャンネルへの参照を定義するインターフェース
/// 
/// 【引継ぎ用説明】
/// このインターフェースは、音声再生をリクエストするオブジェクトが実装する契約です。
/// Observer（観察者）パターンを使用した音声管理システムの一部です。
/// 
/// 【システム構成】
/// - ISoundEventPublisher: 音声再生をリクエストする側（Publisher）
/// - SoundEventChannel: イベントチャンネル（仲介役）
/// - SoundPlayer: 実際に音声を再生する側（Subscriber）
/// 
/// 【実装時のステップ】
/// 1. このインターフェースを実装するクラスを作成
/// 2. EventChannelプロパティで外部から注入されたSoundEventChannelを返す
/// 3. RequestSoundメソッドから EventChannel.Publish()を呼び出して
///    SoundPlayerに音声再生リクエストを通知する
/// 
/// 【使用例】
/// public class MyAudioRequester : ISoundEventPublisher
/// {
///     public SoundEventChannel EventChannel { get; set; }
///     
///     public void RequestSound(string soundClipName, SoundPlayType playType)
///     {
///         EventChannel.Publish(new SoundRequest { ClipName = soundClipName, PlayType = playType });
///     }
/// }
/// </summary>
public interface ISoundEventPublisher
{
    /// <summary>
    /// 音声再生リクエストを通知するためのイベントチャンネル
    /// このプロパティは通常、インスペクターまたはコンストラクタで外部から設定されます
    /// </summary>
    SoundEventChannel EventChannel { get; }

    /// <summary>
    /// 音声再生をリクエストするメソッド
    /// 
    /// 【パラメータ説明】
    /// soundClipName: 再生する音声ファイルの名前
    ///               ResourcesフォルダやSoundPlayerで定義されているキー名を指定
    /// playType: 再生タイプ（BGM、SE、ボイスなど）
    ///          SoundPlayType列挙型で定義されている値を指定
    /// 
    /// 【実装のポイント】
    /// - このメソッドの呼び出し時に、EventChannelを通じてSoundPlayerに通知する
    /// - EventChannelがnullの場合の防御処理を検討する
    /// </summary>
    void RequestSound(string soundClipName, SoundPlayType playType);
}

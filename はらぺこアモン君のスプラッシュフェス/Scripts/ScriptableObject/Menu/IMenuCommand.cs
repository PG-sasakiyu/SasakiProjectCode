/// <summary>
/// メニューコマンド実行用インターフェース
/// 
/// 【引継ぎ用説明】
/// メニューで選択された項目を実行する際の統一インターフェース
/// MenuCommandBase、BackCommand、LoadSceneCommand等が実装
/// 
/// 【実装例】
/// public class MyMenuCommand : IMenuCommand
/// {
///     public void Execute()
///     {
///         // メニューコマンドの実装
///     }
/// }
/// 
/// 【使用箇所】
/// MenuManagerから各ScriptableObjectを通じてExecute()が呼ばれます
/// </summary>
public interface IMenuCommand
{
    void Execute();
}

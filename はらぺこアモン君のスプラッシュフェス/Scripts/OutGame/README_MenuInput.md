# MenuManager 入力システム改修ガイド

## 概要
MenuManagerは階層メニュー機能を実装済みです。
入力部分は **IMenuInputProvider** インターフェースで抽象化されており、
入力担当者は独自の入力実装に差し替えることができます。

## 現在の入力実装

### DefaultMenuInputProvider.cs
- Joy-Con と キーボード入力を統合
- このクラスを改修するか、新しいクラスを作成してください

## 入力システムの差し替え方法

### 方法1: DefaultMenuInputProviderを改修
```csharp
// Assets/MyProject/Scripts/OutGame/DefaultMenuInputProvider.cs を編集
public Vector2 GetMovementInput()
{
    // 新しい入力システムに書き換える
    return newInputSystem.GetDirection();
}
```

### 方法2: 新しいクラスを作成
```csharp
// 新ファイル: NewMenuInputProvider.cs
public class NewMenuInputProvider : IMenuInputProvider
{
    public Vector2 GetMovementInput()
    {
        // 新しい入力処理
    }

    public bool IsDecisionPressed()
    {
        // 新しい決定ボタン判定
    }

    public bool IsCancelPressed()
    {
        // 新しいキャンセルボタン判定
    }
}

// MenuManagerで差し替え
menuManager.SetInputProvider(new NewMenuInputProvider());
```

## IMenuInputProvider インターフェース

### GetMovementInput()
- **戻り値**: Vector2 - メニュー移動方向
- **注意**: 閾値チェックは実装側で行ってください
- **呼び出し頻度**: 毎フレーム

### IsDecisionPressed()
- **戻り値**: bool - 決定ボタンが押された瞬間
- **注意**: 長押し判定ではなく、押した瞬間を検出
- **呼び出し頻度**: 毎フレーム

### IsCancelPressed()
- **戻り値**: bool - キャンセルボタンが押された瞬間
- **注意**: 階層メニューの「戻る」操作に使用
- **呼び出し頻度**: 毎フレーム

## マージ時の注意点

### コンフリクトが発生しやすい箇所
1. **MenuManager.cs の Update メソッド**
   - 階層機能の変更箇所を確認してください
   - 入力処理は `m_inputProvider` 経由になっています

2. **フィールド宣言部分**
   - `m_hierarchyManager` と `m_inputProvider` が追加されています

### コンフリクト解消のヒント
```csharp
// 階層機能ブランチの変更
private IMenuInputProvider m_inputProvider;
private MenuHierarchyManager m_hierarchyManager;

// 入力機能ブランチの変更
private InputActionAsset m_inputActions; // 例

// ↓ マージ後（両方残す）
private IMenuInputProvider m_inputProvider;
private MenuHierarchyManager m_hierarchyManager;
private InputActionAsset m_inputActions;
```

## テスト項目

入力システム改修後、以下をテストしてください:

- [ ] メニューの上下左右移動
- [ ] 決定ボタンでメニューコマンド実行
- [ ] サブメニューへの遷移
- [ ] キャンセルボタンで親メニューに戻る
- [ ] ルートメニューでキャンセルを押しても何も起こらない
- [ ] 長押し時のリピート入力

## 質問・問題が発生した場合
階層機能担当者に確認してください。

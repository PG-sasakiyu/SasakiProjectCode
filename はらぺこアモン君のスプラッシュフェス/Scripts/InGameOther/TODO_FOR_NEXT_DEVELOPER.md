# コンボUI表示システム - 引継ぎドキュメント

## 概要

本ドキュメントは、コンボUI表示システムの設定方法と未実装要素についての引継ぎ情報です。

## システム構成

### 主要ファイル一覧

| ファイル | 役割 |
|---------|------|
| `ComboSetting.cs` | コンボ関連の設定値を保持するScriptableObject |
| `ComboCheck.cs` | コンボのカウント・タイムアウト管理 |
| `AnimatedComboScoreDisplay.cs` | メインのUI制御コンポーネント（MonoBehaviour） |
| `ComboScoreDisplayAnimationController.cs` | アニメーション制御ロジック |
| `ComboScoreDisplayEventBinder.cs` | CoinCounterのイベント購読管理 |
| `ComboScoreDisplayFollowController.cs` | プレイヤーへの追従制御 |
| `AnimatedComboIconDisplay.cs` | コンボアイコンの表示・アニメーション |
| `AnimatedComboScoreDisplay.cs` | スコア数字の表示・アニメーション |
| `ComboScoreRateDisplay.cs` | コンボスコアレート（倍率）の表示 |
| `ComboUIObjectData.cs` | UIアニメーション用スプライトデータを保持するScriptableObject |
| `IComboScoreDisplayViewAdapter.cs` | View操作のアダプタインターフェース |

## 設定方法

### 1. ComboSetting (ScriptableObject)

**作成方法:**
- Project フォルダで右クリック → Create → ScriptableObject → ComboSetting

**設定項目:**

| 項目 | 説明 | デフォルト |
|------|------|----------|
| `requireTotalScoreToEvolve` | 進化に必要な総スコア | - |
| `scoreRateByCombo` | コンボ数による倍率配列（例：[1, 1, 2, 2, 3...]） | - |
| `comboTimeLimit` | コンボ継続の時間制限（秒） | 2.0f |
| `remainTimeToBlinkStart` | 点滅を開始する残り時間（秒） | 1.0f |

### 2. ComboUIObjectData (ScriptableObject)

**作成方法:**
- Project フォルダで右クリック → Create → ScriptableObjects → ComboUIObjectData

**設定項目:**

| 項目 | 説明 | 必須 |
|------|------|------|
| `comboAnimSprites[]` | コンボアイコンのアニメーション用スプライト | ○ |
| `comboIconBlinkAnimSprites[]` | コンボアイコンの点滅アニメーション用スプライト | ○ |
| `comboNumSprites[0-9]` | 数字0-9の通常アニメーション用スプライト | ○ |
| `comboNumBlinkSprite[0-9]` | 数字0-9の点滅アニメーション用スプライト | ○ |
| `timessignSprites[]` | 「×」記号の通常アニメーション用スプライト | ○ |
| `timessignBlinkSprites[]` | 「×」記号の点滅アニメーション用スプライト | ○ |
| `periodSprites[]` | 「.」記号の通常アニメーション用スプライト | ○ |
| `periodBlinkSprites[]` | 「.」記号の点滅アニメーション用スプライト | ○ |
| `rateNumSprites[0-9]` | 倍率の数字0-9の通常アニメーション用スプライト | ○ |
| `rateNumBlinkSprites[0-9]` | 倍率の数字0-9の点滅アニメーション用スプライト | ○ |

### 3. AnimatedComboScoreDisplay (MonoBehaviour)

**配置方法:**
- GameObjectにこのコンポーネントを追加

**インスペクタ設定:**

#### Animated Components セクション

| フィールド | 説明 | 必須 |
|----------|------|------|
| `m_comboNumberDisplay` | AnimatedMultiDigitNumberDisplay（コンボ数字表示） | ○ |
| `m_scoreNumberDisplay` | AnimatedMultiDigitNumberDisplay（スコア数字表示） | ○ |
| `m_comboIconDisplay` | AnimatedComboIconDisplay（コンボアイコン） | ○ |
| `m_animatedRateDisplay` | AnimatedComboScoreRateDisplay（アニメーターを使用した倍率表示） | △ |
| `m_spriteRateDisplay` | ComboScoreRateDisplay（スプライトベースの倍率表示） | △ |

**注:** `m_animatedRateDisplay` または `m_spriteRateDisplay` のいずれかを設定してください。

#### Animation Settings セクション

| フィールド | 説明 | デフォルト |
|----------|------|----------|
| `m_rotationDuration` | 回転アニメーションの時間（秒） | 0.5f |
| `m_scoreDisplayDuration` | スコア表示の継続時間（秒） | 2.0f |

#### Follow Settings セクション

| フィールド | 説明 | 必須 |
|----------|------|------|
| `m_followTarget` | 追従対象のTransform（プレイヤー） | △ |
| `m_targetCamera` | UI描画用カメラ | ○ |
| `m_baseOffset` | ベース位置オフセット | - |
| `m_baseScale` | ベータスケール | - |
| `m_adjustScaleByZoom` | ズームに合わせてスケール調整するか | false |
| `m_referenceZoom` | 参照ズーム値 | 10f |
| `m_adjustOffsetByZoom` | ズームに合わせてオフセット調整するか | false |

#### Auto Follow Settings セクション

| フィールド | 説明 | デフォルト |
|----------|------|----------|
| `m_autoFindPlayer` | プレイヤーを自動検索するか | true |
| `m_playerTag` | プレイヤーのタグ | "Player" |
| `m_playerSearchInterval` | プレイヤー検索の間隔（秒） | 0.5f |

## Animator設定

### AnimatedComboIconDisplay用

AnimatorController に以下のパラメータを設定してください：

| パラメータ名 | 種類 | 説明 |
|-----------|------|------|
| `Show` | Trigger | コンボアイコン表示アニメーション開始 |
| `Blink` | Bool | 点滅アニメーションのオン/オフ |
| `Hide` | Trigger | コンボアイコン非表示アニメーション開始（オプション） |

## イベントフロー

```
CoinCounter (イベント発信)
    ↓
ComboScoreDisplayEventBinder (イベント購読・中継)
    ↓
AnimatedComboScoreDisplay (イベント処理)
    ↓
ComboScoreDisplayAnimationController (アニメーション実行)
```

## 未実装要素

### 1. **PlayerGenerator との連携テスト未実装** ??

**現在の状態:**
- `AnimatedComboScoreDisplay` は `IStartTask` インターフェースを実装
- `PlayerGenerator` の実行完了後にプレイヤーを検索するように設計
- ただし、実際のテストが未実施

**対応方法:**
```csharp
// PlayerGenerator との連携確認
// StartOrder の値を確認し、PlayerGenerator (StartOrder=0) の後に
// AnimatedComboScoreDisplay (StartOrder=10) が実行されることを確認
```

**テスト項目:**
- [ ] プレイヤーが正常に検出されるか
- [ ] プレイヤータグが正しく設定されているか
- [ ] `OnStartTask` メソッドが呼び出されているか

### 2. **AnimatorController・AnimationClip の作成未実装** ??

**現在の状態:**
- `AnimatedComboIconDisplay` はAnimatorController上のトリガーを使用
- AnimationClip が未作成

**必要な作成物:**

| アニメーション | 説明 | トリガー |
|-------------|------|--------|
| ComboIconShow | アイコン表示アニメーション | Show |
| ComboIconBlink | アイコン点滅アニメーション | Blink |
| ComboIconHide | アイコン非表示アニメーション（オプション） | Hide |
| ComboNumberShow | 数字表示アニメーション | - |
| ComboNumberBlink | 数字点滅アニメーション | - |
| ScoreNumberShow | スコア数字表示アニメーション | - |

**実装手順:**
1. Animator設定の「Animator設定」セクションを参照
2. AnimationClip を作成
3. AnimatorController に遷移を設定
4. `m_rotationDuration` と `m_scoreDisplayDuration` の値を調整

### 3. **プレイヤー検索の最大試行回数制限** ??

**現在の状態:**
```csharp
// SearchPlayerPeriodically() メソッド内
// コメント: // 最大10回試行されるまで継続
// 実装: 未実装
```

**対応方法:**
```csharp
private IEnumerator SearchPlayerPeriodically()
{
    int searchAttempts = 0;
    const int maxAttempts = 10;
    
    while (m_followTarget == null && searchAttempts < maxAttempts)
    {
        yield return new WaitForSeconds(m_playerSearchInterval);
        FindAndSetPlayer();
        searchAttempts++;
    }

    if (m_followTarget == null)
    {
        Debug.LogWarning($"[AnimatedComboScoreDisplay] プレイヤーが見つかりません。最大試行回数に達しました。");
    }

    m_playerSearchCoroutine = null;
}
```

### 4. **ComboBreakEffect の統合** ??

**現在の状態:**
- `ComboBreakEffect.cs` が存在するが、`AnimatedComboScoreDisplay` と未統合

**対応方法:**
- `OnComboBreak` イベント内で `ComboBreakEffect` を発動させる

### 5. **ズーム対応の未検証** ??

**現在の状態:**
- `m_adjustScaleByZoom` と `m_adjustOffsetByZoom` フラグが存在
- 実装未検証

**確認項目:**
- [ ] `ComboScoreDisplayFollowController` の `UpdateFollow` メソッドが正しく動作するか
- [ ] ズーム時のスケール・オフセット計算が正確か

## CoinCounter との連携

### 必須のイベント・プロパティ

`CoinCounter` クラスが以下を実装していることを確認：

```csharp
public static event Action<CoinCounterState> StateChanged;
public static event Action<int, int> ComboBreakEvent;  // (finalCombo, pooledScore)
public static event Action<float> ComboRemainTimeThresholdReached;
public static CoinCounter Instance { get; }
public int CurrentCombo { get; }
public int CurrentLevel { get; }
```

## トラブルシューティング

### コンボが表示されない
1. `CoinCounter` がシーンに存在することを確認
2. `CoinCounter.StateChanged` イベントが発火しているか確認
3. `AnimatedComboScoreDisplay` が有効か確認
4. `m_viewAdapter` が null でないか確認

### プレイヤーが追従されない
1. プレイヤーに "Player" タグがあるか確認
2. `m_followTarget` が正しく設定されているか確認
3. カメラの参照が正しいか確認

### アニメーションが再生されない
1. AnimatorController が正しく設定されているか確認
2. AnimationClip が存在するか確認
3. トリガー名が一致しているか確認（`Show`, `Blink`, `Hide`）

## 推奨される次のステップ

1. [ ] AnimatorController と AnimationClip を作成
2. [ ] PlayerGenerator との連携をテスト
3. [ ] ComboBreakEffect の統合テスト
4. [ ] ズーム機能のテスト
5. [ ] プレイヤー検索の最大試行回数制限を実装
6. [ ] 全システムの統合テスト

## 参考リソース

- **コンボ管理:** `ComboCheck.cs`
- **スプライト管理:** `ComboUIObjectData.cs`
- **イベント処理:** `ComboScoreDisplayEventBinder.cs`
- **アニメーション制御:** `ComboScoreDisplayAnimationController.cs`
- **追従制御:** `ComboScoreDisplayFollowController.cs`

---

**最終更新:** 2025年10月
**担当チーム:** B_Team

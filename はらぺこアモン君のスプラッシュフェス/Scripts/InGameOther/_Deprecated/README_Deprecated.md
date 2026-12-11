# 旧版（Sprite版）コンポーネント - 非推奨

このフォルダには、**Animator版に移行したため非推奨となった旧Sprite版のコンポーネント**が保管されています。

---

## ?? 非推奨ファイル一覧

以下のファイルは **Animator版** で完全に置き換えられました。

### 1. **アニメーター系（旧版）**

| 旧ファイル | 新ファイル（置き換え先） | 備考 |
|-----------|------------------------|------|
| `ComboNumberAnimator.cs` | `AnimatedMultiDigitNumberDisplay.cs` | 数字のアニメーション制御 |
| `ComboIconAnimator.cs` | `AnimatedComboIconDisplay.cs` | コンボアイコンの表示制御 |
| `ComboBlinkAnimator.cs` | Animatorの機能で実装 | 点滅アニメーション |

### 2. **Display系（旧版）**

| 旧ファイル | 新ファイル（置き換え先） | 備考 |
|-----------|------------------------|------|
| `MultiDigitNumberDisplay.cs` | `AnimatedMultiDigitNumberDisplay.cs` | 複数桁の数字表示 |

### 3. **統合コントローラー（旧版）**

| 旧ファイル | 新ファイル（置き換え先） | 備考 |
|-----------|------------------------|------|
| `ComboScoreDisplay.cs` | `AnimatedComboScoreDisplay.cs` | メイン統合コントローラー |
| `ComboScoreDisplayView.cs` | `AnimatedComboScoreDisplayView.cs` | View層の統合 |

---

## ?? 旧版と新版の違い

### 旧版（Sprite版）の問題点

? **手動でSprite配列を設定する必要がある**
- Inspector で大量のスプライトを登録
- 管理が煩雑で変更が難しい

? **アニメーション制御が複雑**
- スクリプトで手動制御
- 柔軟性が低い

? **点滅などのエフェクトをコードで実装**
- 各クラスでブリンクロジックを実装
- 重複コードが多い

### 新版（Animator版）の利点

? **AnimationClip で管理**
- Unity Editor の Animation ウィンドウで編集
- 直感的で変更が簡単

? **Animator でアニメーション制御**
- State Machine で自動制御
- 複雑なアニメーション遷移が可能

? **点滅などのエフェクトを Animator Layer で実装**
- コードの重複がない
- 再利用性が高い

---

## ?? 移行手順

旧版を使用している場合は、以下の手順で新版に移行してください：

### ステップ1: AnimatorController を作成

1. **数字用 AnimatorController**
   - `DigitAnimatorController.controller` を作成
   - Parameters: `int Digit`, `bool Blink`, `trigger Play`

2. **コンボアイコン用 AnimatorController**
   - `ComboIconAnimatorController.controller` を作成
   - Parameters: `trigger Show`, `bool Blink`

詳細は [`README_ComboIconAnimatorSetup.md`](../README_ComboIconAnimatorSetup.md) を参照

### ステップ2: AnimationClip を作成

- `Digit_0.anim` ～ `Digit_9.anim`（数字）
- `ComboIcon_Show.anim`（登場アニメーション）
- `ComboIcon_Blink.anim`（点滅アニメーション）

詳細は [`README_AnimatorSetup.md`](../README_AnimatorSetup.md) を参照

### ステップ3: Prefab を作成

1. **DigitPrefab**（1桁用）
   - `AnimatedDigitDisplay` コンポーネント
   - Animator コンポーネント

2. **AnimatedComboUI**（メイン）
   - `AnimatedComboScoreDisplay` コンポーネント
   - `AnimatedMultiDigitNumberDisplay` コンポーネント
   - `AnimatedComboIconDisplay` コンポーネント

詳細は [`README_QuickStart.md`](../README_QuickStart.md) を参照

---

## ?? 重要な注意事項

### このフォルダのファイルは削除しないでください

以下の理由で保管されています：

1. **既存のプレハブとの互換性**
   - 旧版のプレハブが残っている場合、参照エラーを防ぐため
   - シーン内の既存の設定を保護

2. **ロールバック用**
   - 何か問題が発生した場合の復旧用
   - 移行期間中のバックアップ

3. **参照用**
   - 旧版の実装を参照する場合
   - 移行時の比較用

### 完全に移行が完了したら

すべての移行が完了し、旧版のプレハブが存在しないことを確認したら、このフォルダごと削除できます。

**確認項目:**
- [ ] すべてのシーンで旧版のコンポーネントが使用されていない
- [ ] すべてのプレハブが新版に更新されている
- [ ] 旧版のScriptableObjectへの参照がない
- [ ] ビルドが正常に完了する

---

## ?? 新版のドキュメント

- **クイックスタート:** [`README_QuickStart.md`](../README_QuickStart.md)
- **詳細セットアップ:** [`README_AnimatedComboSetup.md`](../README_AnimatedComboSetup.md)
- **コンボアイコン設定:** [`README_ComboIconAnimatorSetup.md`](../README_ComboIconAnimatorSetup.md)
- **Animator セットアップ:** [`README_AnimatorSetup.md`](../README_AnimatorSetup.md)
- **エラー解決:** [`README_ComboRateDisplaySetup.md`](../README_ComboRateDisplaySetup.md)

---

**最終更新:** 2024年  
**ステータス:** 非推奨（Deprecated）

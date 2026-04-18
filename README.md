# うんちくんアドベンチャー (Unity版)

Nintendo Switch 風UI の2D横スクロールアクション。HTMLプロトタイプから Unity 6 へ移植した版。

## 動作環境
- Unity **6000.4.2f1** (Unity 6)
- Universal Render Pipeline (2D) / New Input System / Cinemachine
- Windows / macOS Standalone、モバイル展開可

## セットアップ
1. Unity Hub で「リストに追加」→ `unity/UnchikunAdventure/` フォルダを指定
2. Unity 6000.4.2f1 で開く（初回は数分、依存パッケージを自動解決）
3. 初回起動時に `Assets/Scenes/Bootstrap.unity` が自動生成され、ビルド設定に登録されます
4. `Bootstrap.unity` を開いて `▶ Play`

## 操作
| アクション | キーボード | ゲームパッド | タッチ |
|---|---|---|---|
| 移動 | ← / → / A / D | 左スティック / 十字 | 画面左下 ◀▶ |
| ジャンプ | Space / ↑ / W / Z | Aボタン | 画面右下 A |
| タイトル戻り | — | — | HUD右上 ✕ |

## プロジェクト構造
```
Assets/
  Resources/
    Characters/     # うんちくんスプライト (unchi_01〜05)
    Levels/         # World1-1.txt などのレベル文字列
  Scripts/
    Core/           # GameManager, SceneRouter, SceneBootstrap, Config
    Player/         # PlayerController, PlayerAnimator
    Enemies/        # EnemyBase, FlyEnemy, BrushEnemy
    Items/          # Pickup, TPRoll / Washlet / Star
    Level/          # LevelLoader, TileBuilder, QBlock, Goal, Parallax
    UI/             # HUD, TitleUI, TutorialUI, ResultUI, TouchPad
    Editor/         # InitialSceneSetup (初回起動時の自動シーン生成)
  Scenes/           # Bootstrap.unity (自動生成)
Packages/           # URP / Input System / Cinemachine / 2D Feature
ProjectSettings/    # Unity プロジェクト設定 (最小構成)
```

**シーンは `Bootstrap.unity` 1枚**で、タイトル／チュートリアル／ゲーム／リザルトは `SceneRouter` がコードで動的に構築します。新しい画面や敵を追加しやすい構成です。

## 物理定数 (SPEC.md より)
| 項目 | 値 |
|---|---|
| TILE | 1 unit (= 48 px) |
| GRAVITY | ≈ -30 m/s² (gravityScale 3.0) |
| JUMP_V | 16 unit/s |
| JUMP_V_SMALL (踏み反動) | 10 unit/s |
| MAX_FALL | 20 unit/s |
| MOVE_ACCEL | 30 unit/s² |
| MOVE_MAX | 6.5 unit/s |
| 可変ジャンプ | 押し離しで上昇 vy を -6 px/f 相当に制限 |

詳細な仕様は [`../../SPEC.md`](../../SPEC.md) を参照。

## ライセンス
個人プロジェクト。素材の再利用は要相談。

# VR Simple Physics Locomotion

XR Interaction Toolkit (XRI) 上位の `LocomotionMediator` パターンを利用せず、XR Origin の `Rigidbody` を直接操作することで、VR キャラクターの移動・ジャンプ・ターン・Grab を物理演算ベースで実現するサンプルプロジェクトです。

## プロジェクト概要

XRI の `LocomotionSubsystem` / `LocomotionMediator` システムではなく、Rigidbody の速度を直接操作 (Set/AddForce) することで、VR 空間内の移動挙動を物理演算エンジンに委ねたローコモーション実装を提供します。これにより、移動中ジャンプ、他オブジェクトとの物理干渉、Grab による移動など、物理演算を活用した VR 操作を可能にします。

## 検証環境

- Unity 6000.3.6f1
- XR Interaction Toolkit 3.3.1

## 主要機能

| 機能 | 説明 |
|------|------|
| **移動** | コントローラスティックでヘッド/ハンド相対方向への物理移動。横移動 (Strafe) トグル対応。 |
| **ジャンプ** | 地面検出 (CapsuleCollider + Physics.CheckSphere) 時のインパルス力によるジャンプ。 |
| **スナップターン** | コントローラスティックによる離散回転 (例: 45度刻み)。完全後方180度回転、デバウンス対応。 |
| **連続ターン** | アナログスティックによる滑らかな回転操作。 |
| **物理 Grab** | FixedJoint を用いたオブジェクトの Grab・投擲。掴んでいる間の移動プロバイダ自動無効化。 |

## アセット構成

```
Assets/SimplePhysicsLocomotion/
├── Scripts/
│   ├── RigidbodyMoveProvider.cs          # 移動
│   ├── RigidbodyJumpProvider.cs          # ジャンプ
│   ├── RigidbodySnapTurnProvider.cs      # スナップターン
│   ├── RigidbodyContinuousTurnProvider.cs # 連続ターン
│   ├── RigidbodyPhysicsGrab.cs           # 物理ベースの物体 Grab
│   └── RigidbodyHandBinder.cs            # コントローラポーズをConfigurableJointへ反映
├── Scenes/
│   └── Test.unity                        # テスト scene
└── Test/
    ├── Prefabs/
    ├── Materials/
    ├── Textures/
    └── Models/
```

## スクリプト詳細

### RigidbodyMoveProvider
Rigidbodyの `Rigidbody.linearVelocity` を `FixedUpdate()` で直接操作。Y軸方向は物理演算 (重力) に委ねる。左右コントローラのスティック入力を強度加重でブレンド。XRIの `DynamicMoveProvider` と同様の挙動。

### RigidbodyJumpProvider
地面接触確認後、`Rigidbody.AddForce` で `ForceMode.Impulse` によるジャンプ力を適用。設定可能なジャンプ力・地面レイヤー・地面検出マージン。

### RigidbodySnapTurnProvider
左右コントローラの入力値が大きい方のハンドでスナップ回転。スティック全後方による180度反転、デバウンスタイマー対応。回転はピボット基準の `MovePosition` + `MoveRotation` で適用。

### RigidbodyContinuousTurnProvider
スティック入力を累積し、クランプ値に基づいてピボット周りのyaw回転を `FixedUpdate()` で適用。

### RigidbodyPhysicsGrab
`OverlapSphere` による最寄りコライダー検出。`FixedJoint` でハンドとオブジェクトを接続。Grab 中は `MoveProvider` を自動無効化。リリース時は `FixedJoint` 破棄 + オブジェクト投擲。

### HandBinder_Position
コントローラの `localPosition` / `localRotation` を `ConfigurableJoint` の `targetPosition` / `targetRotation` に転送。

# AssetBundleTest

Unity 6 (6000.0.31f1) で AssetBundle のビルド・ロードワークフローを検証するプロジェクトです。SD Unity-chan キャラクターアセット（スプリングボーン物理、表情アニメーション、トゥーンシェーディング）を含みます。

## 動作環境

- **Unity 6** (6000.0.31f1)
- **Universal Render Pipeline (URP)** 17.0.3
- **Unity Toon Shader** 0.13.0-preview
- **Input System** 1.11.2

## プロジェクト構成

```
Assets/
├── Editor/
│   └── BuildAssetBundles.cs    # AssetBundle ビルドスクリプト（3つのメニュー項目）
├── AssetBundleLoader.cs        # ランタイム用 AssetBundle ローダー
├── AssetBundles/               # ビルド出力先
├── Settings/                   # URP レンダリング設定
│   ├── PC_RPAsset.asset        #   PC 向け品質プロファイル
│   └── Mobile_RPAsset.asset    #   モバイル向け品質プロファイル
├── UnityChan/                  # SD Unity-chan キャラクターシステム
├── Scenes/                     # シーンファイル
└── Prefab/                     # Prefab ファイル
documents/
├── PrefabAssetBundle手順.md     # Prefab AssetBundle のビルド・ロード手順
└── SceneAssetBundle手順.md      # Scene AssetBundle のビルド・ロード手順
```

## AssetBundle のビルド

Unity Editor のメニューから実行します。出力先は `Assets/AssetBundles/` です。

| メニュー | 用途 |
|---|---|
| **Assets > Build AssetBundles** | Prefab 等の通常アセット（シェーダー依存を自動収集して同一バンドルに含める） |
| **Assets > Build AssetBundles (シェーダー別バンドル)** | シェーダーを `shaders` バンドルに分離（複数バンドルでシェーダーを共有する場合） |
| **Assets > Build Scene AssetBundle** | シーンを AssetBundle として書き出す（シーンと非シーンアセットは自動分離） |

### AssetBundle 名の設定

1. Project ウィンドウでアセット（`.prefab` / `.unity`）を選択
2. Inspector 下部の **AssetBundle** ドロップダウンで名前を設定

## ランタイムでのロード

`AssetBundleLoader` コンポーネントを使用します。

### Prefab のロード

```csharp
// AssetBundleLoader の Start() で自動的にロード・インスタンス化される
var loader = GetComponent<AssetBundleLoader>();
```

### シーンのロード

```csharp
var loader = GetComponent<AssetBundleLoader>();

// シーンをロード（現在のシーンを置き換え）
loader.LoadSceneFromBundle("myscene", "SampleScene");

// Additive モード（現在のシーンに追加）
loader.LoadSceneFromBundle("myscene", "SampleScene", LoadSceneMode.Additive);
```

### シェーダー別バンドルの使用

Inspector で `AssetBundleLoader` の **Use Shader Bundle** を有効にすると、`shaders` バンドルを先にロードしてからアセットバンドルをロードします。

## 注意事項

- シーンファイル（`.unity`）と Prefab は **同じ AssetBundle に混在できない** — 適切なビルドメニューを使い分けてください
- AssetBundle 名は Unity により**小文字に統一**されます
- 本プロジェクトは新しい Input System を使用しています（レガシー入力は `#if !ENABLE_INPUT_SYSTEM` ガードで囲まれています）

## ドキュメント

詳細な手順は `documents/` ディレクトリを参照してください。

- [Prefab AssetBundle 手順](documents/PrefabAssetBundle手順.md)
- [Scene AssetBundle 手順](documents/SceneAssetBundle手順.md)

## ライセンス

SD Unity-chan アセットは [Unity-Chan License Terms](https://unity-chan.com/contents/license_en/) に基づきます。

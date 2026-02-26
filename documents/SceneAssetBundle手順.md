# シーンを AssetBundle として書き出す手順

## 1. AssetBundle 名を設定する

1. Unity Editor の Project ウィンドウでシーンファイル（`.unity`）を選択する
2. Inspector ウィンドウ下部の **AssetBundle** ドロップダウンをクリック
3. 「New...」で名前を入力する（例: `myscene`）

対象シーン例:
- `Assets/Scenes/SampleScene.unity`
- `Assets/UnityChan/SD Unity-chan 3D Model Data/Scenes/` 配下のシーン

## 2. ビルドする

メニューから **Assets > Build Scene AssetBundle** を実行する。

- 出力先: `Assets/AssetBundles/`
- ビルドスクリプト: `Assets/Editor/BuildAssetBundles.cs`

### 注意点

- **シーンと通常アセット（プレハブ等）は同じバンドルに混在できない**
  - ビルドスクリプトが自動的にシーンと非シーンアセットを分離する
  - 非シーンアセットがある場合は `{バンドル名}_assets` として別途ビルドされる
- ビルドターゲットは `EditorUserBuildSettings.activeBuildTarget`（現在のプラットフォーム）が使われる

## 3. ランタイムでシーンをロードする

### 基本的な使い方

```csharp
// AssetBundleLoader コンポーネントを使用
var loader = GetComponent<AssetBundleLoader>();

// シーンをロード（現在のシーンを置き換え）
loader.LoadSceneFromBundle("myscene", "SampleScene");

// Additive モード（現在のシーンに追加）
loader.LoadSceneFromBundle("myscene", "SampleScene", LoadSceneMode.Additive);
```

### ロードの流れ

1. `AssetBundle.LoadFromFile` でバンドルファイルを読み込む
2. バンドルをロードすると、中のシーンが `SceneManager` から参照可能になる
3. `SceneManager.LoadScene` でシーンを読み込む

### コード（AssetBundleLoader.cs の該当部分）

```csharp
public void LoadSceneFromBundle(string bundleName, string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
{
    string bundleDir = Path.Combine(Application.dataPath, "AssetBundles");
    string bundlePath = Path.Combine(bundleDir, bundleName);

    sceneBundle = AssetBundle.LoadFromFile(bundlePath);
    if (sceneBundle == null)
    {
        Debug.LogError($"Failed to load Scene AssetBundle: {bundlePath}");
        return;
    }

    string[] scenePaths = sceneBundle.GetAllScenePaths();
    SceneManager.LoadScene(sceneName, mode);
}
```

## 4. 既存のメニューとの使い分け

| メニュー | 用途 |
|---|---|
| **Assets > Build AssetBundles** | プレハブ等の通常アセット（シェーダー依存を自動収集） |
| **Assets > Build AssetBundles (シェーダー別バンドル)** | シェーダーを別バンドルにまとめる場合 |
| **Assets > Build Scene AssetBundle** | シーンを AssetBundle として書き出す |

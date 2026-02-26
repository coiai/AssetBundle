# Prefab を AssetBundle として書き出す手順

## 1. Prefab を作成する

1. シーン上でオブジェクトを構成する（メッシュ、マテリアル、スクリプト等）
2. Hierarchy からオブジェクトを Project ウィンドウへドラッグ＆ドロップして Prefab 化する
   - 保存先の例: `Assets/Prefabs/MyCube.prefab`

## 2. AssetBundle 名を設定する

1. Project ウィンドウで Prefab ファイル（`.prefab`）を選択する
2. Inspector ウィンドウ下部の **AssetBundle** ドロップダウンをクリック
3. 「New...」で名前を入力する（例: `mycube`）

> AssetBundle 名は**小文字**で統一される。`/` を使うとディレクトリ構造になる（例: `characters/hero`）。

## 3. ビルドする

メニューから **Assets > Build AssetBundles** を実行する。

- 出力先: `Assets/AssetBundles/`
- ビルドスクリプト: `Assets/Editor/BuildAssetBundles.cs`

### ビルドオプションの使い分け

| メニュー | 動作 |
|---|---|
| **Assets > Build AssetBundles** | Prefab とその依存アセット（シェーダー・マテリアル）を同一バンドルに含める |
| **Assets > Build AssetBundles (シェーダー別バンドル)** | シェーダーを `shaders` バンドルに分離する（複数バンドルでシェーダーを共有する場合に有効） |

### 注意点

- **シーンファイル（`.unity`）と Prefab は同じバンドルに混在できない** — シーンは `Build Scene AssetBundle` で別途ビルドする
- ビルド時にシェーダー（`.shader` / `.shadergraph`）とマテリアル（`.mat`）の依存関係が自動収集される
- ビルドターゲットは `EditorUserBuildSettings.activeBuildTarget`（現在のプラットフォーム）が使われる

## 4. ランタイムで Prefab をロードする

### 基本的な使い方

```csharp
// AssetBundleLoader コンポーネントを使用
var loader = GetComponent<AssetBundleLoader>();
```

`AssetBundleLoader.cs` の `Start()` で自動的に以下が実行される:

1. AssetBundle ファイルを読み込む
2. バンドルから Prefab をロードする
3. シーンにインスタンス化する

### コード（AssetBundleLoader.cs の該当部分）

```csharp
void LoadAssetBundle()
{
    string bundleDir = Path.Combine(Application.dataPath, "AssetBundles");

    // シェーダーバンドルを先にロード（シェーダー別バンドルモードの場合）
    if (useShaderBundle)
    {
        string shaderBundlePath = Path.Combine(bundleDir, "shaders");
        shaderBundle = AssetBundle.LoadFromFile(shaderBundlePath);
    }

    // AssetBundle をロード
    string bundlePath = Path.Combine(bundleDir, "mycube");
    assetBundle = AssetBundle.LoadFromFile(bundlePath);

    // Prefab をロードしてシーンに配置
    GameObject cubePrefab = assetBundle.LoadAsset<GameObject>("Cube");
    Instantiate(cubePrefab, Vector3.zero, Quaternion.identity);
}
```

### 別の Prefab をロードする場合

バンドル名とアセット名を変更する:

```csharp
// バンドルをロード
AssetBundle bundle = AssetBundle.LoadFromFile(
    Path.Combine(Application.dataPath, "AssetBundles", "バンドル名"));

// Prefab をロード（Prefab のファイル名を指定）
GameObject prefab = bundle.LoadAsset<GameObject>("Prefab名");

// シーンに配置
Instantiate(prefab, position, rotation);
```

### バンドル内の全アセットを確認する

```csharp
AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);
string[] allAssets = bundle.GetAllAssetNames();
foreach (string name in allAssets)
{
    Debug.Log(name);
}
```

## 5. アンロード

使い終わったら `AssetBundle.Unload()` でメモリを解放する:

```csharp
// false: ロード済みオブジェクトはシーンに残る
assetBundle.Unload(false);

// true: ロード済みオブジェクトも含めて完全に解放する
assetBundle.Unload(true);
```

`AssetBundleLoader.cs` では `OnDestroy()` で `Unload(false)` を呼んでいる。

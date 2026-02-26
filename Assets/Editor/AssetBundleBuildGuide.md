# アセットバンドル ビルドガイド（シェーダー同梱対応）

## 概要

アセットバンドルをビルドする際に、参照しているシェーダー（`.shader`, `.shadergraph`, `.shadersubgraph`）を自動的に検出してバンドルに含めます。
これにより、ロード時にマテリアルがピンク（マゼンタ）になる問題を防ぎます。

---

## ビルド方法

Unity エディタのメニューバーから実行します。

### 方法1: シェーダー同梱モード（推奨）

**メニュー**: `Assets > Build AssetBundles`

各アセットバンドルに、参照しているシェーダーとマテリアルを直接含めます。

- シンプルで扱いやすい
- バンドルが少ない場合に最適
- ローダー側で特別な処理は不要

### 方法2: シェーダー別バンドルモード

**メニュー**: `Assets > Build AssetBundles (シェーダー別バンドル)`

全バンドルから参照されているシェーダーを `shaders` バンドルにまとめて出力します。

- 複数バンドルで同じシェーダーを共有する場合に有効
- シェーダーの重複を避けてバンドルサイズを削減
- ローダー側で `shaders` バンドルを先にロードする必要あり

---

## ロード方法（AssetBundleLoader）

`AssetBundleLoader` コンポーネントをシーン内の GameObject にアタッチして使用します。

### Inspector 設定

| プロパティ | 説明 |
|---|---|
| `Use Shader Bundle` | `false`（デフォルト）: 同梱モード / `true`: シェーダー別バンドルモード |

### 方法1で使う場合（同梱モード）

1. `Assets > Build AssetBundles` でビルド
2. `AssetBundleLoader` の `Use Shader Bundle` を **オフ** のまま
3. 実行すればアセットバンドルから Cube がロードされる

### 方法2で使う場合（シェーダー別バンドルモード）

1. `Assets > Build AssetBundles (シェーダー別バンドル)` でビルド
2. `AssetBundleLoader` の `Use Shader Bundle` を **オン** にする
3. 実行すると `shaders` → `mycube` の順にロードされる

---

## 出力先

ビルドされたアセットバンドルは以下に出力されます。

```
Assets/AssetBundles/
├── AssetBundles          # メインマニフェスト
├── AssetBundles.manifest
├── mycube                # Cube プレハブのバンドル
├── mycube.manifest
├── shaders               # シェーダーバンドル（方法2のみ）
└── shaders.manifest
```

---

## アセットバンドルへの割り当て方法

プレハブやアセットをバンドルに含めるには:

1. Project ウィンドウでアセットを選択
2. Inspector 下部の **AssetBundle** ドロップダウンからバンドル名を選択（または新規作成）
3. ビルドを実行

---

## トラブルシューティング

### ロード後にマテリアルがピンクになる

- **方法1の場合**: ビルドスクリプトがシェーダーを自動検出するので通常は発生しない。発生する場合は `Project Settings > Graphics > Always Included Shaders` に使用シェーダーを追加
- **方法2の場合**: `shaders` バンドルが先にロードされているか確認。`Use Shader Bundle` がオンになっているか確認

### AssetBundle のロードに失敗する

- `Assets/AssetBundles/` ディレクトリにバンドルファイルが存在するか確認
- ビルドターゲット（プラットフォーム）が一致しているか確認

### シェーダーが検出されない

- Console ウィンドウにビルド時のログが出力される。`シェーダーを追加:` のログが表示されているか確認
- パッケージ内のシェーダー（URP 等）は `Packages/` パスで検出される

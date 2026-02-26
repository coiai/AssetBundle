using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class AssetBundleLoader : MonoBehaviour
{
    [Tooltip("シェーダー別バンドルを使用する場合はtrue")]
    public bool useShaderBundle = false;

    private AssetBundle shaderBundle;
    private AssetBundle assetBundle;
    private AssetBundle sceneBundle;

    void Start()
    {
        LoadAssetBundle();
    }

    void LoadAssetBundle()
    {
        string bundleDir = Path.Combine(Application.dataPath, "AssetBundles");

        // シェーダーバンドルを先にロード（シェーダー別バンドルモードの場合）
        if (useShaderBundle)
        {
            string shaderBundlePath = Path.Combine(bundleDir, "shaders");
            if (File.Exists(shaderBundlePath))
            {
                shaderBundle = AssetBundle.LoadFromFile(shaderBundlePath);
                if (shaderBundle != null)
                {
                    Debug.Log("Shader AssetBundle loaded successfully!");
                }
                else
                {
                    Debug.LogWarning("Failed to load Shader AssetBundle!");
                }
            }
        }

        // AssetBundleをロード
        string bundlePath = Path.Combine(bundleDir, "mycube");
        assetBundle = AssetBundle.LoadFromFile(bundlePath);

        if (assetBundle == null)
        {
            Debug.LogError("Failed to load AssetBundle!");
            return;
        }

        Debug.Log("AssetBundle loaded successfully!");

        // Cubeをロード
        GameObject cubePrefab = assetBundle.LoadAsset<GameObject>("Cube");

        // シーンに配置
        Instantiate(cubePrefab, Vector3.zero, Quaternion.identity);

        Debug.Log("Cube instantiated!");
    }

    /// <summary>
    /// シーンAssetBundleをロードしてシーンを読み込む
    /// </summary>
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

        // バンドルに含まれるシーンパスを確認
        string[] scenePaths = sceneBundle.GetAllScenePaths();
        Debug.Log($"Scene bundle loaded. Contains {scenePaths.Length} scene(s):");
        foreach (string path in scenePaths)
        {
            Debug.Log($"  - {path}");
        }

        // シーンをロード
        SceneManager.LoadScene(sceneName, mode);
        Debug.Log($"Scene '{sceneName}' loaded!");
    }

    void OnDestroy()
    {
        // AssetBundleをアンロード（メモリ解放、ただしロードしたオブジェクトは残る）
        if (assetBundle != null)
            assetBundle.Unload(false);

        if (shaderBundle != null)
            shaderBundle.Unload(false);

        if (sceneBundle != null)
            sceneBundle.Unload(false);
    }
}

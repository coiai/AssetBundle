using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuildAssetBundles
{
    /// <summary>
    /// 現在設定されている全 AssetBundle 名と割り当てアセットを一覧表示
    /// </summary>
    [MenuItem("Assets/List All AssetBundle Assignments")]
    static void ListAllBundleAssignments()
    {
        string[] allBundleNames = AssetDatabase.GetAllAssetBundleNames();
        Debug.Log($"=== AssetBundle 割り当て一覧 ({allBundleNames.Length} バンドル) ===");
        foreach (string bundleName in allBundleNames)
        {
            string[] paths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);
            Debug.Log($"[{bundleName}] ({paths.Length} アセット):");
            foreach (string path in paths)
                Debug.Log($"  - {path}");
        }
    }

    [MenuItem("Assets/Build AssetBundles")]
    static void BuildAllAssetBundles()
    {
        string assetBundleDirectory = "Assets/AssetBundles";
        if (!Directory.Exists(assetBundleDirectory))
        {
            Directory.CreateDirectory(assetBundleDirectory);
        }

        Debug.Log("Starting AssetBundle build...");

        // アセットバンドルに割り当てられた全アセットを取得
        string[] allBundleNames = AssetDatabase.GetAllAssetBundleNames();
        var builds = new List<AssetBundleBuild>();

        foreach (string bundleName in allBundleNames)
        {
            string[] assetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);
            var allAssets = new HashSet<string>(assetPaths);

            // 各アセットの依存関係からシェーダーを収集
            foreach (string assetPath in assetPaths)
            {
                string[] dependencies = AssetDatabase.GetDependencies(assetPath, true);
                foreach (string dep in dependencies)
                {
                    // シェーダーファイルを明示的に含める
                    if (dep.EndsWith(".shader") || dep.EndsWith(".shadergraph") || dep.EndsWith(".shadersubgraph"))
                    {
                        allAssets.Add(dep);
                        Debug.Log($"[{bundleName}] シェーダーを追加: {dep}");
                    }
                    // マテリアルも明示的に含める（シェーダー参照を保持するため）
                    if (dep.EndsWith(".mat"))
                    {
                        allAssets.Add(dep);
                    }
                }
            }

            builds.Add(new AssetBundleBuild
            {
                assetBundleName = bundleName,
                assetNames = allAssets.ToArray()
            });

            Debug.Log($"バンドル '{bundleName}': {allAssets.Count} アセットを含む");
        }

        BuildPipeline.BuildAssetBundles(
            assetBundleDirectory,
            builds.ToArray(),
            BuildAssetBundleOptions.None,
            EditorUserBuildSettings.activeBuildTarget
        );

        Debug.Log("AssetBundle build completed!");
    }

    /// <summary>
    /// シェーダーを "shaders" バンドルにまとめて書き出す（オプション）
    /// 複数バンドルで同じシェーダーを共有する場合はこちらを使用
    /// </summary>
    [MenuItem("Assets/Build AssetBundles (シェーダー別バンドル)")]
    static void BuildWithSeparateShaderBundle()
    {
        string assetBundleDirectory = "Assets/AssetBundles";
        if (!Directory.Exists(assetBundleDirectory))
        {
            Directory.CreateDirectory(assetBundleDirectory);
        }

        Debug.Log("Starting AssetBundle build (シェーダー別バンドル)...");

        string[] allBundleNames = AssetDatabase.GetAllAssetBundleNames();
        var builds = new List<AssetBundleBuild>();
        var allShaders = new HashSet<string>();

        // 全バンドルからシェーダー依存を収集
        foreach (string bundleName in allBundleNames)
        {
            string[] assetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);

            foreach (string assetPath in assetPaths)
            {
                string[] dependencies = AssetDatabase.GetDependencies(assetPath, true);
                foreach (string dep in dependencies)
                {
                    if (dep.EndsWith(".shader") || dep.EndsWith(".shadergraph") || dep.EndsWith(".shadersubgraph"))
                    {
                        allShaders.Add(dep);
                    }
                }
            }

            builds.Add(new AssetBundleBuild
            {
                assetBundleName = bundleName,
                assetNames = assetPaths
            });
        }

        // シェーダー専用バンドルを追加
        if (allShaders.Count > 0)
        {
            builds.Add(new AssetBundleBuild
            {
                assetBundleName = "shaders",
                assetNames = allShaders.ToArray()
            });

            foreach (string shader in allShaders)
            {
                Debug.Log($"シェーダーバンドルに追加: {shader}");
            }
        }

        BuildPipeline.BuildAssetBundles(
            assetBundleDirectory,
            builds.ToArray(),
            BuildAssetBundleOptions.None,
            EditorUserBuildSettings.activeBuildTarget
        );

        Debug.Log($"AssetBundle build completed! シェーダー数: {allShaders.Count}");
    }

    /// <summary>
    /// シーンを AssetBundle として書き出す
    /// </summary>
    [MenuItem("Assets/Build Scene AssetBundle")]
    static void BuildSceneAssetBundle()
    {
        string assetBundleDirectory = "Assets/AssetBundles";
        if (!Directory.Exists(assetBundleDirectory))
        {
            Directory.CreateDirectory(assetBundleDirectory);
        }

        Debug.Log("Starting Scene AssetBundle build...");

        // AssetBundle名が割り当てられたシーンを自動収集
        string[] allBundleNames = AssetDatabase.GetAllAssetBundleNames();
        var builds = new List<AssetBundleBuild>();

        foreach (string bundleName in allBundleNames)
        {
            string[] assetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);
            var scenePaths = assetPaths.Where(p => p.EndsWith(".unity")).ToArray();
            var nonScenePaths = assetPaths.Where(p => !p.EndsWith(".unity")).ToArray();

            // シーンを含むバンドル（シーンは他のアセットと混在不可）
            if (scenePaths.Length > 0)
            {
                builds.Add(new AssetBundleBuild
                {
                    assetBundleName = bundleName,
                    assetNames = scenePaths
                });
                Debug.Log($"シーンバンドル '{bundleName}': {string.Join(", ", scenePaths)}");
            }

            // 非シーンアセットがあればそちらも別途ビルド
            if (nonScenePaths.Length > 0)
            {
                builds.Add(new AssetBundleBuild
                {
                    assetBundleName = bundleName + "_assets",
                    assetNames = nonScenePaths
                });
            }
        }

        if (builds.Count == 0)
        {
            Debug.LogWarning("AssetBundle名が設定されたシーンが見つかりません。\n" +
                "シーンファイルを選択し、Inspector下部のAssetBundleドロップダウンで名前を設定してください。");
            return;
        }

        BuildPipeline.BuildAssetBundles(
            assetBundleDirectory,
            builds.ToArray(),
            BuildAssetBundleOptions.None,
            EditorUserBuildSettings.activeBuildTarget
        );

        Debug.Log("Scene AssetBundle build completed!");
    }
}

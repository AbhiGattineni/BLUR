using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Combines many primitive MeshFilters under a parent into one static Mesh per material,
// saving each combined mesh as an asset so Unity persists it with the scene.
// Used by track builders to collapse ~290 individual road/barrier cubes into 3 draw calls
// for 4-camera split-screen performance (Task 012).
public static class MeshCombineUtility
{
    public const string MeshesFolder = "Assets/_Project/Meshes";

    public static void CombineByMaterial(
        GameObject container,
        string assetPrefix,
        bool castShadows,
        bool keepColliders)
    {
        if (container == null)
        {
            return;
        }

        EnsureMeshesFolder();

        var groups = new Dictionary<Material, List<CombineInstance>>();
        var renderers = container.GetComponentsInChildren<MeshRenderer>(true);
        Matrix4x4 worldToLocal = container.transform.worldToLocalMatrix;

        foreach (var mr in renderers)
        {
            var mf = mr.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null || mr.sharedMaterial == null)
            {
                continue;
            }

            if (!groups.TryGetValue(mr.sharedMaterial, out var list))
            {
                list = new List<CombineInstance>();
                groups[mr.sharedMaterial] = list;
            }

            list.Add(new CombineInstance
            {
                mesh = mf.sharedMesh,
                transform = worldToLocal * mf.transform.localToWorldMatrix
            });

            // Remove visual components from each segment; keep collider-only transform if requested.
            GameObject segmentGo = mr.gameObject;
            Object.DestroyImmediate(mr);
            Object.DestroyImmediate(mf);
            if (!keepColliders && segmentGo != container)
            {
                Object.DestroyImmediate(segmentGo);
            }
        }

        int index = 0;
        foreach (var kvp in groups)
        {
            Material mat = kvp.Key;
            List<CombineInstance> instances = kvp.Value;
            if (instances.Count == 0)
            {
                continue;
            }

            var mesh = new Mesh
            {
                name = assetPrefix + "_" + Sanitize(mat.name) + "_" + index,
                indexFormat = IndexFormat.UInt32
            };
            mesh.CombineMeshes(instances.ToArray(), true, true);
            mesh.RecalculateBounds();

            string assetPath = MeshesFolder + "/" + mesh.name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (existing != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }
            AssetDatabase.CreateAsset(mesh, assetPath);

            var combinedGo = new GameObject(mesh.name);
            combinedGo.transform.SetParent(container.transform, false);
            var combinedMf = combinedGo.AddComponent<MeshFilter>();
            combinedMf.sharedMesh = mesh;

            var combinedMr = combinedGo.AddComponent<MeshRenderer>();
            combinedMr.sharedMaterial = mat;
            combinedMr.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            combinedMr.receiveShadows = true;

            GameObjectUtility.SetStaticEditorFlags(
                combinedGo,
                StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.OccludeeStatic |
                StaticEditorFlags.OccluderStatic);

            index++;
        }

        AssetDatabase.SaveAssets();
    }

    static void EnsureMeshesFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project"))
        {
            AssetDatabase.CreateFolder("Assets", "_Project");
        }
        if (!AssetDatabase.IsValidFolder(MeshesFolder))
        {
            AssetDatabase.CreateFolder("Assets/_Project", "Meshes");
        }
    }

    static string Sanitize(string raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return "Mat";
        }
        var chars = raw.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (!char.IsLetterOrDigit(chars[i]) && chars[i] != '_')
            {
                chars[i] = '_';
            }
        }
        return new string(chars);
    }
}

using UnityEditor;
using UnityEngine;

public class MaterialConverter : EditorWindow
{
    [MenuItem("Tools/Convert All Materials to URP")]
    static void ConvertAll()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat.shader.name.Contains("Standard"))
            {
                mat.shader = Shader.Find("Universal Render Pipeline/Lit");
                Debug.Log($"Converted: {mat.name}");
            }
        }
    }
}
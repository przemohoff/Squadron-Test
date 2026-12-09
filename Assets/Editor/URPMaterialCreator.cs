using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;

public static class URPMaterialCreator
{
    [MenuItem("Assets/Create URP Material from Textures", false, 10)]
    private static void CreateMaterial()
    {
        var textures = Selection.objects.OfType<Texture2D>().ToArray();
        if (textures.Length == 0) return;

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return;

        var mat = new Material(shader);

        foreach (var tex in textures)
        {
            string n = tex.name.ToLowerInvariant();

            if (n.EndsWith("_albedo") ||
                n.EndsWith("_basecolor") ||
                n.EndsWith("_diffuse"))
            {
                mat.SetTexture("_BaseMap", tex);
            }
            else if (n.EndsWith("_normal") ||
                     n.EndsWith("_normalmap"))
            {
                mat.SetTexture("_BumpMap", tex);
                mat.EnableKeyword("_NORMALMAP");
            }
            else if (n.EndsWith("_metallic") ||
                     n.EndsWith("_metalness"))
            {
                mat.SetTexture("_MetallicGlossMap", tex);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else if (n.EndsWith("_ao") ||
                     n.EndsWith("_occlusion"))
            {
                mat.SetTexture("_OcclusionMap", tex);
                mat.EnableKeyword("_OCCLUSIONMAP");
            }
            else if (n.EndsWith("_emission") ||
                     n.EndsWith("_emissive"))
            {
                mat.SetTexture("_EmissionMap", tex);
                mat.SetColor("_EmissionColor", Color.white);
                mat.EnableKeyword("_EMISSION");
            }
        }

        string folder = Path.GetDirectoryName(
            AssetDatabase.GetAssetPath(textures[0]));

        string name = textures[0].name;
        int separator = name.LastIndexOf('_');

        if (separator > 0)
            name = name.Substring(0, separator);

        string path = AssetDatabase.GenerateUniqueAssetPath(
            $"{folder}/{name}.mat");

        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();

        Selection.activeObject = mat;
        EditorGUIUtility.PingObject(mat);
    }
}
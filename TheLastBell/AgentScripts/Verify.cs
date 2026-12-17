using System.Linq;
using UnityEditor;
using UnityEngine;

var lines = new System.Collections.Generic.List<string>();
foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Sprites" }))
{
    var p = AssetDatabase.GUIDToAssetPath(g);
    var ti = (TextureImporter)AssetImporter.GetAtPath(p);
    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    var sp = AssetDatabase.LoadAllAssetsAtPath(p).OfType<Sprite>().ToArray();
    var piv = sp.Length > 0 ? sp[0].pivot.ToString() : "-";
    lines.Add($"{System.IO.Path.GetFileName(p)} {tex.width}x{tex.height} {ti.filterMode} {ti.textureCompression} sprites={sp.Length} pivot0={piv}");
}
return string.Join("\n", lines);

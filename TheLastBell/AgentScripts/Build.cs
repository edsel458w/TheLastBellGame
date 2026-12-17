using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class Build
{
    const string Dir = "Assets/Sprites/";
    const int PPU = 16;

    public static string All()
    {
        var log = new List<string>();

        foreach (var a in new[] { "Area1_Kelas", "Area2_Lorong", "Area3_RuangGuru", "Area4_Gudang", "Area5_LorongTerbakar" })
            log.Add(Single(a));

        log.Add(Grid("tileset_the_last_bell", 16, 16, false, null, true));
        log.Add(Grid("properti_the_last_bell", 160, 112, false, null, true));
        log.Add(Grid("raka_spritesheet", 60, 73, true,
            new[] { "Idle", "Walk", "Run", "Flashlight", "Crouch", "Shocked" }, false));
        log.Add(Grid("nara_spritesheet", 110, 118, true, null, false));
        log.Add(Grid("sosokhitam_spritesheet", 110, 118, true, null, false));

        log.Add(RakaAnimator());
        AssetDatabase.SaveAssets();
        return string.Join("\n", log);
    }

    static TextureImporter Common(string name, out string path)
    {
        path = Dir + name + ".png";
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite;
        // Nara is drawn at ~1.5x Raka's pixel scale (106 px vs 70 px tall); 25 PPU makes her a little shorter than Raka
        ti.spritePixelsPerUnit = name == "nara_spritesheet" ? 25 : PPU;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        var size = ReadSize(path);
        int max = Mathf.Max(size.x, size.y);
        int needed = 32; while (needed < max) needed *= 2;
        ti.maxTextureSize = Mathf.Max(2048, needed); // properti is 4640 wide -> 8192, no downscale
        return ti;
    }

    static Vector2Int ReadSize(string path)
    {
        var t = new Texture2D(2, 2);
        t.LoadImage(System.IO.File.ReadAllBytes(path));
        var s = new Vector2Int(t.width, t.height);
        Object.DestroyImmediate(t);
        return s;
    }

    static string Single(string name)
    {
        var ti = Common(name, out var path);
        ti.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        ti.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Center;
        ti.SetTextureSettings(s);
        ti.SaveAndReimport();
        return $"{name}: Single";
    }

    static string Grid(string name, int cw, int ch, bool bottomCenter, string[] labels, bool skipEmpty)
    {
        var ti = Common(name, out var path);
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.SaveAndReimport();

        var tex = new Texture2D(2, 2);
        tex.LoadImage(System.IO.File.ReadAllBytes(path));
        int cols = tex.width / cw, rows = tex.height / ch;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(ti);
        dp.InitSpriteEditorDataProvider();
        var oldIds = dp.GetSpriteRects().GroupBy(r => r.name).ToDictionary(g => g.Key, g => g.First().spriteID);

        var rects = new List<SpriteRect>();
        int idx = 0;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                var rect = new Rect(c * cw, tex.height - (r + 1) * ch, cw, ch);
                if (skipEmpty && IsEmpty(tex, rect)) continue;
                string n = labels != null && idx < labels.Length ? $"raka_{labels[idx]}" : $"{name}_{idx}";
                idx++;
                rects.Add(new SpriteRect
                {
                    name = n,
                    rect = rect,
                    alignment = bottomCenter ? SpriteAlignment.BottomCenter : SpriteAlignment.Center,
                    pivot = bottomCenter ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f),
                    spriteID = oldIds.TryGetValue(n, out var id) ? id : GUID.Generate()
                });
            }
        Object.DestroyImmediate(tex);

        dp.SetSpriteRects(rects.ToArray());
        var nameIds = dp.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nameIds?.SetNameFileIdPairs(rects.Select(x => new SpriteNameFileIdPair(x.name, x.spriteID)));
        dp.Apply();
        ti.SaveAndReimport();
        return $"{name}: {rects.Count} sprites ({cols}x{rows} grid, {cw}x{ch})";
    }

    static bool IsEmpty(Texture2D t, Rect r)
    {
        var px = t.GetPixels((int)r.x, (int)r.y, (int)r.width, (int)r.height);
        return px.All(p => p.a == 0f);
    }

    static string RakaAnimator()
    {
        const string animDir = "Assets/Animations/Raka";
        if (!AssetDatabase.IsValidFolder("Assets/Animations")) AssetDatabase.CreateFolder("Assets", "Animations");
        if (!AssetDatabase.IsValidFolder(animDir)) AssetDatabase.CreateFolder("Assets/Animations", "Raka");

        var sprites = AssetDatabase.LoadAllAssetsAtPath(Dir + "raka_spritesheet.png").OfType<Sprite>()
            .ToDictionary(s => s.name);
        string[] states = { "Idle", "Walk", "Run", "Flashlight", "Crouch", "Shocked" };

        string ctrlPath = animDir + "/Raka.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("State", AnimatorControllerParameterType.Int);
        var sm = ctrl.layers[0].stateMachine;

        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        for (int i = 0; i < states.Length; i++)
        {
            string clipPath = $"{animDir}/Raka_{states[i]}.anim";
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, clipPath); }
            clip.frameRate = 12;
            AnimationUtility.SetObjectReferenceCurve(clip, binding,
                new[] { new ObjectReferenceKeyframe { time = 0f, value = sprites["raka_" + states[i]] } });
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = states[i] != "Shocked";
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);

            var st = sm.AddState(states[i], new Vector3(300, i * 60f));
            st.motion = clip;
            if (i == 0) sm.defaultState = st;

            var t = sm.AddAnyStateTransition(st);
            t.AddCondition(AnimatorConditionMode.Equals, i, "State");
            t.hasExitTime = false;
            t.duration = 0f;
            t.canTransitionToSelf = false;
        }
        EditorUtility.SetDirty(ctrl);
        return $"Raka.controller: {states.Length} states, {states.Length} clips";
    }
}

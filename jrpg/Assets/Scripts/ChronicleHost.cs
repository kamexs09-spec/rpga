using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class ChronicleHost : MonoBehaviour
{
    const int SampleRate = 22050;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, Task<float[]>> scores = new Dictionary<string, Task<float[]>>();
    AudioSource music, effects;
    string requested;
    bool muted;
    Chronicle game;
    UnityCanvas canvas;
    Vector2 lastPointer = Vector2.negativeInfinity;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        if (FindAnyObjectByType<ChronicleHost>() != null) return;
        var root = new GameObject("Miren");
        DontDestroyOnLoad(root);
        root.AddComponent<ChronicleHost>();
    }

    void Awake()
    {
        if (!Camera.main)
        {
            var camera = gameObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.cullingMask = 0;
        }
        if (!FindAnyObjectByType<AudioListener>()) gameObject.AddComponent<AudioListener>();
        music = gameObject.AddComponent<AudioSource>();
        effects = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = effects.playOnAwake = false;
        music.loop = true;
        music.volume = effects.volume = .8f;
        canvas = new UnityCanvas();
#if HAESOL_CHECK && UNITY_STANDALONE && !UNITY_EDITOR
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-haesol-check") >= 0) {
            Application.runInBackground = true;
            StartCoroutine(HaesolTests.Play(instance => game = instance));
            return;
        }
#endif
        bool check = Array.IndexOf(Environment.GetCommandLineArgs(), "-miren-check") >= 0;
        game = new Chronicle(check ? null : Path.Combine(Application.persistentDataPath, "chronicle.sav"), Play);
        if (check) {
            Application.runInBackground = true;
            StartCoroutine(CheckPlayer());
        }
    }

    // Renderer smoke test in the actual standalone player. Never reads or writes player saves.
    System.Collections.IEnumerator CheckPlayer()
    {
        var end = new WaitForEndOfFrame();
        string folder = Path.Combine(Application.temporaryCachePath, "MirenCheck");
        Directory.CreateDirectory(folder);
        yield return new WaitForSecondsRealtime(1.4f);
        int quality = QualitySettings.GetQualityLevel();
        foreach (string stage in new[] { "title", "region", "squad", "levelup", "growth", "coast", "mist", "crab", "loot", "alley", "occlusion", "harbor", "street", "inn", "shop", "house", "gate", "tower", "dialog", "market", "bag", "gear", "techniques", "magic", "items", "target", "low", "battle", "combo" }) {
            if (stage == "low") QualitySettings.SetQualityLevel(0,false);
            if (stage == "battle") QualitySettings.SetQualityLevel(quality,false);
            if (stage == "target") game.Key("1");
            else if (stage != "title") game.Key("debug-" + stage);
            for (int i = 0; i < 3; i++) yield return end;
            if (stage == "low" || stage == "battle") {
                for (int i=0; i<30; i++) yield return end;
                double start = Time.realtimeSinceStartupAsDouble;
                for (int i=0; i<120; i++) yield return end;
                double ms = (Time.realtimeSinceStartupAsDouble-start)*1000/120;
                Debug.Log($"Miren frame {Screen.width}x{Screen.height} quality {QualitySettings.GetQualityLevel()} mean {ms:F2} ms (120 frames, vsync {QualitySettings.vSyncCount})");
            }
            var capture = ScreenCapture.CaptureScreenshotAsTexture();
            if (capture == null) { Debug.LogError("No rendered frame."); Application.Quit(2); yield break; }
            File.WriteAllBytes(Path.Combine(folder, stage + ".png"), capture.EncodeToPNG());
            Destroy(capture);
        }
        Debug.Log("Miren render check complete: " + folder);
        Application.Quit();
    }

    AudioClip Clip(string cue, float[] samples)
    {
        AudioClip clip = AudioClip.Create(cue, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        clips.Add(cue, clip);
        return clip;
    }

    void Play(string cue)
    {
        if (cue == "mute")
        {
            muted = true;
            requested = null;
            music.Stop();
            effects.Stop();
        }
        else if (cue == "tide" || cue == "battle")
        {
            muted = false;
            if (requested == cue) return;
            requested = cue;
            music.Stop();
            // Only pure synthesis runs off-thread. AudioClip creation stays on Unity's main thread.
            if (!clips.ContainsKey(cue) && !scores.ContainsKey(cue))
                scores.Add(cue, Task.Run(() => Score.Render(cue, SampleRate)));
        }
        else if (!muted)
        {
            if (!clips.TryGetValue(cue, out AudioClip clip)) clip = Clip(cue, Chimes.Render(cue, SampleRate));
            effects.PlayOneShot(clip);
        }
    }

    void OnApplicationFocus(bool active) { if(!active) game?.StopWalking(); }
    void Update()
    {
        if (requested != null && !music.isPlaying)
        {
            if (scores.TryGetValue(requested, out var job) && job.IsCompleted)
            {
                scores.Remove(requested);
                if (job.IsFaulted) Debug.LogException(job.Exception);
                else Clip(requested, job.Result);
            }
            if (clips.TryGetValue(requested, out AudioClip track))
            {
                music.clip = track;
                music.Play();
            }
        }
        game?.Tick(Mathf.Min(.1f, Time.unscaledDeltaTime));
    }

    static string KeyName(KeyCode code)
    {
        switch (code)
        {
            case KeyCode.UpArrow: return "up";
            case KeyCode.DownArrow: return "down";
            case KeyCode.LeftArrow: return "left";
            case KeyCode.RightArrow: return "right";
            case KeyCode.Return: case KeyCode.KeypadEnter: case KeyCode.Space: return "ok";
            case KeyCode.Escape: return "back";
            case KeyCode.M: return "m";
            case KeyCode.I: return "i";
            case KeyCode.Tab: return "tab";
            case KeyCode.D: return "d";
        }
        int digit = (int)code - ((int)code >= (int)KeyCode.Keypad0 ? (int)KeyCode.Keypad0 : (int)KeyCode.Alpha0);
        return digit >= 1 && digit <= 9 ? digit.ToString() : null;
    }

    void OnGUI()
    {
        if (game == null || Screen.width < 1 || Screen.height < 1) return;
        float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        Vector2 offset = new Vector2((Screen.width - 1280 * scale) / 2, (Screen.height - 720 * scale) / 2);
        Event evt = Event.current;
        Vector2 pointer = (evt.mousePosition - offset) / scale;
        switch (evt.type)
        {
            case EventType.Layout:
                if (pointer != lastPointer)
                {
                    game.Hover(pointer.x, pointer.y);
                    lastPointer = pointer;
                }
                break;
            case EventType.MouseDown:
                if (evt.button == 0 && pointer.x >= 0 && pointer.x < 1280 && pointer.y >= 0 && pointer.y < 720)
                {
                    game.Click(pointer.x, pointer.y);
                    evt.Use();
                }
                break;
            case EventType.KeyUp:
                game.Release(KeyName(evt.keyCode));
                break;
            case EventType.KeyDown:
                string key = KeyName(evt.keyCode);
                if (key != null)
                {
                    game.Key(key);
                    evt.Use();
                }
                break;
            case EventType.Repaint:
                canvas.Paint(game, scale, offset);
                break;
        }
    }

    void OnDestroy()
    {
        canvas?.Dispose();
        foreach (var clip in clips.Values) Destroy(clip);
    }
}

// One batch for each uninterrupted run of pixel art, flush only when the layer changes.
sealed class UnityCanvas : ArtCanvas, IDisposable
{
    readonly Dictionary<string, Color> colors = new Dictionary<string, Color>();
    readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
    readonly Font gothic = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "맑은 고딕", "Arial" }, 20);
    readonly Font batang = Font.CreateDynamicFontFromOSFont(new[] { "Batang", "바탕", "Malgun Gothic" }, 24);
    readonly Material tint;
    readonly GUIStyle text = new GUIStyle { clipping = TextClipping.Overflow, wordWrap = false, richText = false };
    float scale;
    Vector2 offset;
    bool drawing;
    readonly Material scene = Effect("MirenScene"), actor = Effect("MirenActor");
    readonly List<Vector3> vertices = new List<Vector3>(8192);
    readonly List<Color32> shades = new List<Color32>(8192);
    readonly Mesh sprite = new Mesh { name = "Miren billboard", hideFlags = HideFlags.HideAndDontSave };
    readonly List<int> indices = new List<int>(8192);
    bool detailed;
    Vector2 foot;
    bool collecting, night, atlas;

    static Material Effect(string name)
    {
        var shader = Resources.Load<Shader>(name);
        return shader && shader.isSupported ? new Material(shader) { hideFlags = HideFlags.HideAndDontSave } : null;
    }

    public override void BeginActor(float x, float y)
    {
        if (!actor || atlas) return;
        Flush();
        foot = new Vector2(Mathf.Round(x), Mathf.Round(y));
        vertices.Clear();
        shades.Clear();
        collecting = true;
    }

    public override void EndActor()
    {
        if (!collecting) return;
        collecting = false;
        if (vertices.Count == 0) return;
        // Upload each frame once. Both passes consume the same vertex and index buffers.
        if (indices.Count > vertices.Count) indices.RemoveRange(vertices.Count, indices.Count - vertices.Count);
        while (indices.Count < vertices.Count) indices.Add(indices.Count);
        sprite.Clear();
        sprite.SetVertices(vertices);
        sprite.SetColors(shades);
        sprite.SetIndices(indices, MeshTopology.Quads, 0, false);
        actor.SetVector("_Foot", new Vector4(foot.x, foot.y, night ? 1 : 0, 0));
        actor.SetVector("_Viewport", new Vector4(1280 * scale / Screen.width, 720 * scale / Screen.height, 0, 0));
        // Project the same animated silhouette onto the floor before drawing the upright sprite.
        for (int pass = detailed && foot.y >= 400 ? 1 : 0; pass >= 0; pass--)
        {
            actor.SetFloat("_Shadow", pass);
            actor.SetInt("_WriteDepth", 1-pass);
            if (!actor.SetPass(0)) continue;
            Graphics.DrawMeshNow(sprite, Matrix4x4.identity);
        }
    }

    public UnityCanvas()
    {
        sprite.MarkDynamic();
        Shader shader = Shader.Find("Hidden/Internal-Colored");
        if (!shader || !shader.isSupported) return;
        tint = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        tint.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        tint.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        tint.SetInt("_Cull", (int)CullMode.Off);
        tint.SetInt("_ZWrite", 0);
        tint.SetInt("_ZTest", (int)CompareFunction.Always);
    }

    public void Paint(Chronicle game, float zoom, Vector2 origin)
    {
        scale = zoom;
        offset = origin;
        detailed = SystemInfo.graphicsShaderLevel >= 35 && QualitySettings.GetQualityLevel() > 0;
        try
        {
            game.Draw(this);
            // Cover any background overscan, particles or shadows beyond the stage.
            float mx = offset.x / scale, my = offset.y / scale;
            Rect(-mx, 0, mx, 720, "#000000");
            Rect(1280, 0, mx, 720, "#000000");
            Rect(0, -my, 1280, my, "#000000");
            Rect(0, 720, 1280, my, "#000000");
        }
        finally { Flush(); }
    }

    Color Parse(string hex)
    {
        if (!colors.TryGetValue(hex, out Color color))
        {
            ColorUtility.TryParseHtmlString(hex, out color);
            colors.Add(hex, color);
        }
        return color;
    }

    UnityEngine.Rect Bounds(float x, float y, float w, float h)
    {
        return new UnityEngine.Rect(offset.x + x * scale, offset.y + y * scale, w * scale, h * scale);
    }

    bool Begin(string hex)
    {
        if (!drawing)
        {
            if (!tint || !tint.SetPass(0)) return false;
            GL.PushMatrix();
            GL.LoadPixelMatrix(-offset.x / scale, 1280 + offset.x / scale, 720 + offset.y / scale, -offset.y / scale);
            GL.Begin(GL.QUADS);
            drawing = true;
        }
        GL.Color(Parse(hex));
        return true;
    }

    void Flush()
    {
        if (!drawing) return;
        GL.End();
        GL.PopMatrix();
        drawing = false;
    }

    public override void Rect(float x, float y, float w, float h, string color)
    {
        if (w <= 0 || h <= 0) return;
        if (collecting)
        {
            Color32 shade = Parse(color);
            shades.Add(shade); shades.Add(shade);
            shades.Add(shade); shades.Add(shade);
            vertices.Add(new Vector3(x,y));
            vertices.Add(new Vector3(x+w,y));
            vertices.Add(new Vector3(x+w,y+h));
            vertices.Add(new Vector3(x,y+h));
            return;
        }
        if (Begin(color))
        {
            GL.Vertex3(x,y,0); GL.Vertex3(x+w,y,0);
            GL.Vertex3(x+w,y+h,0); GL.Vertex3(x,y+h,0);
        }
        else GUI.DrawTexture(Bounds(x,y,w,h), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Parse(color), 0, 0);
    }

    public override void Line(float x, float y, float x2, float y2, float width, string color)
    {
        float dx = x2-x, dy = y2-y, length = Mathf.Sqrt(dx*dx + dy*dy);
        if (length < .001f || width <= 0) return;
        if (Begin(color))
        {
            float a = -dy * width / (2 * length), b = dx * width / (2 * length);
            GL.Vertex3(x+a,y+b,0); GL.Vertex3(x2+a,y2+b,0);
            GL.Vertex3(x2-a,y2-b,0); GL.Vertex3(x-a,y-b,0);
        }
        else
        {
            var old = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, Bounds(x,y,0,0).position);
            Rect(x, y-width/2, length, width, color);
            GUI.matrix = old;
        }
    }

    public override void Image(string asset, float x, float y, float w, float h)
    {
        Flush();
        if (!textures.TryGetValue(asset, out Texture2D texture))
        {
            texture = Resources.Load<Texture2D>(asset);
            textures.Add(asset, texture);
        }
        atlas = asset == "Atlas";
        night = asset == "Midnight" || asset == "Arcana";
        if (!texture) return;
        if (scene && !atlas && detailed)
        {
            scene.SetTexture("_MainTex", texture);
            scene.SetFloat("_Night", night ? 1 : 0);
            scene.SetFloat("_Water", asset == "Harbor" || asset == "Morning" ? 1 : 0);
            if (scene.SetPass(0))
            {
                GL.PushMatrix();
                GL.LoadPixelMatrix(0,Screen.width,Screen.height,0);
                var b = Bounds(x,y,w,h);
                // Join the vertical painting to the floor 60 stage pixels below the horizon.
                const float seam = 1f - 320f / 720f;
                float mid = b.y + b.height * (1f - seam);
                GL.Begin(GL.QUADS);
                GL.TexCoord2(0,1); GL.Vertex3(b.x,b.y,0);
                GL.TexCoord2(1,1); GL.Vertex3(b.xMax,b.y,0);
                GL.TexCoord2(1,seam); GL.Vertex3(b.xMax,mid,0);
                GL.TexCoord2(0,seam); GL.Vertex3(b.x,mid,0);
                GL.TexCoord2(0,seam); GL.Vertex3(b.x,mid,0);
                GL.TexCoord2(1,seam); GL.Vertex3(b.xMax,mid,0);
                GL.TexCoord2(1,0); GL.Vertex3(b.xMax,b.yMax,0);
                GL.TexCoord2(0,0); GL.Vertex3(b.x,b.yMax,0);
                GL.End();
                GL.PopMatrix();
                return;
            }
        }
        GUI.DrawTexture(Bounds(x,y,w,h), texture, ScaleMode.StretchToFill);
    }

    public override void Text(string label, float x, float y, float w, float h,
        int size, string color, int align = 0, bool bold = false, bool serif = false)
    {
        Flush();
        text.font = serif ? batang : gothic;
        text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        text.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * scale));
        text.normal.textColor = Parse(color);
        text.alignment = align == 1 ? TextAnchor.MiddleCenter : align == 2 ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
        GUI.Label(Bounds(x,y,w,h), label, text);
    }

    public void Dispose()
    {
        UnityEngine.Object.Destroy(tint);
        UnityEngine.Object.Destroy(actor);
        UnityEngine.Object.Destroy(scene);
        UnityEngine.Object.Destroy(sprite);
        UnityEngine.Object.Destroy(gothic);
        UnityEngine.Object.Destroy(batang);
    }
}

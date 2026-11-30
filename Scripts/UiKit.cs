using Godot;

// Shared look for every menu: panel and button styles, hover / click feedback and the icons used by the level cards and the shop.
// Icons are drawn in code. To use your own pictures, drop PNG files in res://art/ui/ named after the icon key
// (lvl1.png ... lvl4.png, shovel2.png, shovel3.png, bucket.png, slippers.png, spray.png, tongs.png, mop2.png, hose.png, treat.png, coin.png, lock.png).
public static class UiKit
{
    public static Sfx Sound;
    public const string IconDir = "res://art/ui/";
    public static readonly Color Ink = new Color(0.29f, 0.2f, 0.4f);
    public static readonly Color Gold = new Color(1f, 0.84f, 0.42f);

    // ---- the project theme (Themes/tidyup.tres). Buttons and panels pick a "type variation" from it; when the theme file is
    // missing or did not load, everything falls back to the same look built in code below.
    public static bool ThemeOk
    {
        get { var t = ThemeDB.GetProjectTheme(); return t != null && t.HasStylebox("normal", "ButtonGold") && t.HasStylebox("panel", "PanelDark"); }
    }

    static bool themeLogged;
    // prints once, at startup, which look is in use (see the Output panel)
    public static void LogTheme()
    {
        if (themeLogged) return;
        themeLogged = true;
        if (ThemeOk) GD.Print("UiKit: theme Themes/tidyup.tres is active");
        else GD.PrintErr("UiKit: Themes/tidyup.tres did not load (missing or invalid), using the look built in code");
    }

    static readonly string[] VariantNames = { "ButtonGold", "ButtonShop", "ButtonBlue", "ButtonWhite", "ButtonPink", "ButtonGrey", "ButtonGreen", "ButtonCream", "CardCurrent", "CardLocked", "ShopOwned", "ShopLocked" };
    static readonly Color[] VariantColors =
    {
        new Color(1f, 0.84f, 0.42f), new Color(1f, 0.93f, 0.6f), new Color(0.8f, 0.9f, 1f), new Color(1f, 1f, 1f),
        new Color(1f, 0.78f, 0.82f), new Color(0.9f, 0.9f, 0.95f), new Color(0.48f, 0.85f, 0.56f), new Color(1f, 0.96f, 0.88f),
        new Color(1f, 0.9f, 0.55f), new Color(0.78f, 0.76f, 0.86f), new Color(0.82f, 0.95f, 0.84f), new Color(0.84f, 0.82f, 0.9f)
    };

    static string VariantFor(Color bg)
    {
        for (int i = 0; i < VariantNames.Length; i++) if (VariantColors[i].IsEqualApprox(bg)) return VariantNames[i];
        return null;
    }

    // a panel behind a page: the PanelDark / PanelLight variation of the theme (or the code style as the fallback)
    public static void StylePanel(PanelContainer p, bool light = false)
    {
        if (ThemeOk) p.ThemeTypeVariation = light ? "PanelLight" : "PanelDark";
        else p.AddThemeStyleboxOverride("panel", PanelStyle(light));
    }

    // change the colour of a button after the fact (locked / current / owned states): a theme variation, or the code style
    public static void Recolor(Button b, string variation, Color fallbackBg, int radius)
    {
        if (ThemeOk) b.ThemeTypeVariation = variation;
        else ApplyStyles(b, fallbackBg, radius);
    }

    // the rounded panel behind a page of buttons (code fallback) (dark = purple on the 3D backdrop, light = cream on the golden victory screen)
    public static StyleBoxFlat PanelStyle(bool light = false)
    {
        var s = new StyleBoxFlat();
        s.BgColor = light ? new Color(1f, 0.97f, 0.88f, 0.94f) : new Color(0.2f, 0.14f, 0.32f, 0.9f);
        s.BorderColor = light ? new Color(0.45f, 0.35f, 0.65f) : new Color(1f, 0.84f, 0.42f, 0.9f);
        s.SetBorderWidthAll(3);
        s.SetCornerRadiusAll(26);
        s.ContentMarginLeft = 26f; s.ContentMarginRight = 26f; s.ContentMarginTop = 20f; s.ContentMarginBottom = 20f;
        s.ShadowSize = 18; s.ShadowColor = new Color(0f, 0f, 0f, 0.35f); s.ShadowOffset = new Vector2(0f, 6f);
        return s;
    }

    // the coloured states of a button (a darker lip at the bottom gives a pressable look)
    public static void ApplyStyles(Button b, Color bg, int radius)
    {
        foreach (var st in new[] { "normal", "hover", "pressed", "disabled", "focus" })
        {
            var sb = new StyleBoxFlat();
            Color c = st == "hover" ? bg.Lightened(0.15f) : (st == "pressed" ? bg.Darkened(0.12f) : (st == "disabled" ? bg.Darkened(0.12f) : bg));
            sb.BgColor = c;
            sb.SetCornerRadiusAll(radius);
            sb.BorderColor = bg.Darkened(0.28f);
            sb.BorderWidthBottom = st == "pressed" ? 1 : 4;
            sb.ContentMarginLeft = 16f; sb.ContentMarginRight = 16f; sb.ContentMarginTop = 6f; sb.ContentMarginBottom = st == "pressed" ? 6f : 8f;
            if (st == "focus")
            {
                sb.BgColor = new Color(0f, 0f, 0f, 0f);
                sb.SetBorderWidthAll(3); sb.BorderColor = Colors.White;
            }
            b.AddThemeStyleboxOverride(st, sb);
        }
    }

    // colours, hover grow and click sound. `focusable` buttons can be used with the keyboard (menus); in game they are not,
    // so the action keys never press a button by accident.
    public static void StyleButton(Button b, Color bg, Color fg, int fontSize, bool focusable, int radius = 16)
    {
        b.AddThemeFontSizeOverride("font_size", fontSize);
        string variant = ThemeOk ? VariantFor(bg) : null;
        if (variant != null) b.ThemeTypeVariation = variant;      // colours, borders and states all come from the theme
        else
        {
            b.AddThemeColorOverride("font_color", fg);
            b.AddThemeColorOverride("font_hover_color", fg);
            b.AddThemeColorOverride("font_pressed_color", fg);
            b.AddThemeColorOverride("font_focus_color", fg);
            b.AddThemeColorOverride("font_disabled_color", new Color(fg.R, fg.G, fg.B, 0.5f));
            ApplyStyles(b, bg, radius);
        }
        Hook(b, focusable);
    }

    // hover grow, focus handling and the click sound (the look itself comes from the theme or from StyleButton)
    public static void Hook(Button b, bool focusable)
    {
        if (!focusable) { b.FocusMode = Control.FocusModeEnum.None; if (!ThemeOk) b.AddThemeStyleboxOverride("focus", (StyleBox)b.GetThemeStylebox("normal")); else b.AddThemeStyleboxOverride("focus", new StyleBoxEmpty()); }
        b.MouseEntered += () => Hover(b, true, true);
        b.MouseExited += () => Hover(b, false, false);
        b.FocusEntered += () => Hover(b, true, false);
        b.FocusExited += () => Hover(b, false, false);
        b.Pressed += () => { if (Sound != null) Sound.Click(); };
    }

    static void Hover(Button b, bool on, bool sound)
    {
        if (b == null || !GodotObject.IsInstanceValid(b) || !b.IsInsideTree()) return;
        if (on && b.Disabled) return;
        b.PivotOffset = b.Size / 2f;
        var tw = b.CreateTween();
        tw.TweenProperty(b, "scale", new Vector2(on ? 1.04f : 1f, on ? 1.04f : 1f), 0.1);
        if (on && sound && Sound != null) Sound.Tick();
    }

    // a gold volume slider (0..1). onChange runs while dragging, onDone when the finger / mouse is released.
    public static HSlider Slider(Node parent, float width, float value, System.Action<float> onChange, System.Action onDone)
    {
        var s = new HSlider();
        s.MinValue = 0.0; s.MaxValue = 1.0; s.Step = 0.05; s.Value = value;
        s.CustomMinimumSize = new Vector2(width, 32f);
        if (!ThemeOk)      // with the theme, the HSlider styles come from Themes/tidyup.tres
        {
            var track = new StyleBoxFlat(); track.BgColor = new Color(1f, 1f, 1f, 0.25f); track.SetCornerRadiusAll(6);
            track.ContentMarginTop = 5f; track.ContentMarginBottom = 5f;
            var fill = new StyleBoxFlat(); fill.BgColor = Gold; fill.SetCornerRadiusAll(6);
            fill.ContentMarginTop = 5f; fill.ContentMarginBottom = 5f;
            s.AddThemeStyleboxOverride("slider", track);
            s.AddThemeStyleboxOverride("grabber_area", fill);
            s.AddThemeStyleboxOverride("grabber_area_highlight", fill);
        }
        s.ValueChanged += v => { if (onChange != null) onChange((float)v); };
        s.DragEnded += changed => { if (onDone != null) onDone(); };
        parent.AddChild(s);
        return s;
    }

    // a picture for an icon key: your PNG if it exists, otherwise the drawn version
    public static Control Icon(string key, float size)
    {
        string p = IconDir + key + ".png";
        if (ResourceLoader.Exists(p))
        {
            var t = GD.Load<Texture2D>(p);
            if (t != null)
            {
                var tr = new TextureRect();
                tr.Texture = t; tr.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize; tr.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
                tr.CustomMinimumSize = new Vector2(size, size); tr.MouseFilter = Control.MouseFilterEnum.Ignore;
                return tr;
            }
        }
        var iv = new IconView();
        iv.Key = key; iv.CustomMinimumSize = new Vector2(size, size); iv.MouseFilter = Control.MouseFilterEnum.Ignore;
        return iv;
    }
}

// A small picture drawn from shapes (level scenes and shop items).
public partial class IconView : Control
{
    public string Key = "";
    float s;
    Vector2 o;

    Vector2 V(float x, float y) { return o + new Vector2(x * s, y * s); }
    void R(float x, float y, float w, float h, Color c) { DrawRect(new Rect2(V(x, y), new Vector2(w * s, h * s)), c); }
    void C(float x, float y, float r, Color c) { DrawCircle(V(x, y), r * s, c); }
    void L(float x1, float y1, float x2, float y2, float w, Color c) { DrawLine(V(x1, y1), V(x2, y2), c, w * s, true); }
    void Arc(float x, float y, float r, float a0, float a1, float w, Color c) { DrawArc(V(x, y), r * s, a0, a1, 24, c, w * s, true); }
    void Poly(Color c, params float[] xy)
    {
        var pts = new Vector2[xy.Length / 2];
        for (int i = 0; i < pts.Length; i++) pts[i] = V(xy[i * 2], xy[i * 2 + 1]);
        DrawColoredPolygon(pts, c);
    }
    static Color H(string hex) { return Color.FromHtml(hex); }

    static Color BgFor(string k)
    {
        switch (k)
        {
            case "lvl1": return H("#f4c98a");
            case "lvl2": return H("#bfe6a0");
            case "lvl3": return H("#bfe0f5");
            case "lvl4": return H("#f2c3d6");
            case "shovel2": case "shovel3": return H("#ffe9a8");
            case "bucket": case "hose": case "mop2": return H("#cfeaff");
            case "slippers": return H("#ffe0ec");
            case "spray": return H("#d9f5e6");
            case "tongs": return H("#e7e0ff");
            case "treat": return H("#ffe9c8");
            default: return new Color(0f, 0f, 0f, 0f);
        }
    }

    public override void _Draw()
    {
        s = Mathf.Min(Size.X, Size.Y);
        o = new Vector2((Size.X - s) / 2f, (Size.Y - s) / 2f);
        Color bg = BgFor(Key);
        if (bg.A > 0f)
        {
            var sb = new StyleBoxFlat(); sb.BgColor = bg; sb.SetCornerRadiusAll((int)(s * 0.2f));
            DrawStyleBox(sb, new Rect2(o, new Vector2(s, s)));
        }
        Color brown = H("#8a5a35"), steel = H("#9aa7b5"), dark = H("#7d8996"), white = Colors.White;
        switch (Key)
        {
            case "lvl1":   // sofa
                R(0.2f, 0.33f, 0.6f, 0.27f, H("#b94a43"));
                R(0.14f, 0.55f, 0.72f, 0.2f, H("#d9695e"));
                R(0.08f, 0.42f, 0.14f, 0.33f, H("#c0584e"));
                R(0.78f, 0.42f, 0.14f, 0.33f, H("#c0584e"));
                R(0.16f, 0.75f, 0.06f, 0.07f, brown); R(0.78f, 0.75f, 0.06f, 0.07f, brown);
                break;
            case "lvl2":   // tree in the garden
                R(0.45f, 0.52f, 0.1f, 0.33f, brown);
                C(0.5f, 0.36f, 0.2f, H("#3f9b4a")); C(0.35f, 0.5f, 0.14f, H("#4aa955")); C(0.65f, 0.5f, 0.14f, H("#4aa955"));
                R(0.1f, 0.84f, 0.8f, 0.07f, H("#6ec06a"));
                break;
            case "lvl3":   // cooking pot with steam
                R(0.25f, 0.46f, 0.5f, 0.32f, steel); R(0.2f, 0.42f, 0.6f, 0.07f, dark); R(0.45f, 0.35f, 0.1f, 0.07f, dark);
                R(0.14f, 0.52f, 0.1f, 0.06f, dark); R(0.76f, 0.52f, 0.1f, 0.06f, dark);
                L(0.4f, 0.3f, 0.43f, 0.16f, 0.03f, white); L(0.58f, 0.3f, 0.55f, 0.16f, 0.03f, white);
                break;
            case "lvl4":   // white glove (the inspection)
                R(0.3f, 0.45f, 0.4f, 0.3f, white);
                for (int i = 0; i < 4; i++) R(0.3f + i * 0.105f, 0.24f, 0.09f, 0.24f, white);
                Poly(white, 0.3f, 0.6f, 0.15f, 0.5f, 0.12f, 0.58f, 0.3f, 0.72f);
                R(0.28f, 0.75f, 0.44f, 0.1f, H("#6a5aa0"));
                break;
            case "shovel2": case "shovel3":
                L(0.36f, 0.14f, 0.52f, 0.66f, 0.07f, brown);
                R(0.28f, 0.1f, 0.2f, 0.05f, brown);
                Poly(steel, 0.42f, 0.62f, 0.66f, 0.6f, 0.72f, 0.84f, 0.5f, 0.9f);
                DrawString(ThemeDB.FallbackFont, V(0.62f, 0.4f), Key == "shovel2" ? "x2" : "x3", HorizontalAlignment.Left, -1f, Mathf.Max(8, (int)(s * 0.28f)), H("#7a4cc2"));
                break;
            case "bucket":
                Poly(H("#5aa0d8"), 0.28f, 0.4f, 0.72f, 0.4f, 0.66f, 0.84f, 0.34f, 0.84f);
                R(0.26f, 0.35f, 0.48f, 0.07f, H("#3f7fb5"));
                L(0.3f, 0.38f, 0.5f, 0.18f, 0.03f, dark); L(0.5f, 0.18f, 0.7f, 0.38f, 0.03f, dark);
                break;
            case "slippers":
                C(0.3f, 0.62f, 0.17f, H("#ff8fb1")); C(0.68f, 0.62f, 0.17f, H("#ff8fb1"));
                C(0.3f, 0.56f, 0.09f, H("#fff0e0")); C(0.68f, 0.56f, 0.09f, H("#fff0e0"));
                break;
            case "spray":
                R(0.38f, 0.46f, 0.24f, 0.4f, H("#5fc9a0")); R(0.44f, 0.33f, 0.12f, 0.14f, H("#3b8f6e")); R(0.38f, 0.26f, 0.28f, 0.08f, H("#3b8f6e"));
                R(0.66f, 0.27f, 0.1f, 0.05f, dark);
                C(0.84f, 0.22f, 0.03f, white); C(0.9f, 0.3f, 0.025f, white); C(0.84f, 0.34f, 0.02f, white);
                break;
            case "tongs":
                L(0.3f, 0.18f, 0.6f, 0.78f, 0.07f, H("#8f9aa8")); L(0.7f, 0.18f, 0.4f, 0.78f, 0.07f, H("#8f9aa8"));
                C(0.5f, 0.86f, 0.07f, H("#c8ff2e"));
                break;
            case "mop2":
                L(0.58f, 0.12f, 0.46f, 0.62f, 0.05f, brown);
                R(0.28f, 0.62f, 0.4f, 0.1f, dark);
                for (int i = 0; i < 5; i++) R(0.3f + i * 0.075f, 0.72f, 0.05f, 0.16f, H("#f2f6ff"));
                break;
            case "hose":
                Arc(0.4f, 0.55f, 0.2f, 0f, Mathf.Tau, 0.07f, H("#e07a3a")); Arc(0.4f, 0.55f, 0.11f, 0f, Mathf.Tau, 0.05f, H("#e07a3a"));
                R(0.6f, 0.5f, 0.2f, 0.1f, dark);
                C(0.88f, 0.46f, 0.03f, white); C(0.9f, 0.54f, 0.03f, white); C(0.87f, 0.62f, 0.03f, white);
                break;
            case "treat":  // dog bone
                R(0.26f, 0.45f, 0.48f, 0.1f, H("#f3d9a4"));
                C(0.26f, 0.43f, 0.07f, H("#f3d9a4")); C(0.26f, 0.57f, 0.07f, H("#f3d9a4"));
                C(0.74f, 0.43f, 0.07f, H("#f3d9a4")); C(0.74f, 0.57f, 0.07f, H("#f3d9a4"));
                break;
            case "coin":
                C(0.5f, 0.5f, 0.42f, H("#e0a21a")); C(0.5f, 0.5f, 0.34f, H("#ffd23f"));
                Arc(0.5f, 0.5f, 0.22f, 0f, Mathf.Tau, 0.05f, H("#e0a21a"));
                break;
            case "lock":
                Arc(0.5f, 0.45f, 0.17f, Mathf.Pi, Mathf.Tau, 0.07f, dark);
                R(0.28f, 0.45f, 0.44f, 0.38f, H("#a5a1b8")); C(0.5f, 0.62f, 0.05f, H("#5b5775"));
                break;
        }
    }
}

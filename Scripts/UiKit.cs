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
        get { var t = ThemeDB.GetProjectTheme(); return t != null && t.HasStylebox("normal", "ButtonGold") && t.HasStylebox("panel", "PanelDark") && t.HasStylebox("panel", "PanelSide"); }
    }

    static bool themeLogged;
    // prints once, at startup, which look is in use (see the Output panel)
    public static void LogTheme()
    {
        if (themeLogged) return;
        themeLogged = true;
        ApplyFont();
        if (ThemeOk) GD.Print("UiKit: theme Themes/tidyup.tres is active");
        else GD.PrintErr("UiKit: Themes/tidyup.tres did not load (missing or invalid), using the look built in code");
    }

    // the menu font: drop any font at res://fonts/Poppins-Bold.ttf (shipped with the project) and it becomes the theme's default font
    static void ApplyFont()
    {
        const string path = "res://fonts/Poppins-Bold.ttf";
        if (!ResourceLoader.Exists(path)) return;
        var f = GD.Load<Font>(path);
        var t = ThemeDB.GetProjectTheme();
        if (f != null && t != null) t.DefaultFont = f;
    }

    // the colours the old bg keys map to now (Star Birds inspired: chunky blue buttons), used by the code fallback
    static readonly Color[] NewColors =
    {
        new Color(0.29f, 0.49f, 0.94f), new Color(0.96f, 0.62f, 0.11f), new Color(0.29f, 0.49f, 0.94f), new Color(0.29f, 0.49f, 0.94f),
        new Color(0.94f, 0.31f, 0.42f), new Color(0.23f, 0.33f, 0.84f), new Color(0.1f, 0.78f, 0.63f), new Color(0.23f, 0.08f, 0.72f),
        new Color(0.29f, 0.49f, 0.94f), new Color(0.16f, 0.06f, 0.53f), new Color(0.07f, 0.66f, 0.54f), new Color(0.16f, 0.06f, 0.53f)
    };
    static Color Remap(Color bg) { for (int i = 0; i < VariantColors.Length; i++) if (VariantColors[i].IsEqualApprox(bg)) return NewColors[i]; return bg; }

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
        else p.AddThemeStyleboxOverride("panel", UiFallback.PanelStyle(light));
    }

    // a panel by its theme variation name (PanelSide, PanelInner, PanelList, Pill, PanelCap, ...), or the code style as the fallback
    public static void Panel(PanelContainer p, string variation)
    {
        if (ThemeOk) p.ThemeTypeVariation = variation;
        else p.AddThemeStyleboxOverride("panel", UiFallback.NamedPanel(variation));
    }

    // change the colour of a button after the fact (locked / current / owned states): a theme variation, or the code style
    public static void Recolor(Button b, string variation, Color fallbackBg, int radius)
    {
        if (ThemeOk) b.ThemeTypeVariation = variation;
        else UiFallback.ApplyStyles(b, Remap(fallbackBg), radius);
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
            UiFallback.ButtonLook(b, Remap(bg), Colors.White, radius);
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
        if (!ThemeOk) UiFallback.SliderLook(s);      // with the theme, the HSlider styles come from Themes/tidyup.tres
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

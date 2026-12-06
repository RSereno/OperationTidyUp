using Godot;

// The UI look built in code. UiKit uses these only when Themes/tidyup.tres is missing or did not load, so the menus keep working.
// The theme file is the place to change the look; keep these in step with it if you want the fallback to match.
public static class UiFallback
{
    // the rounded panel behind a page of buttons (dark = purple on the 3D backdrop, light = cream on the golden victory screen)
    public static StyleBoxFlat PanelStyle(bool light = false)
    {
        var s = new StyleBoxFlat();
        s.BgColor = light ? new Color(1f, 0.97f, 0.88f, 0.94f) : new Color(0.29f, 0.04f, 0.85f);
        s.BorderColor = light ? new Color(0.45f, 0.35f, 0.65f) : new Color(0.2f, 0.02f, 0.63f);
        if (light) s.SetBorderWidthAll(3); else s.BorderWidthBottom = 6;
        s.SetCornerRadiusAll(26);
        s.ContentMarginLeft = 26f; s.ContentMarginRight = 26f; s.ContentMarginTop = 20f; s.ContentMarginBottom = 20f;
        s.ShadowSize = 18; s.ShadowColor = new Color(0f, 0f, 0f, 0.35f); s.ShadowOffset = new Vector2(0f, 6f);
        return s;
    }

    // the other panels of the theme (side bar, inner button panel, dark list, title pill, caption)
    public static StyleBoxFlat NamedPanel(string name)
    {
        var s = new StyleBoxFlat();
        switch (name)
        {
            case "PanelSide": s.BgColor = new Color(0.27f, 0f, 0.84f); s.BorderWidthRight = 6; s.BorderColor = new Color(0.45f, 0.53f, 1f); s.ContentMarginLeft = 28f; s.ContentMarginRight = 28f; s.ContentMarginTop = 24f; s.ContentMarginBottom = 24f; break;
            case "PanelInner": s.BgColor = new Color(0.33f, 0.09f, 0.91f); s.SetCornerRadiusAll(30); s.SetContentMarginAll(22f); break;
            case "PanelPhone": s.BgColor = new Color(0.09f, 0.07f, 0.23f); s.SetCornerRadiusAll(46); s.SetBorderWidthAll(10); s.BorderColor = new Color(0.03f, 0.02f, 0.1f); s.ContentMarginLeft = 18f; s.ContentMarginRight = 18f; s.ContentMarginTop = 16f; s.ContentMarginBottom = 16f; break;
            case "PanelList": s.BgColor = new Color(0.1f, 0.03f, 0.44f); s.SetCornerRadiusAll(26); s.SetContentMarginAll(14f); break;
            case "Pill": s.BgColor = new Color(0.21f, 0.03f, 0.69f); s.SetCornerRadiusAll(22); s.ContentMarginLeft = 28f; s.ContentMarginRight = 28f; s.ContentMarginTop = 6f; s.ContentMarginBottom = 6f; break;
            case "PanelCap": s.BgColor = new Color(0.07f, 0.02f, 0.3f, 0.82f); s.SetCornerRadiusAll(22); s.ContentMarginLeft = 22f; s.ContentMarginRight = 22f; s.ContentMarginTop = 12f; s.ContentMarginBottom = 12f; break;
            default: return PanelStyle(false);
        }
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
            sb.BorderWidthBottom = st == "pressed" ? 1 : 6;
            sb.ContentMarginLeft = 16f; sb.ContentMarginRight = 16f; sb.ContentMarginTop = 6f; sb.ContentMarginBottom = st == "pressed" ? 6f : 8f;
            if (st == "focus")
            {
                sb.BgColor = new Color(0f, 0f, 0f, 0f);
                sb.SetBorderWidthAll(3); sb.BorderColor = Colors.White;
            }
            b.AddThemeStyleboxOverride(st, sb);
        }
    }


    // font colours and states of a button
    public static void ButtonLook(Button b, Color bg, Color fg, int radius)
    {
        b.AddThemeColorOverride("font_color", fg);
        b.AddThemeColorOverride("font_hover_color", fg);
        b.AddThemeColorOverride("font_pressed_color", fg);
        b.AddThemeColorOverride("font_focus_color", fg);
        b.AddThemeColorOverride("font_disabled_color", new Color(fg.R, fg.G, fg.B, 0.5f));
        ApplyStyles(b, bg, radius);
    }

    public static void SliderLook(HSlider s)
    {
        var track = new StyleBoxFlat(); track.BgColor = new Color(1f, 1f, 1f, 0.25f); track.SetCornerRadiusAll(6);
        track.ContentMarginTop = 5f; track.ContentMarginBottom = 5f;
        var fill = new StyleBoxFlat(); fill.BgColor = new Color(0.29f, 0.49f, 0.94f); fill.SetCornerRadiusAll(6);
        fill.ContentMarginTop = 5f; fill.ContentMarginBottom = 5f;
        s.AddThemeStyleboxOverride("slider", track);
        s.AddThemeStyleboxOverride("grabber_area", fill);
        s.AddThemeStyleboxOverride("grabber_area_highlight", fill);
    }

    public static void ScrollBarLook(ScrollBar sb)
    {
        var grab = new StyleBoxFlat(); grab.BgColor = new Color(0.29f, 0.49f, 0.94f); grab.SetCornerRadiusAll(10);
        var grabHi = new StyleBoxFlat(); grabHi.BgColor = new Color(0.5f, 0.64f, 1f); grabHi.SetCornerRadiusAll(10);
        var track = new StyleBoxFlat(); track.BgColor = new Color(1f, 1f, 1f, 0.12f); track.SetCornerRadiusAll(10);
        sb.AddThemeStyleboxOverride("grabber", grab); sb.AddThemeStyleboxOverride("grabber_highlight", grabHi);
        sb.AddThemeStyleboxOverride("grabber_pressed", grabHi); sb.AddThemeStyleboxOverride("scroll", track);
    }
}

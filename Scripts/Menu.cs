using Godot;
using System.Collections.Generic;

// Main menu shown over a slow camera pan of the level: Play (level select), Continue, How to play, Settings, Quit.
// Also used on its own as the shop (opened from the pause menu or the end-of-level screen).
public partial class MainMenu : CanvasLayer
{
    sealed class ShopRow { public Button Btn; public CenterContainer Slot; public Label Name, Desc, Price; public Control Coin; }
    sealed class LevelCard { public Button Btn; public CenterContainer Slot; public Label Name, Stat; }

    Main g;
    Control root;
    PanelContainer panel;
    VBoxContainer pageMain, pageLevels, pageSettings, pageShop, pageHow;
    Label howTitleL, howP1, howP2, howCtl, levelsT, settingsT;
    Button howBtn, back4;
    Label coinsL;
    Button shopBtn, back3;
    Label titleL, subL;
    Button playBtn, levelsBtn, settingsBtn, quitBtn;
    Button langBtn, musicBtn, sfxBtn, miniBtn, back1, back2;
    GridContainer levelGrid;
    readonly List<LevelCard> cards = new List<LevelCard>();
    readonly List<ShopRow> rows = new List<ShopRow>();
    readonly Dictionary<Button, float> wideW = new Dictionary<Button, float>();
    static readonly Color Ink = UiKit.Ink;
    const float ScrollBarW = 28f;

    ScrollContainer shopScroll, settingsScroll;
    readonly List<HSlider> sliders = new List<HSlider>();
    Control gapC;
    bool shopOnly;
    int page;
    int dragId = -1; float dragDist; bool suppressBuy;   // touch scrolling of the shop list

    public void Init(Main game, bool shopOnlyMode = false)
    {
        g = game; shopOnly = shopOnlyMode;
        UiKit.Sound = g.Audio;
        Layer = 20;
        root = new Control();
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Stop;
        AddChild(root);

        var shade = new ColorRect(); shade.Color = new Color(0.16f, 0.1f, 0.26f, 0.38f);
        shade.SetAnchorsPreset(Control.LayoutPreset.FullRect); shade.MouseFilter = Control.MouseFilterEnum.Ignore;
        root.AddChild(shade);

        var cc = new CenterContainer(); cc.SetAnchorsPreset(Control.LayoutPreset.FullRect); cc.MouseFilter = Control.MouseFilterEnum.Ignore;
        root.AddChild(cc);
        var col = new VBoxContainer(); col.AddThemeConstantOverride("separation", 10); col.MouseFilter = Control.MouseFilterEnum.Ignore; cc.AddChild(col);

        titleL = Lbl(col, 54, UiKit.Gold); titleL.AddThemeConstantOverride("outline_size", 14);
        subL = Lbl(col, 26, Colors.White); subL.AddThemeConstantOverride("outline_size", 10);
        gapC = new Control(); gapC.CustomMinimumSize = new Vector2(0f, 10f); gapC.MouseFilter = Control.MouseFilterEnum.Ignore; col.AddChild(gapC);

        panel = new PanelContainer();
        panel.AddThemeStyleboxOverride("panel", UiKit.PanelStyle());
        col.AddChild(panel);

        pageMain = Page(panel); pageLevels = Page(panel); pageShop = Page(panel); pageHow = Page(panel);
        // settings can be taller than a short phone screen, so it lives in a scroll container
        settingsScroll = new ScrollContainer(); settingsScroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled; panel.AddChild(settingsScroll);
        pageSettings = Page(settingsScroll); pageSettings.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

        // ---- main page
        playBtn = Btn(pageMain, new Color(1f, 0.84f, 0.42f), 26, 300f, 60f, () => Show(1));                    // Play -> level select
        levelsBtn = Btn(pageMain, new Color(0.8f, 0.9f, 1f), 20, 300f, 48f, () => g.PlayLevel(Save.Unlocked)); // Continue -> latest unlocked level
        shopBtn = new Button();                                                                                 // the shop is only reachable from the pause / end-of-level screens
        howBtn = Btn(pageMain, new Color(0.8f, 0.9f, 1f), 20, 300f, 48f, () => Show(4));
        settingsBtn = Btn(pageMain, Colors.White, 20, 300f, 48f, () => Show(2));
        quitBtn = Btn(pageMain, new Color(1f, 0.78f, 0.82f), 18, 300f, 42f, () => g.GetTree().Quit());
        quitBtn.Visible = OS.GetName() != "Android" && OS.GetName() != "iOS";

        // ---- level select: one card per level
        levelsT = Lbl(pageLevels, 30, UiKit.Gold); levelsT.AddThemeConstantOverride("outline_size", 10);
        levelGrid = new GridContainer(); levelGrid.Columns = 2;
        levelGrid.AddThemeConstantOverride("h_separation", 12); levelGrid.AddThemeConstantOverride("v_separation", 12);
        levelGrid.MouseFilter = Control.MouseFilterEnum.Ignore;
        pageLevels.AddChild(levelGrid);
        for (int n = 1; n <= Cfg.MaxLevel; n++)
        {
            int lv = n;
            var lc = new LevelCard();
            lc.Btn = new Button();
            lc.Btn.CustomMinimumSize = new Vector2(340f, 100f);
            UiKit.StyleButton(lc.Btn, new Color(1f, 0.96f, 0.88f), Ink, 18, true, 18);
            lc.Btn.Pressed += () => { if (lv <= Save.Unlocked) g.PlayLevel(lv); };
            levelGrid.AddChild(lc.Btn);
            var mc = new MarginContainer(); mc.SetAnchorsPreset(Control.LayoutPreset.FullRect); mc.MouseFilter = Control.MouseFilterEnum.Ignore;
            foreach (var side in new[] { "margin_left", "margin_right", "margin_top", "margin_bottom" }) mc.AddThemeConstantOverride(side, 10);
            lc.Btn.AddChild(mc);
            var hb = new HBoxContainer(); hb.AddThemeConstantOverride("separation", 12); hb.MouseFilter = Control.MouseFilterEnum.Ignore; mc.AddChild(hb);
            lc.Slot = new CenterContainer(); lc.Slot.CustomMinimumSize = new Vector2(80f, 80f); lc.Slot.MouseFilter = Control.MouseFilterEnum.Ignore; hb.AddChild(lc.Slot);
            var vb = new VBoxContainer(); vb.Alignment = BoxContainer.AlignmentMode.Center; vb.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill; vb.MouseFilter = Control.MouseFilterEnum.Ignore; hb.AddChild(vb);
            lc.Name = Lbl(vb, 19, Ink); lc.Name.HorizontalAlignment = HorizontalAlignment.Left; lc.Name.AutowrapMode = TextServer.AutowrapMode.WordSmart; lc.Name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            lc.Name.RemoveThemeColorOverride("font_outline_color");
            lc.Stat = Lbl(vb, 14, new Color(0.45f, 0.38f, 0.6f)); lc.Stat.HorizontalAlignment = HorizontalAlignment.Left;
            lc.Stat.RemoveThemeColorOverride("font_outline_color");
            cards.Add(lc);
        }
        back1 = Btn(pageLevels, new Color(0.9f, 0.9f, 0.95f), 18, 340f, 42f, () => Show(0));

        // ---- shop
        var hdr = new HBoxContainer(); hdr.Alignment = BoxContainer.AlignmentMode.Center; hdr.AddThemeConstantOverride("separation", 8); hdr.MouseFilter = Control.MouseFilterEnum.Ignore;
        pageShop.AddChild(hdr);
        hdr.AddChild(UiKit.Icon("coin", 34f));
        coinsL = Lbl(hdr, 26, UiKit.Gold); coinsL.AddThemeConstantOverride("outline_size", 10);
        shopScroll = new ScrollContainer();
        shopScroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
        shopScroll.CustomMinimumSize = new Vector2(450f, 300f);
        pageShop.AddChild(shopScroll);
        // a fat, easy to grab scroll bar (the default one is a few pixels wide)
        var vsb = shopScroll.GetVScrollBar();
        vsb.CustomMinimumSize = new Vector2(ScrollBarW, 0f);
        var grab = new StyleBoxFlat(); grab.BgColor = new Color(1f, 0.84f, 0.42f, 0.95f); grab.SetCornerRadiusAll(10);
        var grabHi = new StyleBoxFlat(); grabHi.BgColor = new Color(1f, 0.92f, 0.62f); grabHi.SetCornerRadiusAll(10);
        var track = new StyleBoxFlat(); track.BgColor = new Color(1f, 1f, 1f, 0.12f); track.SetCornerRadiusAll(10);
        vsb.AddThemeStyleboxOverride("grabber", grab); vsb.AddThemeStyleboxOverride("grabber_highlight", grabHi);
        vsb.AddThemeStyleboxOverride("grabber_pressed", grabHi); vsb.AddThemeStyleboxOverride("scroll", track);
        var shopList = new VBoxContainer(); shopList.AddThemeConstantOverride("separation", 8);
        shopList.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        shopScroll.AddChild(shopList);
        for (int i = 0; i < Shop.Items.Length; i++)
        {
            var it = Shop.Items[i];
            var r = new ShopRow();
            r.Btn = new Button();
            r.Btn.CustomMinimumSize = new Vector2(420f, 84f);
            UiKit.StyleButton(r.Btn, new Color(1f, 0.96f, 0.88f), Ink, 17, true, 16);
            r.Btn.Pressed += () => { if (suppressBuy) return; if (Shop.Buy(it)) { if (g.Audio != null) g.Audio.Ding(); Relabel(); } };
            shopList.AddChild(r.Btn);
            var mc = new MarginContainer(); mc.SetAnchorsPreset(Control.LayoutPreset.FullRect); mc.MouseFilter = Control.MouseFilterEnum.Ignore;
            foreach (var side in new[] { "margin_left", "margin_right", "margin_top", "margin_bottom" }) mc.AddThemeConstantOverride(side, 8);
            r.Btn.AddChild(mc);
            var hb = new HBoxContainer(); hb.AddThemeConstantOverride("separation", 10); hb.MouseFilter = Control.MouseFilterEnum.Ignore; mc.AddChild(hb);
            r.Slot = new CenterContainer(); r.Slot.CustomMinimumSize = new Vector2(64f, 64f); r.Slot.MouseFilter = Control.MouseFilterEnum.Ignore; hb.AddChild(r.Slot);
            r.Slot.AddChild(UiKit.Icon(it.Id, 60f));
            var vb = new VBoxContainer(); vb.Alignment = BoxContainer.AlignmentMode.Center; vb.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill; vb.MouseFilter = Control.MouseFilterEnum.Ignore; hb.AddChild(vb);
            r.Name = Lbl(vb, 17, Ink); r.Name.HorizontalAlignment = HorizontalAlignment.Left; r.Name.RemoveThemeColorOverride("font_outline_color");
            r.Desc = Lbl(vb, 13, new Color(0.4f, 0.33f, 0.55f)); r.Desc.HorizontalAlignment = HorizontalAlignment.Left;
            r.Desc.AutowrapMode = TextServer.AutowrapMode.WordSmart; r.Desc.CustomMinimumSize = new Vector2(220f, 0f); r.Desc.RemoveThemeColorOverride("font_outline_color");
            var pb = new HBoxContainer(); pb.AddThemeConstantOverride("separation", 4); pb.Alignment = BoxContainer.AlignmentMode.End; pb.CustomMinimumSize = new Vector2(84f, 0f); pb.MouseFilter = Control.MouseFilterEnum.Ignore; hb.AddChild(pb);
            r.Coin = UiKit.Icon("coin", 22f); pb.AddChild(r.Coin);
            r.Price = Lbl(pb, 16, Ink); r.Price.RemoveThemeColorOverride("font_outline_color");
            rows.Add(r);
        }
        back3 = Btn(pageShop, new Color(0.9f, 0.9f, 0.95f), 18, 420f, 42f, () => { if (shopOnly) Close(); else Show(0); });

        // ---- how to play
        howTitleL = Lbl(pageHow, 30, UiKit.Gold); howTitleL.AddThemeConstantOverride("outline_size", 10);
        howP1 = Lbl(pageHow, 16, Colors.White); howP2 = Lbl(pageHow, 16, Colors.White); howCtl = Lbl(pageHow, 15, new Color(1f, 0.93f, 0.7f));
        foreach (var l in new[] { howP1, howP2, howCtl }) { l.AutowrapMode = TextServer.AutowrapMode.WordSmart; l.CustomMinimumSize = new Vector2(560f, 0f); l.AddThemeConstantOverride("outline_size", 6); }
        back4 = Btn(pageHow, new Color(0.9f, 0.9f, 0.95f), 18, 340f, 42f, () => Show(0));

        // ---- settings
        settingsT = Lbl(pageSettings, 30, UiKit.Gold); settingsT.AddThemeConstantOverride("outline_size", 10);
        langBtn = Btn(pageSettings, Colors.White, 18, 340f, 46f, () => Loc.Toggle());
        musicBtn = Btn(pageSettings, Colors.White, 18, 340f, 46f, () => { if (g.Audio != null) g.Audio.ToggleMusic(); Relabel(); });
        sliders.Add(UiKit.Slider(pageSettings, 340f, g.Audio != null ? g.Audio.MusicVol : 1f, v => { if (g.Audio != null) g.Audio.SetMusicVol(v); }, () => { if (g.Audio != null) g.Audio.StoreVolumes(); }));
        sfxBtn = Btn(pageSettings, Colors.White, 18, 340f, 46f, () => { if (g.Audio != null) g.Audio.ToggleSfx(); Relabel(); });
        sliders.Add(UiKit.Slider(pageSettings, 340f, g.Audio != null ? g.Audio.SfxVol : 1f, v => { if (g.Audio != null) g.Audio.SetSfxVol(v); }, () => { if (g.Audio != null) { g.Audio.StoreVolumes(); g.Audio.Click(); } }));
        miniBtn = Btn(pageSettings, Colors.White, 18, 340f, 46f, () => { g.ShowMinimap = !g.ShowMinimap; Save.Minimap = g.ShowMinimap; Save.Store(); Relabel(); });
        back2 = Btn(pageSettings, new Color(0.9f, 0.9f, 0.95f), 18, 340f, 42f, () => Show(0));

        // the title breathes a little
        titleL.Resized += () => titleL.PivotOffset = titleL.Size / 2f;
        var tw = CreateTween(); tw.SetLoops();
        tw.TweenProperty(titleL, "scale", new Vector2(1.03f, 1.03f), 1.5).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tw.TweenProperty(titleL, "scale", Vector2.One, 1.5).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);

        Loc.Changed += Relabel;
        g.GetViewport().SizeChanged += Fit;
        Show(shopOnly ? 3 : 0);
        Relabel();
        if (g.Ui != null) g.Ui.Visible = false;
    }

    // drag anywhere on the shop list to scroll it (the rows are buttons, which swallow the drag otherwise).
    // A drag never counts as a tap on an item, so nothing gets bought by accident.
    public override void _Input(InputEvent e)
    {
        if (page != 3 || shopScroll == null || !shopScroll.IsVisibleInTree()) { dragId = -1; return; }
        if (e is InputEventScreenTouch t)
        {
            if (t.Pressed)
            {
                suppressBuy = false; dragDist = 0f;
                Rect2 r = shopScroll.GetGlobalRect();
                dragId = (r.HasPoint(t.Position) && t.Position.X < r.End.X - ScrollBarW - 4f) ? t.Index : -1;
            }
            else if (t.Index == dragId) dragId = -1;
        }
        else if (e is InputEventScreenDrag d && d.Index == dragId)
        {
            dragDist += Mathf.Abs(d.Relative.Y);
            if (dragDist > 10f)
            {
                suppressBuy = true;
                shopScroll.ScrollVertical -= Mathf.RoundToInt(d.Relative.Y);
            }
        }
    }

    public override void _ExitTree()
    {
        Loc.Changed -= Relabel;
        if (g != null && GodotObject.IsInstanceValid(g)) { var vp = g.GetViewport(); if (vp != null) vp.SizeChanged -= Fit; }
    }

    public void Close()
    {
        if (g.Ui != null) g.Ui.Visible = true;
        QueueFree();
    }

    // sizes that depend on the screen: narrow phones and short landscape screens
    void Fit()
    {
        if (g == null || root == null) return;
        Vector2 v = g.GetViewport().GetVisibleRect().Size;
        bool compact = v.Y < 560f;
        titleL.AddThemeFontSizeOverride("font_size", compact ? 34 : 54);
        subL.AddThemeFontSizeOverride("font_size", compact ? 18 : 26);
        subL.Visible = page == 0 && !compact;
        foreach (var kv in wideW) kv.Key.CustomMinimumSize = new Vector2(Mathf.Min(kv.Value, v.X - 100f), kv.Key.CustomMinimumSize.Y);

        int cols = v.X >= 760f ? 2 : 1;
        levelGrid.Columns = cols;
        float cardW = Mathf.Clamp((v.X - 120f) / cols - 12f, 230f, 380f);
        foreach (var lc in cards) lc.Btn.CustomMinimumSize = new Vector2(cardW, compact ? 84f : 100f);

        float rowW = Mathf.Min(450f, v.X - 100f);
        foreach (var r in rows) { r.Btn.CustomMinimumSize = new Vector2(rowW, 84f); r.Desc.CustomMinimumSize = new Vector2(Mathf.Max(100f, rowW - 64f - 84f - 60f), 0f); }
        shopScroll.CustomMinimumSize = new Vector2(rowW + 16f, Mathf.Clamp(v.Y - 200f, 130f, 430f));
        float sw = Mathf.Min(340f, v.X - 100f);
        foreach (var sl in sliders) sl.CustomMinimumSize = new Vector2(sw, 32f);
        levelsT.Visible = !compact; settingsT.Visible = !compact;
        settingsScroll.CustomMinimumSize = new Vector2(sw + 8f, Mathf.Min(pageSettings.GetCombinedMinimumSize().Y, v.Y - 110f));
        float tw = Mathf.Min(560f, v.X - 110f);
        foreach (var l in new[] { howP1, howP2, howCtl }) l.CustomMinimumSize = new Vector2(tw, 0f);
    }

    void Show(int p)
    {
        page = p;
        var pages = new Control[] { pageMain, pageLevels, settingsScroll, pageShop, pageHow };
        for (int i = 0; i < pages.Length; i++) pages[i].Visible = i == p;
        titleL.Visible = p == 0; gapC.Visible = p == 0;
        Fit();
        Relabel();
        var shown = pages[p];
        shown.Modulate = new Color(1f, 1f, 1f, 0f);
        var tw = shown.CreateTween();
        tw.TweenProperty(shown, "modulate", Colors.White, 0.18);
        if (g.IsTouch) return;
        Button first = null;
        if (p == 0) first = playBtn;
        else if (p == 1) first = cards[Mathf.Clamp(Save.Unlocked, 1, cards.Count) - 1].Btn;
        else if (p == 2) first = langBtn;
        else if (p == 3) { first = back3; foreach (var r in rows) if (!r.Btn.Disabled) { first = r.Btn; break; } }
        else first = back4;
        if (first != null) first.CallDeferred(Control.MethodName.GrabFocus);
    }

    void Relabel()
    {
        if (g == null) return;
        titleL.Text = Loc.T("ov_title");
        subL.Text = Loc.T("ov_sub");
        playBtn.Text = Loc.T("menu_play");
        levelsBtn.Text = Loc.T("menu_continue") + "  ·  " + Loc.T("lvl_name" + Save.Unlocked);
        settingsBtn.Text = Loc.T("menu_settings");
        howBtn.Text = Loc.T("how_title"); howTitleL.Text = Loc.T("how_title"); back4.Text = Loc.T("menu_back");
        howP1.Text = Loc.T("p1"); howP2.Text = Loc.T("p2"); howCtl.Text = Loc.T(g.IsTouch ? "touch" : "desk");
        levelsT.Text = Loc.T("menu_levels"); settingsT.Text = Loc.T("menu_settings");
        coinsL.Text = Loc.T("shop_title", ("n", Save.Coins.ToString()));
        back3.Text = Loc.T("menu_back");
        for (int i = 0; i < rows.Count; i++)
        {
            var it = Shop.Items[i]; var r = rows[i];
            bool owned = Shop.Has(it.Id), avail = Shop.Available(it), afford = Save.Coins >= it.Price;
            r.Name.Text = Loc.T("item_" + it.Id);
            r.Desc.Text = Loc.T("item_" + it.Id + "_d");
            r.Price.Text = owned ? Loc.T("shop_owned") : (avail ? it.Price.ToString() : Loc.T("shop_locked", ("n", it.Unlock.ToString())));
            r.Price.AddThemeColorOverride("font_color", owned ? new Color(0.2f, 0.55f, 0.3f) : (avail && !afford ? new Color(0.75f, 0.25f, 0.3f) : Ink));
            r.Coin.Visible = !owned && avail;
            r.Btn.Disabled = !Shop.CanBuy(it);
            UiKit.ApplyStyles(r.Btn, owned ? new Color(0.82f, 0.95f, 0.84f) : (avail ? new Color(1f, 0.96f, 0.88f) : new Color(0.84f, 0.82f, 0.9f)), 16);
        }
        quitBtn.Text = Loc.T("menu_quit");
        back1.Text = Loc.T("menu_back"); back2.Text = Loc.T("menu_back");
        for (int i = 0; i < cards.Count; i++)
        {
            var lc = cards[i]; int n = i + 1;
            bool open = n <= Save.Unlocked, cur = n == Save.Unlocked;
            foreach (Node ch in lc.Slot.GetChildren()) { lc.Slot.RemoveChild(ch); ch.QueueFree(); }
            lc.Slot.AddChild(UiKit.Icon(open ? "lvl" + n : "lock", 76f));
            lc.Name.Text = n + " · " + Loc.T("lvl_name" + n);
            lc.Stat.Text = !open ? Loc.T("lvl_locked") : (cur ? Loc.T("lvl_ready") : Loc.T("lvl_done"));
            lc.Btn.Disabled = !open;
            UiKit.ApplyStyles(lc.Btn, !open ? new Color(0.78f, 0.76f, 0.86f) : (cur ? new Color(1f, 0.9f, 0.55f) : new Color(1f, 0.96f, 0.88f)), 18);
        }
        langBtn.Text = Loc.T("langBtn");
        musicBtn.Text = Loc.T(g.Audio != null && g.Audio.MusicMuted ? "music_off" : "music_on");
        sfxBtn.Text = Loc.T(g.Audio != null && g.Audio.SfxMuted ? "sfx_off" : "sfx_on");
        miniBtn.Text = Loc.T(g.ShowMinimap ? "mm_on" : "mm_off");
    }

    static Label Lbl(Node parent, int size, Color c)
    {
        var l = new Label();
        l.HorizontalAlignment = HorizontalAlignment.Center;
        l.AddThemeFontSizeOverride("font_size", size);
        l.AddThemeColorOverride("font_color", c);
        l.AddThemeColorOverride("font_outline_color", new Color(0.36f, 0.29f, 0.49f));
        l.MouseFilter = Control.MouseFilterEnum.Ignore;
        parent.AddChild(l);
        return l;
    }

    static VBoxContainer Page(Node parent)
    {
        var v = new VBoxContainer(); v.AddThemeConstantOverride("separation", 10); v.Alignment = BoxContainer.AlignmentMode.Center;
        parent.AddChild(v);
        return v;
    }

    Button Btn(Node parent, Color bg, int size, float w, float h, System.Action onPress)
    {
        var b = new Button();
        b.CustomMinimumSize = new Vector2(w, h);
        UiKit.StyleButton(b, bg, Ink, size, true, 14);
        b.Pressed += onPress;
        wideW[b] = w;
        parent.AddChild(b);
        return b;
    }
}

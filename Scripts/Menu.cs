using Godot;
using System.Collections.Generic;

// Main menu shown over a slow camera pan of the level: Play (level select), Continue, How to play, Settings, Quit.
// Also used on its own as the shop (opened from the pause menu or the end-of-level screen).
public partial class MainMenu : CanvasLayer
{
    const string CardScene = "res://Scenes/LevelCard.tscn", RowScene = "res://Scenes/ShopRow.tscn";

    Main g;
    Control root;
    PanelContainer panel, side;
    CenterContainer regionC;
    ScrollContainer sideScroll;
    VBoxContainer pageMain, pageLevels, pageSettings, pageShop, pageHow, sideCol;
    Label howTitleL, howP1, howP2, howCtl, levelsT, settingsT;
    Button howBtn, back4;
    Label coinsL;
    Button shopBtn, back3;
    Label titleL, subL;
    Button updBtn;
    Control topSp, midSp, botSp;
    Button playBtn, levelsBtn, settingsBtn, quitBtn, globeBtn;
    Button langBtn, musicBtn, sfxBtn, miniBtn, back1, back2;
    GridContainer levelGrid;
    readonly List<LevelCard> cards = new List<LevelCard>();
    readonly List<ShopRow> rows = new List<ShopRow>();
    readonly Dictionary<Button, float> wideW = new Dictionary<Button, float>();
    static readonly Color Ink = Colors.White;
    static readonly Color Soft = new Color(0.78f, 0.82f, 1f);
    const float ScrollBarW = 28f;

    ScrollContainer shopScroll, settingsScroll;
    GridContainer shopList;
    Label appTitle, appSub, toastL;
    PanelContainer toast;
    Control notch;
    readonly List<Control> gloves = new List<Control>();      // the yellow gloves holding the phone in the shop
    Tween toastTw;
    readonly List<HSlider> sliders = new List<HSlider>();
    bool shopOnly;
    int page;
    float sideW;
    int dragId = -1; float dragDist; bool suppressBuy;   // touch scrolling of the shop list

    public void Init(Main game, bool shopOnlyMode = false)
    {
        g = game; shopOnly = shopOnlyMode;
        UiKit.Sound = g.Audio;
        UiKit.LogTheme();
        Layer = 20;
        root = new Control();
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Stop;
        AddChild(root);

        if (shopOnly) { for (int i = 0; i < 2; i++) gloves.Add(Hand(root, 74f, 190f, 34)); }   // palms, behind the phone

        // the pages open in the area to the right of the side bar (or on their own in the shop / on narrow screens)
        regionC = new CenterContainer(); regionC.SetAnchorsPreset(Control.LayoutPreset.FullRect); regionC.MouseFilter = Control.MouseFilterEnum.Ignore;
        root.AddChild(regionC);
        panel = new PanelContainer();
        if (shopOnly) UiKit.Panel(panel, "PanelPhone"); else UiKit.StylePanel(panel);
        regionC.AddChild(panel);
        if (shopOnly)
        {
            for (int i = 0; i < 2; i++) gloves.Add(Hand(root, 46f, 46f, 23));                  // thumbs, on the phone
            panel.Resized += () => Callable.From(PlaceGloves).CallDeferred();
            panel.Resized += () => panel.PivotOffset = panel.Size / 2f;
        }

        // ---- the side bar: title, the main buttons in an inner panel, and round buttons at the bottom
        side = new PanelContainer(); UiKit.Panel(side, "PanelSide");
        side.SetAnchorsPreset(Control.LayoutPreset.LeftWide);
        root.AddChild(side);
        sideScroll = new ScrollContainer(); sideScroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled; side.AddChild(sideScroll);
        sideCol = new VBoxContainer(); sideCol.AddThemeConstantOverride("separation", 14); sideCol.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill; sideCol.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        sideScroll.AddChild(sideCol);
        titleL = Lbl(sideCol, 40, Colors.White); titleL.AddThemeConstantOverride("outline_size", 12); titleL.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        subL = Lbl(sideCol, 20, Soft); subL.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        topSp = new Control(); topSp.SizeFlagsVertical = Control.SizeFlags.ExpandFill; topSp.MouseFilter = Control.MouseFilterEnum.Ignore; sideCol.AddChild(topSp);
        sideCol.MoveChild(topSp, 0);       // above the title: pushes everything to the vertical centre on portrait screens
        var inner = new PanelContainer(); UiKit.Panel(inner, "PanelInner"); sideCol.AddChild(inner);
        pageMain = Page(inner);

        pageLevels = Page(panel); pageShop = Page(panel); pageHow = Page(panel);
        // settings can be taller than a short phone screen, so it lives in a scroll container
        settingsScroll = new ScrollContainer(); settingsScroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled; panel.AddChild(settingsScroll);
        pageSettings = Page(settingsScroll); pageSettings.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;

        // ---- main page
        playBtn = Btn(pageMain, new Color(1f, 0.84f, 0.42f), 24, 300f, 58f, () => Show(1));                    // Play -> level select
        levelsBtn = Btn(pageMain, new Color(0.8f, 0.9f, 1f), 18, 300f, 50f, () => g.PlayLevel(Save.Unlocked)); // Continue -> latest unlocked level
        shopBtn = new Button();                                                                                 // the shop is only reachable from the pause / end-of-level screens
        howBtn = Btn(pageMain, new Color(0.8f, 0.9f, 1f), 18, 300f, 50f, () => Show(4));
        midSp = new Control(); midSp.SizeFlagsVertical = Control.SizeFlags.ExpandFill; midSp.MouseFilter = Control.MouseFilterEnum.Ignore; sideCol.AddChild(midSp);
        var bottom = new HBoxContainer(); bottom.AddThemeConstantOverride("separation", 14); bottom.Alignment = BoxContainer.AlignmentMode.Center; sideCol.AddChild(bottom);
        quitBtn = RoundBtn(bottom, new Color(1f, 0.78f, 0.82f), "power", () => g.GetTree().Quit());
        quitBtn.Visible = OS.GetName() != "Android" && OS.GetName() != "iOS";
        globeBtn = RoundBtn(bottom, new Color(0.8f, 0.9f, 1f), "flag_" + Loc.Lang, () => Loc.Toggle());
        settingsBtn = RoundBtn(bottom, new Color(0.8f, 0.9f, 1f), "gear", () => Show(2));
        updBtn = new Button(); updBtn.Visible = false;
        UiKit.StyleButton(updBtn, new Color(0.48f, 0.85f, 0.56f), Ink, 16, true, 18);
        updBtn.Pressed += () => { if (UpdateCheck.Url != "") OS.ShellOpen(UpdateCheck.Url); };
        sideCol.AddChild(updBtn);
        botSp = new Control(); botSp.SizeFlagsVertical = Control.SizeFlags.ExpandFill; botSp.MouseFilter = Control.MouseFilterEnum.Ignore; sideCol.AddChild(botSp);

        // ---- level select: one card per level
        levelsT = Pill(pageLevels, 28);
        var levelList = new PanelContainer(); UiKit.Panel(levelList, "PanelList"); pageLevels.AddChild(levelList);
        levelGrid = new GridContainer(); levelGrid.Columns = 2;
        levelGrid.AddThemeConstantOverride("h_separation", 12); levelGrid.AddThemeConstantOverride("v_separation", 12);
        levelGrid.MouseFilter = Control.MouseFilterEnum.Ignore;
        levelList.AddChild(levelGrid);
        for (int n = 1; n <= Cfg.MaxLevel; n++)
        {
            int lv = n;
            var lc = GD.Load<PackedScene>(CardScene).Instantiate<LevelCard>();   // Scenes/LevelCard.tscn
            UiKit.Hook(lc, true);
            lc.Pressed += () => { if (lv <= Save.Unlocked) g.PlayLevel(lv); };
            levelGrid.AddChild(lc);
            cards.Add(lc);
        }
        back1 = Btn(pageLevels, new Color(0.9f, 0.9f, 0.95f), 18, 340f, 46f, () => Show(0));

        // ---- shop
        // the shop is Custódio's phone: a notch, the TidyMart app bar with his coins, the items, and a home button
        var notchRow = new HBoxContainer(); notchRow.Alignment = BoxContainer.AlignmentMode.Center; notchRow.MouseFilter = Control.MouseFilterEnum.Ignore; pageShop.AddChild(notchRow);
        notch = Round(notchRow, new Color(0.02f, 0.01f, 0.1f), 96f, 16f, 8);
        var appBar = new HBoxContainer(); appBar.AddThemeConstantOverride("separation", 12); appBar.MouseFilter = Control.MouseFilterEnum.Ignore; pageShop.AddChild(appBar);
        appTitle = Lbl(appBar, 26, Colors.White); appTitle.HorizontalAlignment = HorizontalAlignment.Left; appTitle.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        var hdrPill = new PanelContainer(); UiKit.Panel(hdrPill, "Pill"); hdrPill.MouseFilter = Control.MouseFilterEnum.Ignore; appBar.AddChild(hdrPill);
        var hdr = new HBoxContainer(); hdr.Alignment = BoxContainer.AlignmentMode.Center; hdr.AddThemeConstantOverride("separation", 8); hdr.MouseFilter = Control.MouseFilterEnum.Ignore;
        hdrPill.AddChild(hdr);
        hdr.AddChild(UiKit.Icon("coin", 30f));
        coinsL = Lbl(hdr, 22, UiKit.Gold);
        appSub = Lbl(pageShop, 13, Soft); appSub.HorizontalAlignment = HorizontalAlignment.Left;
        var shopListPanel = new PanelContainer(); UiKit.Panel(shopListPanel, "PanelList"); pageShop.AddChild(shopListPanel);
        shopScroll = new ScrollContainer();
        shopScroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
        shopScroll.CustomMinimumSize = new Vector2(450f, 300f);
        shopListPanel.AddChild(shopScroll);
        // a fat, easy to grab scroll bar (the default one is a few pixels wide)
        var vsb = shopScroll.GetVScrollBar();
        vsb.CustomMinimumSize = new Vector2(ScrollBarW, 0f);
        if (!UiKit.ThemeOk) UiFallback.ScrollBarLook(vsb);      // with the theme these styles come from Themes/tidyup.tres
        shopList = new GridContainer(); shopList.Columns = 1; shopList.AddThemeConstantOverride("h_separation", 8); shopList.AddThemeConstantOverride("v_separation", 8);
        shopList.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        shopScroll.AddChild(shopList);
        for (int i = 0; i < Shop.Items.Length; i++)
        {
            var it = Shop.Items[i];
            var r = GD.Load<PackedScene>(RowScene).Instantiate<ShopRow>();      // Scenes/ShopRow.tscn
            UiKit.Hook(r, true);
            r.Pressed += () => { if (suppressBuy) return; if (Shop.Buy(it)) { if (g.Audio != null) g.Audio.Ding(); Relabel(); Delivered(); } };
            shopList.AddChild(r);
            r.IconSlot.AddChild(UiKit.Icon(it.Id, 60f));
            r.CoinSlot.AddChild(UiKit.Icon("coin", 22f));
            rows.Add(r);
        }
        back3 = Btn(pageShop, new Color(0.9f, 0.9f, 0.95f), 18, 300f, 46f, () => { if (shopOnly) Close(); else Show(0); });

        // ---- how to play
        howTitleL = Pill(pageHow, 28);
        var howPanel = new PanelContainer(); UiKit.Panel(howPanel, "PanelList"); pageHow.AddChild(howPanel);
        var howBox = new VBoxContainer(); howBox.AddThemeConstantOverride("separation", 10); howPanel.AddChild(howBox);
        howP1 = Lbl(howBox, 16, Colors.White); howP2 = Lbl(howBox, 16, Colors.White); howCtl = Lbl(howBox, 15, new Color(1f, 0.93f, 0.7f));
        foreach (var l in new[] { howP1, howP2, howCtl }) { l.AutowrapMode = TextServer.AutowrapMode.WordSmart; l.CustomMinimumSize = new Vector2(560f, 0f); }
        back4 = Btn(pageHow, new Color(0.9f, 0.9f, 0.95f), 18, 340f, 46f, () => Show(0));

        // ---- settings
        settingsT = Pill(pageSettings, 28);
        var setPanel = new PanelContainer(); UiKit.Panel(setPanel, "PanelList"); pageSettings.AddChild(setPanel);
        var setBox = new VBoxContainer(); setBox.AddThemeConstantOverride("separation", 10); setPanel.AddChild(setBox);
        langBtn = Btn(setBox, Colors.White, 18, 340f, 46f, () => Loc.Toggle());
        musicBtn = Btn(setBox, Colors.White, 18, 340f, 46f, () => { if (g.Audio != null) g.Audio.ToggleMusic(); Relabel(); });
        sliders.Add(UiKit.Slider(setBox, 340f, g.Audio != null ? g.Audio.MusicVol : 1f, v => { if (g.Audio != null) g.Audio.SetMusicVol(v); }, () => { if (g.Audio != null) g.Audio.StoreVolumes(); }));
        sfxBtn = Btn(setBox, Colors.White, 18, 340f, 46f, () => { if (g.Audio != null) g.Audio.ToggleSfx(); Relabel(); });
        sliders.Add(UiKit.Slider(setBox, 340f, g.Audio != null ? g.Audio.SfxVol : 1f, v => { if (g.Audio != null) g.Audio.SetSfxVol(v); }, () => { if (g.Audio != null) { g.Audio.StoreVolumes(); g.Audio.Click(); } }));
        miniBtn = Btn(setBox, Colors.White, 18, 340f, 46f, () => { g.ShowMinimap = !g.ShowMinimap; Save.Minimap = g.ShowMinimap; Save.Store(); Relabel(); });
        back2 = Btn(pageSettings, new Color(0.9f, 0.9f, 0.95f), 18, 340f, 46f, () => Show(0));

        // the title breathes a little
        titleL.Resized += () => titleL.PivotOffset = titleL.Size / 2f;
        var tw = CreateTween(); tw.SetLoops();
        tw.TweenProperty(titleL, "scale", new Vector2(1.03f, 1.03f), 1.5).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tw.TweenProperty(titleL, "scale", Vector2.One, 1.5).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);

        Loc.Changed += Relabel;
        g.GetViewport().SizeChanged += Fit;
        if (!shopOnly) UpdateCheck.Run(this, () => { if (IsInsideTree()) { Relabel(); Fit(); } });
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

    // sizes that depend on the screen: wide screens get the side bar next to the pages; narrow phones show one thing at a time
    void Fit()
    {
        if (g == null || root == null) return;
        Vector2 v = g.GetViewport().GetVisibleRect().Size;
        bool compact = v.Y < 560f;
        bool wide = v.X >= 760f && !shopOnly;
        sideW = wide ? Mathf.Clamp(v.X * 0.32f, 300f, 460f) : v.X;
        // side bar: always shown on wide screens; on narrow ones only for the main page
        side.Visible = !shopOnly && (wide || page == 0);
        side.OffsetRight = sideW; side.OffsetLeft = 0f;
        // landscape: title on top and the round buttons at the bottom; portrait / narrow: the whole block is centred
        topSp.Visible = !wide; botSp.Visible = !wide; midSp.Visible = wide;
        panel.Visible = page != 0;
        regionC.OffsetLeft = wide ? sideW : 0f;
        float availW = wide ? v.X - sideW : v.X;

        titleL.AddThemeFontSizeOverride("font_size", compact ? 26 : Mathf.RoundToInt(Mathf.Clamp(sideW / 9f, 28f, 44f)));
        titleL.CustomMinimumSize = new Vector2(sideW - 64f, 0f);
        subL.AddThemeFontSizeOverride("font_size", compact ? 14 : 20);
        subL.CustomMinimumSize = new Vector2(sideW - 64f, 0f);
        subL.Visible = !compact;
        foreach (var kv in wideW) kv.Key.CustomMinimumSize = new Vector2(Mathf.Min(kv.Value, availW - 90f), kv.Key.CustomMinimumSize.Y);
        float mainW = Mathf.Max(160f, sideW - 64f - 44f);
        foreach (var b in new[] { playBtn, levelsBtn, howBtn }) b.CustomMinimumSize = new Vector2(mainW, compact ? 44f : b.CustomMinimumSize.Y);
        sideScroll.CustomMinimumSize = new Vector2(sideW - 12f, 0f);

        int cols = availW >= 780f ? 2 : 1;
        levelGrid.Columns = cols;
        float cardW = Mathf.Clamp((availW - 150f) / cols - 12f, 200f, 380f);
        foreach (var lc in cards) lc.CustomMinimumSize = new Vector2(cardW, compact ? 84f : 100f);

        int shopCols = shopOnly && compact && availW >= 760f ? 2 : 1;
        shopList.Columns = shopCols;
        float rowW = shopCols == 2 ? Mathf.Clamp((availW - 170f - ScrollBarW) / 2f - 4f, 230f, 380f) : Mathf.Clamp(availW - 150f - ScrollBarW, 230f, 400f);
        foreach (var r in rows) { r.CustomMinimumSize = new Vector2(rowW, 84f); r.DescLabel.CustomMinimumSize = new Vector2(Mathf.Max(100f, rowW - 64f - 84f - 60f), 0f); }
        shopScroll.CustomMinimumSize = new Vector2(rowW * shopCols + 8f * (shopCols - 1) + ScrollBarW, Mathf.Clamp(v.Y - (compact ? 215f : 280f), 110f, 520f));
        notch.Visible = !compact; appSub.Visible = !compact;
        Callable.From(PlaceGloves).CallDeferred();
        float sw = Mathf.Clamp(availW - 130f, 200f, 360f);
        foreach (var sl in sliders) sl.CustomMinimumSize = new Vector2(sw, 32f);
        foreach (var b in new[] { langBtn, musicBtn, sfxBtn, miniBtn }) b.CustomMinimumSize = new Vector2(sw, b.CustomMinimumSize.Y);
        ((Control)levelsT.GetParent()).Visible = !compact; ((Control)settingsT.GetParent()).Visible = !compact;
        settingsScroll.CustomMinimumSize = new Vector2(sw + 40f, Mathf.Min(pageSettings.GetCombinedMinimumSize().Y, v.Y - 70f));
        float tw = Mathf.Clamp(availW - 150f, 200f, 520f);
        foreach (var l in new[] { howP1, howP2, howCtl }) l.CustomMinimumSize = new Vector2(tw, 0f);
    }

    void Show(int p)
    {
        page = p;
        var pages = new Control[] { pageMain, pageLevels, settingsScroll, pageShop, pageHow };
        for (int i = 1; i < pages.Length; i++) pages[i].Visible = i == p;
        Fit();
        Relabel();
        Control shown = p == 0 ? (Control)side : panel;
        shown.Modulate = new Color(1f, 1f, 1f, 0f);
        var tw = shown.CreateTween();
        tw.TweenProperty(shown, "modulate", Colors.White, 0.18);
        if (shopOnly)
        {
            // the phone is pulled out: it pops up from slightly below while the gloves fade in with it
            shown.PivotOffset = shown.Size / 2f; shown.Scale = new Vector2(0.9f, 0.9f);
            tw.Parallel().TweenProperty(shown, "scale", Vector2.One, 0.28).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            foreach (var gl in gloves) { gl.Modulate = new Color(1f, 1f, 1f, 0f); tw.Parallel().TweenProperty(gl, "modulate", Colors.White, 0.28); }
            if (g.Audio != null) g.Audio.Pop();
        }
        if (g.IsTouch) return;
        Button first = null;
        if (p == 0) first = playBtn;
        else if (p == 1) first = cards[Mathf.Clamp(Save.Unlocked, 1, cards.Count) - 1];
        else if (p == 2) first = langBtn;
        else if (p == 3) { first = back3; foreach (var r in rows) if (!r.Disabled) { first = r; break; } }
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
        howBtn.Text = Loc.T("how_title"); howTitleL.Text = Loc.T("how_title"); back4.Text = Loc.T("menu_back");
        howP1.Text = Loc.T("p1"); howP2.Text = Loc.T("p2"); howCtl.Text = Loc.T(g.IsTouch ? "touch" : "desk");
        levelsT.Text = Loc.T("menu_levels"); settingsT.Text = Loc.T("menu_settings");
        coinsL.Text = Save.Coins.ToString();
        appTitle.Text = Loc.T("shop_app"); appSub.Text = Loc.T("shop_sub");
        back3.Text = Loc.T("shop_close");
        for (int i = 0; i < rows.Count; i++)
        {
            var it = Shop.Items[i]; var r = rows[i];
            bool owned = Shop.Has(it.Id), avail = Shop.Available(it), afford = Save.Coins >= it.Price;
            r.NameLabel.Text = Loc.T("item_" + it.Id);
            r.DescLabel.Text = Loc.T("item_" + it.Id + "_d");
            r.PriceLabel.Text = owned ? Loc.T("shop_owned") : (avail ? it.Price.ToString() : Loc.T("shop_locked", ("n", it.Unlock.ToString())));
            r.PriceLabel.AddThemeColorOverride("font_color", owned ? new Color(0.6f, 1f, 0.85f) : (avail && !afford ? new Color(1f, 0.6f, 0.65f) : Ink));
            r.CoinSlot.Visible = !owned && avail;
            r.Disabled = !Shop.CanBuy(it);
            UiKit.Recolor(r, owned ? "ShopOwned" : (avail ? "ButtonCream" : "ShopLocked"), owned ? new Color(0.82f, 0.95f, 0.84f) : (avail ? new Color(1f, 0.96f, 0.88f) : new Color(0.84f, 0.82f, 0.9f)), 16);
        }
        back1.Text = Loc.T("menu_back"); back2.Text = Loc.T("menu_back");
        for (int i = 0; i < cards.Count; i++)
        {
            var lc = cards[i]; int n = i + 1;
            bool open = n <= Save.Unlocked, cur = n == Save.Unlocked;
            foreach (Node ch in lc.IconSlot.GetChildren()) { lc.IconSlot.RemoveChild(ch); ch.QueueFree(); }
            lc.IconSlot.AddChild(UiKit.Icon(open ? "lvl" + n : "lock", 76f));
            lc.NameLabel.Text = n + " · " + Loc.T("lvl_name" + n);
            lc.StatLabel.Text = !open ? Loc.T("lvl_locked") : (cur ? Loc.T("lvl_ready") : Loc.T("lvl_done"));
            lc.Disabled = !open;
            UiKit.Recolor(lc, !open ? "CardLocked" : (cur ? "CardCurrent" : "ButtonCream"), !open ? new Color(0.78f, 0.76f, 0.86f) : (cur ? new Color(1f, 0.9f, 0.55f) : new Color(1f, 0.96f, 0.88f)), 18);
        }
        updBtn.Visible = UpdateCheck.Newer && !shopOnly;
        updBtn.Text = Loc.T("upd_new", ("v", UpdateCheck.Latest));
        // the language button shows the flag of the language in use
        string fk = "flag_" + Loc.Lang;
        if (globeBtn.HasMeta("flag") ? (string)globeBtn.GetMeta("flag") != fk : true)
        {
            globeBtn.SetMeta("flag", fk);
            var old = globeBtn.GetChild(globeBtn.GetChildCount() - 1);
            globeBtn.RemoveChild(old); old.QueueFree();
            var ic = UiKit.Icon(fk, 34f);
            ic.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            ic.OffsetLeft = 6f; ic.OffsetRight = -6f; ic.OffsetTop = 4f; ic.OffsetBottom = -10f;
            globeBtn.AddChild(ic);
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
        l.AddThemeColorOverride("font_outline_color", new Color(0.17f, 0.02f, 0.52f));
        l.MouseFilter = Control.MouseFilterEnum.Ignore;
        parent.AddChild(l);
        return l;
    }

    // a small rounded block (the phone's notch)
    static Panel Round(Node parent, Color c, float w, float h, int radius)
    {
        var p = new Panel(); p.CustomMinimumSize = new Vector2(w, h); p.MouseFilter = Control.MouseFilterEnum.Ignore;
        var sb = new StyleBoxFlat(); sb.BgColor = c; sb.SetCornerRadiusAll(radius); p.AddThemeStyleboxOverride("panel", sb);
        parent.AddChild(p);
        return p;
    }

    // a yellow rubber glove part (palm or thumb) of the hands that hold the phone
    static Control Hand(Node parent, float w, float h, int radius)
    {
        var p = new Panel(); p.Size = new Vector2(w, h); p.MouseFilter = Control.MouseFilterEnum.Ignore;
        var sb = new StyleBoxFlat(); sb.BgColor = new Color(1f, 0.82f, 0.12f); sb.SetCornerRadiusAll(radius);
        sb.BorderColor = new Color(0.86f, 0.62f, 0.05f); sb.BorderWidthBottom = 5; sb.BorderWidthLeft = 3; sb.BorderWidthRight = 3; sb.BorderWidthTop = 3;
        p.AddThemeStyleboxOverride("panel", sb);
        parent.AddChild(p);
        return p;
    }

    // puts the gloves on the phone's lower corners (palms outside the edge, thumbs on the bezel)
    void PlaceGloves()
    {
        if (!shopOnly || gloves.Count < 4 || panel == null || !panel.IsInsideTree()) return;
        Rect2 r = panel.GetGlobalRect();
        float drop = Mathf.Min(120f, Mathf.Max(0f, g.GetViewport().GetVisibleRect().Size.Y - r.End.Y + 30f));
        gloves[0].Position = new Vector2(r.Position.X - 52f, r.End.Y - 170f); gloves[0].Size = new Vector2(74f, 170f + drop);
        gloves[1].Position = new Vector2(r.End.X - 22f, r.End.Y - 170f); gloves[1].Size = new Vector2(74f, 170f + drop);
        gloves[2].Position = new Vector2(r.Position.X - 8f, r.End.Y - 150f);
        gloves[3].Position = new Vector2(r.End.X - 38f, r.End.Y - 150f);
    }

    // "delivered to your door": a small bubble over the phone after every purchase
    void Delivered()
    {
        if (toast == null)
        {
            toast = new PanelContainer(); UiKit.Panel(toast, "Pill"); toast.MouseFilter = Control.MouseFilterEnum.Ignore;
            root.AddChild(toast);
            toastL = Lbl(toast, 20, new Color(0.6f, 1f, 0.85f));
        }
        toastL.Text = Loc.T("shop_delivered");
        toast.Visible = true;
        Rect2 r = panel.GetGlobalRect();
        float x = r.GetCenter().X - toast.GetCombinedMinimumSize().X / 2f, y = r.Position.Y + 70f;
        toast.Position = new Vector2(x, y + 14f); toast.Modulate = new Color(1f, 1f, 1f, 0f);
        if (toastTw != null && toastTw.IsValid()) toastTw.Kill();
        toastTw = toast.CreateTween();
        toastTw.TweenProperty(toast, "modulate", Colors.White, 0.15);
        toastTw.Parallel().TweenProperty(toast, "position", new Vector2(x, y), 0.25).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        toastTw.TweenInterval(1.3);
        toastTw.TweenProperty(toast, "modulate", new Color(1f, 1f, 1f, 0f), 0.35);
        toastTw.TweenCallback(Callable.From(() => toast.Visible = false));
    }

    // a page title in a dark rounded pill
    static Label Pill(Node parent, int size)
    {
        var p = new PanelContainer(); UiKit.Panel(p, "Pill"); p.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter; p.MouseFilter = Control.MouseFilterEnum.Ignore;
        parent.AddChild(p);
        return Lbl(p, size, Colors.White);
    }

    // a round icon button (power, language, settings)
    Button RoundBtn(Node parent, Color bg, string icon, System.Action onPress)
    {
        var b = new Button();
        b.CustomMinimumSize = new Vector2(62f, 62f);
        UiKit.StyleButton(b, bg, Ink, 18, true, 20);
        b.Pressed += onPress;
        var ic = UiKit.Icon(icon, 34f);
        ic.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        ic.OffsetLeft = 12f; ic.OffsetRight = -12f; ic.OffsetTop = 10f; ic.OffsetBottom = -14f;
        b.AddChild(ic);
        parent.AddChild(b);
        return b;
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

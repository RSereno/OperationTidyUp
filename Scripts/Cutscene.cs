using Godot;
using System;
using System.Collections.Generic;

// Short 3D cutscenes played inside the real level: the intro, before and after each level, and the ending.
// A cutscene has its own camera, a letterbox, typewriter captions and a Skip button; a click / tap / Space advances to the next shot.
// Everything is built in code from the shots listed in BuildShots(). Any problem simply ends the cutscene and the game carries on.
public partial class Cutscene : CanvasLayer
{
    public static bool Active;          // true while a cutscene is on screen (Main ignores the usual keys then)

    sealed class Shot
    {
        public Vector3 A, B;            // camera start / end
        public Vector3 LookA, LookB;    // look-at start / end
        public bool LookErm;            // look at Dona Ermelinda instead
        public bool LookDog;            // look at Buba instead
        public bool Card;               // black title card (credits) instead of a 3D shot
        public float Dur;
        public string Cap;              // caption key
        public Action Start;
    }

    enum Pose { Idle, Phone, Jump, Cheer, Faint }

    Main g;
    Action done;
    string id;
    Camera3D cam;
    Node3D stage, hero, armR, armL, phone;
    Ermelinda erm;
    Label3D callL;
    readonly List<Shot> shots = new List<Shot>();
    int idx = -1;
    float t, clock, poseT;
    Label caption;
    PanelContainer capPanel;
    ColorRect cardRect; Label cardLabel;
    readonly List<Node3D> apronParts = new List<Node3D>();
    readonly List<Node3D> ears = new List<Node3D>();
    readonly List<Node3D> puffs = new List<Node3D>();
    readonly List<Node3D> stink = new List<Node3D>();
    bool dogVis = true;
    Pose pose = Pose.Idle;
    Vector3 S;                          // stage centre (an open spot of the level)
    Vector3 dogPos; float dogAng; bool uiWas;
    bool dogTrot; Vector3 dogFrom, dogTo; float dogT, dogDur;
    bool ermWalk; Vector3 ermFrom, ermTo; float ermT, ermDur;
    int rings; float ringT;
    bool finished;

    // ------------------------------------------------------------------ entry point
    public static void Play(Main game, string sceneId, Action onDone)
    {
        if (Active) return;
        Cutscene c = null;
        try
        {
            c = new Cutscene();
            game.AddChild(c);
            c.Begin(game, sceneId, onDone);
        }
        catch (Exception ex)
        {
            GD.PrintErr("Cutscene '" + sceneId + "' failed: " + ex);
            if (c != null) c.Finish(); else { Active = false; if (onDone != null) onDone(); }
        }
    }

    void Begin(Main game, string sceneId, Action onDone)
    {
        g = game; id = sceneId; done = onDone; Active = true; Layer = 30;
        uiWas = g.Ui != null && g.Ui.Visible;
        if (g.Ui != null) g.Ui.Visible = false;
        if (g.Cam != null) g.Cam.Visible = false;          // hides the shovel and the other hand tools
        dogPos = g.Dog.Position; dogAng = g.Dog.Ang; dogVis = g.Dog.Visible;
        Input.MouseMode = Input.MouseModeEnum.Visible;

        S = PickStage();
        stage = new Node3D(); g.AddChild(stage);
        hero = BuildHero(); stage.AddChild(hero); hero.Position = S;
        cam = new Camera3D(); cam.Fov = 62f; cam.Near = 0.05f; cam.Far = 60f;
        g.AddChild(cam); cam.Current = true;

        BuildUi();
        BuildShots();
        Next();
    }

    // an open patch of the level in front of the player's start, so the actors do not stand inside furniture
    Vector3 PickStage()
    {
        float[] zs = { 3.2f, 2.4f, 1.6f, 0.8f, 0f, -0.8f };
        float[] xs = { 0f, -2.5f, 2.5f, -5f, 5f };
        foreach (float z in zs)
            foreach (float x in xs)
            {
                bool ok = !Room.InFurniture(x, z, 0.8f);
                for (int i = 0; i < 8 && ok; i++)
                {
                    float a = i * Mathf.Tau / 8f;
                    if (Room.InFurniture(x + Mathf.Cos(a) * 1.6f, z + Mathf.Sin(a) * 1.6f, 0.6f)) ok = false;
                }
                if (ok) return new Vector3(x, 0f, z);
            }
        return new Vector3(0f, 0f, 2.4f);
    }

    // ------------------------------------------------------------------ the screen furniture
    void BuildUi()
    {
        var root = new Control();
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.MouseFilter = Control.MouseFilterEnum.Stop;
        root.GuiInput += e => { if (e is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left) Next(); };
        AddChild(root);

        cardRect = new ColorRect(); cardRect.Color = new Color(0f, 0f, 0f, 0f); cardRect.MouseFilter = Control.MouseFilterEnum.Ignore;
        cardRect.SetAnchorsPreset(Control.LayoutPreset.FullRect); cardRect.Visible = false; root.AddChild(cardRect);
        var cardCenter = new CenterContainer(); cardCenter.SetAnchorsPreset(Control.LayoutPreset.FullRect); cardCenter.MouseFilter = Control.MouseFilterEnum.Ignore; cardRect.AddChild(cardCenter);
        cardLabel = new Label(); cardLabel.Text = Loc.T("title");
        cardLabel.HorizontalAlignment = HorizontalAlignment.Center; cardLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        cardLabel.CustomMinimumSize = new Vector2(Mathf.Max(240f, g.GetViewport().GetVisibleRect().Size.X - 120f), 0f);
        cardLabel.AddThemeFontSizeOverride("font_size", g.GetViewport().GetVisibleRect().Size.Y < 560f ? 30 : 44);
        cardLabel.AddThemeColorOverride("font_color", UiKit.Gold); cardLabel.MouseFilter = Control.MouseFilterEnum.Ignore;
        cardCenter.AddChild(cardLabel);

        var top = new ColorRect(); top.Color = Colors.Black; top.MouseFilter = Control.MouseFilterEnum.Ignore;
        top.AnchorRight = 1f; top.OffsetBottom = 56f; root.AddChild(top);
        var bottom = new ColorRect(); bottom.Color = Colors.Black; bottom.MouseFilter = Control.MouseFilterEnum.Ignore;
        bottom.AnchorTop = 1f; bottom.AnchorRight = 1f; bottom.AnchorBottom = 1f; bottom.OffsetTop = -56f; root.AddChild(bottom);

        var skip = new Button();
        skip.AnchorLeft = 1f; skip.AnchorRight = 1f; skip.OffsetLeft = -130f; skip.OffsetRight = -14f; skip.OffsetTop = 8f; skip.OffsetBottom = 48f;
        skip.Text = Loc.T("cut_skip");
        UiKit.StyleButton(skip, new Color(0.9f, 0.9f, 0.95f), UiKit.Ink, 18, false, 14);
        skip.Pressed += () => Finish();
        root.AddChild(skip);

        // the caption sits above the bottom bar
        var margin = new MarginContainer(); margin.SetAnchorsPreset(Control.LayoutPreset.FullRect); margin.MouseFilter = Control.MouseFilterEnum.Ignore;
        margin.AddThemeConstantOverride("margin_left", 24); margin.AddThemeConstantOverride("margin_right", 24);
        margin.AddThemeConstantOverride("margin_bottom", 70); margin.AddThemeConstantOverride("margin_top", 70);
        root.AddChild(margin);
        var vb = new VBoxContainer(); vb.Alignment = BoxContainer.AlignmentMode.End; vb.MouseFilter = Control.MouseFilterEnum.Ignore; margin.AddChild(vb);
        var cc = new CenterContainer(); cc.MouseFilter = Control.MouseFilterEnum.Ignore; vb.AddChild(cc);
        var panel = new PanelContainer(); capPanel = panel; panel.MouseFilter = Control.MouseFilterEnum.Ignore; UiKit.StylePanel(panel); cc.AddChild(panel);
        caption = new Label();
        caption.HorizontalAlignment = HorizontalAlignment.Center;
        caption.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        float w = Mathf.Min(640f, g.GetViewport().GetVisibleRect().Size.X - 150f);
        caption.CustomMinimumSize = new Vector2(Mathf.Max(200f, w), 0f);
        caption.AddThemeFontSizeOverride("font_size", g.GetViewport().GetVisibleRect().Size.Y < 560f ? 17 : 22);
        caption.AddThemeColorOverride("font_color", Colors.White);
        caption.MouseFilter = Control.MouseFilterEnum.Ignore;
        panel.AddChild(caption);
    }

    // ------------------------------------------------------------------ the actors
    // Sr. Custódio: stressed, in a cleaning apron and bright yellow rubber gloves, holding a mop
    Node3D BuildHero()
    {
        var h = new Node3D();
        var skin = Cfg.Hex("#f1c9a5"); var shirt = Cfg.Hex("#3fa7a0"); var pants = Cfg.Hex("#3d4f7a"); var hair = Cfg.Hex("#5a3b24");
        var yellow = Cfg.Hex("#ffd21f"); var apron = Cfg.Hex("#e6f0ff"); var dark = new Color(0.07f, 0.07f, 0.07f);
        // legs and shoes
        Gfx.Box(h, new Vector3(0.13f, 0.8f, 0.15f), pants, new Vector3(-0.1f, 0.4f, 0f));
        Gfx.Box(h, new Vector3(0.13f, 0.8f, 0.15f), pants, new Vector3(0.1f, 0.4f, 0f));
        Gfx.Box(h, new Vector3(0.15f, 0.07f, 0.26f), Cfg.Hex("#2b2230"), new Vector3(-0.1f, 0.035f, 0.05f));
        Gfx.Box(h, new Vector3(0.15f, 0.07f, 0.26f), Cfg.Hex("#2b2230"), new Vector3(0.1f, 0.035f, 0.05f));
        // shirt, then the apron over it (straps, front panel, pocket)
        Gfx.Box(h, new Vector3(0.46f, 0.62f, 0.26f), shirt, new Vector3(0f, 1.1f, 0f));
        apronParts.Add(Gfx.Box(h, new Vector3(0.38f, 0.5f, 0.02f), apron, new Vector3(0f, 1.04f, 0.14f)));
        apronParts.Add(Gfx.Box(h, new Vector3(0.04f, 0.24f, 0.02f), apron, new Vector3(-0.12f, 1.4f, 0.135f)));
        apronParts.Add(Gfx.Box(h, new Vector3(0.04f, 0.24f, 0.02f), apron, new Vector3(0.12f, 1.4f, 0.135f)));
        apronParts.Add(Gfx.Box(h, new Vector3(0.16f, 0.12f, 0.015f), Cfg.Hex("#a9c4ee"), new Vector3(0f, 0.95f, 0.158f)));
        // head with messy hair
        Gfx.Sphere(h, 0.17f, skin, new Vector3(0f, 1.62f, 0f), 1f, false, 14);
        Gfx.Sphere(h, 0.175f, hair, new Vector3(0f, 1.7f, -0.035f), 1f, false, 12);
        Gfx.Sphere(h, 0.05f, hair, new Vector3(-0.1f, 1.82f, 0.0f), 1f, false, 8);
        Gfx.Sphere(h, 0.05f, hair, new Vector3(0.08f, 1.84f, -0.02f), 1f, false, 8);
        Gfx.Sphere(h, 0.045f, hair, new Vector3(0.0f, 1.85f, 0.05f), 1f, false, 8);
        // panicked face: huge eyes with tiny pupils, raised worried eyebrows, open mouth, sweat drops
        for (int s = -1; s <= 1; s += 2)
        {
            Gfx.Sphere(h, 0.047f, Colors.White, new Vector3(s * 0.066f, 1.645f, 0.135f), 1f, false, 10);
            Gfx.Sphere(h, 0.014f, dark, new Vector3(s * 0.066f, 1.645f, 0.18f), 1f, false, 6);
            var brow = Gfx.Box(h, new Vector3(0.075f, 0.016f, 0.016f), hair, new Vector3(s * 0.07f, 1.725f, 0.15f));
            brow.RotationDegrees = new Vector3(0f, 0f, -s * 24f);
            var drop = Gfx.Sphere(h, 0.02f, Cfg.Hex("#7fd0ff"), new Vector3(s * 0.2f, 1.72f + (s > 0 ? 0.0f : -0.08f), 0.06f), 1f, false, 8);
            drop.Scale = new Vector3(1f, 1.6f, 1f);
        }
        Gfx.Sphere(h, 0.03f, Cfg.Hex("#e0a98a"), new Vector3(0f, 1.6f, 0.17f), 1f, false, 8);                              // nose
        Gfx.Box(h, new Vector3(0.15f, 0.025f, 0.03f), hair, new Vector3(0f, 1.565f, 0.15f));                                // moustache
        var mouth = Gfx.Sphere(h, 0.035f, Cfg.Hex("#4a1620"), new Vector3(0f, 1.5f, 0.13f), 1f, false, 8);                  // open mouth (a scream)
        mouth.Scale = new Vector3(1.2f, 1.4f, 0.5f);
        // dog ears (only worn in ending B)
        for (int e = -1; e <= 1; e += 2)
        {
            var ear = Gfx.Sphere(h, 0.07f, Cfg.Hex("#c98a3d"), new Vector3(e * 0.16f, 1.8f, -0.01f), 1f, false, 8);
            ear.Scale = new Vector3(0.55f, 1.5f, 0.8f); ear.RotationDegrees = new Vector3(0f, 0f, -e * 18f); ear.Visible = false; ears.Add(ear);
        }
        // right arm (the phone hand): sleeve, then a yellow rubber glove
        armR = new Node3D(); armR.Position = new Vector3(0.29f, 1.38f, 0f); h.AddChild(armR);
        Gfx.Box(armR, new Vector3(0.09f, 0.4f, 0.09f), shirt, new Vector3(0f, -0.2f, 0f));
        Gfx.Cyl(armR, 0.058f, 0.07f, 0.2f, yellow, new Vector3(0f, -0.46f, 0f), 1f, false, 10);
        Gfx.Sphere(armR, 0.075f, yellow, new Vector3(0f, -0.6f, 0f), 1f, false, 10);
        phone = Gfx.Box(armR, new Vector3(0.05f, 0.1f, 0.016f), new Color(0.08f, 0.08f, 0.1f), new Vector3(0f, -0.63f, 0.07f));
        phone.Visible = false;
        // left arm holds the mop (the arm angles out to the handle)
        armL = new Node3D(); armL.Position = new Vector3(-0.29f, 1.38f, 0f); h.AddChild(armL);
        Gfx.Box(armL, new Vector3(0.09f, 0.4f, 0.09f), shirt, new Vector3(0f, -0.2f, 0f));
        Gfx.Cyl(armL, 0.058f, 0.07f, 0.2f, yellow, new Vector3(0f, -0.46f, 0f), 1f, false, 10);
        Gfx.Sphere(armL, 0.075f, yellow, new Vector3(0f, -0.6f, 0f), 1f, false, 10);
        // the mop: wooden handle to the floor, grey head, pale strands
        Gfx.Cyl(h, 0.017f, 0.017f, 1.6f, Cfg.Hex("#b07a43"), new Vector3(-0.46f, 0.8f, 0.04f), 1f, false, 8);
        Gfx.Box(h, new Vector3(0.3f, 0.05f, 0.14f), Cfg.Hex("#8c96a3"), new Vector3(-0.46f, 0.1f, 0.04f));
        Gfx.Box(h, new Vector3(0.28f, 0.1f, 0.12f), Cfg.Hex("#eaf2ff"), new Vector3(-0.46f, 0.04f, 0.04f));
        return h;
    }

    void MakePoop(Vector3 p)
    {
        var n = new Node3D(); stage.AddChild(n); n.Position = p;
        var brown = Cfg.Hex("#7a4a2a");
        Gfx.Sphere(n, 0.09f, brown, new Vector3(0f, 0.045f, 0f), 1f, false, 10).Scale = new Vector3(1f, 0.55f, 1f);
        Gfx.Sphere(n, 0.065f, brown, new Vector3(0f, 0.1f, 0f), 1f, false, 10).Scale = new Vector3(1f, 0.6f, 1f);
        Gfx.Sphere(n, 0.04f, brown, new Vector3(0f, 0.145f, 0f), 1f, false, 8).Scale = new Vector3(1f, 0.65f, 1f);
        Gfx.Sphere(n, 0.016f, Colors.White, new Vector3(-0.03f, 0.105f, 0.055f), 1f, false, 6);
        Gfx.Sphere(n, 0.016f, Colors.White, new Vector3(0.03f, 0.105f, 0.055f), 1f, false, 6);
    }

    void MakeDust(Vector3 p)
    {
        var n = new Node3D(); stage.AddChild(n); n.Position = p;
        var grey = Cfg.Hex("#a9a4a0");
        Gfx.Sphere(n, 0.1f, grey, new Vector3(0f, 0.08f, 0f), 1f, false, 10).Scale = new Vector3(1.2f, 0.8f, 1f);
        Gfx.Sphere(n, 0.06f, grey, new Vector3(0.09f, 0.06f, 0.02f), 1f, false, 8);
        Gfx.Sphere(n, 0.055f, grey, new Vector3(-0.08f, 0.06f, -0.02f), 1f, false, 8);
        Gfx.Sphere(n, 0.022f, Colors.White, new Vector3(-0.035f, 0.1f, 0.085f), 1f, false, 6);
        Gfx.Sphere(n, 0.022f, Colors.White, new Vector3(0.035f, 0.1f, 0.085f), 1f, false, 6);
        Gfx.Sphere(n, 0.009f, Colors.Black, new Vector3(-0.035f, 0.1f, 0.105f), 1f, false, 6);
        Gfx.Sphere(n, 0.009f, Colors.Black, new Vector3(0.035f, 0.1f, 0.105f), 1f, false, 6);
    }

    void MakeCake(Vector3 p)
    {
        var n = new Node3D(); stage.AddChild(n); n.Position = p;
        Gfx.Cyl(n, 0.3f, 0.3f, 0.22f, Cfg.Hex("#f6dfb8"), new Vector3(0f, 0.11f, 0f), 1f, false, 16);
        Gfx.Cyl(n, 0.31f, 0.31f, 0.07f, Cfg.Hex("#ff8fb1"), new Vector3(0f, 0.25f, 0f), 1f, false, 16);
        Gfx.Cyl(n, 0.012f, 0.012f, 0.12f, Cfg.Hex("#7fd0ff"), new Vector3(0f, 0.34f, 0f), 1f, false, 6);
        Gfx.Sphere(n, 0.022f, Cfg.Hex("#ffd21f"), new Vector3(0f, 0.42f, 0f), 1f, true, 6);
    }

    void MakeChillies(Vector3 p)
    {
        var n = new Node3D(); stage.AddChild(n); n.Position = p;
        Gfx.Box(n, new Vector3(0.28f, 0.34f, 0.07f), Cfg.Hex("#d9453a"), new Vector3(0f, 0.17f, 0f)).RotationDegrees = new Vector3(0f, 0f, 70f);
        for (int i = 0; i < 7; i++)
        {
            float a = i * 0.9f;
            var c = Gfx.Sphere(n, 0.035f, Cfg.Hex("#e0201b"), new Vector3(Mathf.Cos(a) * (0.2f + 0.05f * i), 0.035f, Mathf.Sin(a) * (0.2f + 0.05f * i)), 1f, false, 6);
            c.Scale = new Vector3(2.2f, 0.8f, 0.8f); c.RotationDegrees = new Vector3(0f, a * 57f, 0f);
        }
    }

    void MakeSmoke()
    {
        foreach (var p in puffs) if (GodotObject.IsInstanceValid(p)) p.QueueFree();
        puffs.Clear();
        for (int i = 0; i < 8; i++) puffs.Add(Gfx.Sphere(stage, 0.07f, Cfg.Hex("#8d8d94"), V(0f, 0.8f, 0f), 0.75f, false, 8));
    }

    void MakeStink(Vector3 at)
    {
        foreach (var p in stink) if (GodotObject.IsInstanceValid(p)) p.QueueFree();
        stink.Clear();
        for (int i = 0; i < 3; i++) stink.Add(Gfx.Ring(stage, 0.35f + i * 0.2f, 0.02f, Cfg.Hex("#8be04a"), at + new Vector3(0f, 0.2f + i * 0.2f, 0f), 0.8f, true));
    }

    void ShowDog(bool on) { g.Dog.Visible = on; }

    void ErmAt(Vector3 at) { ermWalk = false; NeedErm(at); }

    void FloatText(Vector3 at, string text, Color c) { Gfx.Text(stage, text, 0.35f, c, at); }

    void NeedErm(Vector3 at)
    {
        if (erm == null)
        {
            erm = Ermelinda.Create();
            stage.AddChild(erm);
        }
        erm.Visible = true; erm.Position = at; erm.Rotation = Vector3.Zero; erm.SetArm(0f); erm.ShowBang(false);
    }

    void WalkErm(Vector3 from, Vector3 to, float dur)
    {
        NeedErm(from); ermWalk = true; ermFrom = from; ermTo = to; ermT = 0f; ermDur = dur;
    }

    void TrotDog(Vector3 from, Vector3 to, float dur)
    {
        dogTrot = true; dogFrom = from; dogTo = to; dogT = 0f; dogDur = dur;
        g.Dog.Position = from;
        g.Dog.Ang = Mathf.Atan2(to.X - from.X, to.Z - from.Z);
    }

    void PlaceDog(Vector3 at, float ang)
    {
        dogTrot = false; g.Dog.Position = at; g.Dog.Ang = ang; g.Dog.Moving = false;
    }

    void SetPose(Pose p) { pose = p; poseT = 0f; }

    // ------------------------------------------------------------------ the shots
    // helpers: a point relative to the stage centre; camera points are kept inside the room
    Vector3 V(float x, float y, float z) { return S + new Vector3(x, y, z); }
    Vector3 C(float x, float y, float z)
    {
        var p = S + new Vector3(x, y, z);
        return new Vector3(Mathf.Clamp(p.X, -8.4f, 8.4f), p.Y, Mathf.Min(p.Z, 6.0f));
    }

    void Add(Vector3 a, Vector3 b, Vector3 la, Vector3 lb, float dur, string cap, Action start = null, bool lookErm = false, bool lookDog = false)
    {
        shots.Add(new Shot { A = a, B = b, LookA = la, LookB = lb, Dur = dur, Cap = cap, Start = start, LookErm = lookErm, LookDog = lookDog });
    }

    void AddCard(float dur, Action start = null)
    {
        shots.Add(new Shot { A = C(0f, 1.6f, 4f), B = C(0f, 1.6f, 4f), LookA = V(0f, 1f, 0f), LookB = V(0f, 1f, 0f), Dur = dur, Cap = "", Start = start, Card = true });
    }

    void ClearLabel() { if (callL != null && GodotObject.IsInstanceValid(callL)) callL.QueueFree(); callL = null; }

    // a fly-through of the room with Buba trotting across it
    void Fly(string cap, Action extra = null)
    {
        Add(C(-3.5f, 2.4f, 5.0f), C(3.0f, 1.8f, 4.2f), V(2f, 0.3f, -5f), V(-2f, 0.3f, -5f), 4.4f, cap,
            () => { ClearLabel(); SetPose(Pose.Idle); ShowDog(true); TrotDog(V(-3.5f, 0f, -2.0f), V(3.5f, 0f, -2.0f), 4.6f); if (extra != null) extra(); });
    }

    // a close shot of Sr. Custódio
    void Close(string cap, Pose p, Action extra = null)
    {
        Add(C(-0.8f, 1.55f, 2.5f), C(0f, 1.5f, 1.8f), V(0f, 1.45f, 0f), V(0f, 1.45f, 0f), 4.0f, cap,
            () => { ClearLabel(); SetPose(p); ShowDog(true); PlaceDog(V(1.4f, 0f, 0.5f), 0.3f); if (extra != null) extra(); });
    }

    void BuildShots()
    {
        Vector3 buba = V(1.4f, 0f, 0.5f);
        Vector3 ep = V(-1.4f, 0f, -1.2f);        // where Dona Ermelinda stops in the endings
        switch (id)
        {
            case "intro":
                Add(C(-3.0f, 1.9f, 4.5f), C(1.5f, 1.6f, 3.6f), V(0f, 1.2f, 0f), V(0.3f, 1.2f, 0f), 4.6f, "cut_intro1",
                    () => { SetPose(Pose.Idle); ShowDog(false); });
                Add(C(0.3f, 1.5f, 2.3f), C(0.1f, 1.55f, 1.5f), V(0f, 1.3f, 0f), V(0f, 1.1f, 0f), 4.0f, "cut_intro2",
                    () => { SetPose(Pose.Jump); MakeDust(V(0.45f, 0f, 0.55f)); g.Audio.Pop(); });
                Add(C(0.9f, 1.3f, 3.6f), C(0.2f, 1.0f, 2.8f), V(1f, 0.5f, 0.5f), V(1f, 0.5f, 0.5f), 5.0f, "cut_intro3",
                    () => { SetPose(Pose.Idle); ShowDog(true); TrotDog(V(4.2f, 0f, 1.8f), buba, 3.4f); g.Audio.Bark(); }, false, true);
                break;

            case "pre1":
                Fly("cut_pre1_a");
                Close("cut_pre1_b", Pose.Idle);
                break;
            case "post1":
                Close("cut_post1_a", Pose.Idle);
                Add(C(0.2f, 1.5f, 2.3f), C(0.1f, 1.55f, 1.6f), V(0f, 1.5f, 0f), V(0f, 1.5f, 0f), 4.2f, "cut_post1_b",
                    () => { SetPose(Pose.Phone); rings = 3; ringT = 0f; callL = Gfx.Text(hero, "Bragança", 0.22f, new Color(1f, 0.95f, 0.6f), new Vector3(0.1f, 2.1f, 0f)); });
                break;

            case "pre2":
                Add(C(0.2f, 1.5f, 2.3f), C(0.1f, 1.55f, 1.6f), V(0f, 1.5f, 0f), V(0f, 1.5f, 0f), 3.8f, "cut_pre2_a",
                    () => { SetPose(Pose.Phone); ShowDog(true); PlaceDog(buba, 0.3f); rings = 2; ringT = 0f; callL = Gfx.Text(hero, "Bragança", 0.22f, new Color(1f, 0.95f, 0.6f), new Vector3(0.1f, 2.1f, 0f)); });
                Add(C(-0.5f, 1.5f, 3.6f), C(1.5f, 1.3f, 3.0f), V(2f, 0.4f, -0.8f), V(2f, 0.4f, -0.8f), 4.4f, "cut_pre2_b",
                    () => { ClearLabel(); SetPose(Pose.Idle); MakeCake(V(2.3f, 0f, -0.9f)); TrotDog(V(-0.6f, 0f, 1.0f), V(1.8f, 0f, -0.6f), 4.0f); });
                Close("cut_pre2_c", Pose.Jump);
                break;
            case "post2":
                Close("cut_post2_a", Pose.Cheer);
                Add(C(0.2f, 1.5f, 2.3f), C(0.1f, 1.55f, 1.6f), V(0f, 1.5f, 0f), V(0f, 1.5f, 0f), 4.2f, "cut_post2_b",
                    () => { SetPose(Pose.Phone); g.Audio.Ding(); callL = Gfx.Text(hero, Loc.T("cut_newmsg"), 0.2f, new Color(1f, 0.95f, 0.6f), new Vector3(0.1f, 2.1f, 0f)); });
                break;

            case "pre3":
                Add(C(0.8f, 0.7f, 3.4f), C(1.6f, 0.6f, 2.6f), V(1.4f, 0.2f, 0.5f), V(1.4f, 0.25f, 0.5f), 4.2f, "cut_pre3_a",
                    () => { SetPose(Pose.Idle); ShowDog(true); PlaceDog(buba, 0.5f); MakeChillies(V(1.0f, 0f, 1.0f)); g.Audio.Bark(); });
                Add(C(-3.0f, 2.2f, 5.0f), C(2.5f, 1.8f, 4.4f), V(1.4f, 0.4f, 0.5f), V(1.4f, 0.4f, 0.5f), 4.4f, "cut_pre3_b",
                    () => { MakeStink(buba); g.Audio.Splat(); });
                Add(C(-0.6f, 0.5f, 2.2f), C(0f, 0.7f, 1.8f), V(0f, 1.5f, 0f), V(0f, 1.7f, 0f), 4.0f, "cut_pre3_c",
                    () => { SetPose(Pose.Jump); });
                break;
            case "post3":
                Close("cut_post3_a", Pose.Idle);
                Add(C(-0.5f, 1.5f, 3.6f), C(0.5f, 1.4f, 3.0f), V(-2.0f, 1.0f, -1.8f), V(-2.0f, 1.0f, -1.8f), 4.0f, "cut_post3_b",
                    () => { WalkErm(V(-3.6f, 0f, -3.4f), V(-2.0f, 0f, -2.0f), 3.2f); erm.ShowBang(true); g.Audio.Ding(); }, true);
                break;

            case "pre4":
                Add(C(-0.6f, 1.2f, 2.4f), C(0f, 1.1f, 1.7f), V(0f, 1.1f, 0f), V(0f, 1.0f, 0f), 4.4f, "cut_pre4_a",
                    () => { SetPose(Pose.Idle); ShowDog(true); PlaceDog(buba, 0.3f); MakeSmoke(); });
                Add(C(2.2f, 0.9f, 2.2f), C(1.9f, 0.8f, 1.8f), V(1.4f, 0.5f, 0.5f), V(1.4f, 0.55f, 0.5f), 4.0f, "cut_pre4_b",
                    () =>
                    {
                        PlaceDog(buba, 0.2f); g.Audio.Pop();
                        var halo = Gfx.Ring(stage, 0.13f, 0.014f, UiKit.Gold, buba + new Vector3(0f, 0.85f, 0f), 1f, true);
                    }, false, true);
                Add(C(-0.5f, 1.5f, 3.6f), C(0.4f, 1.5f, 3.2f), V(1.8f, 1f, -2.2f), V(1.8f, 1f, -2.2f), 4.4f, "cut_pre4_c",
                    () =>
                    {
                        NeedErm(V(1.8f, 0f, -2.2f)); erm.Rotation = new Vector3(0f, Mathf.Atan2(-1.8f, 2.2f), 0f);
                        erm.SetArm(-1.4f); erm.ShowBang(true); g.Audio.Ding();
                    }, true);
                break;

            case "endingA":
                Add(C(2.0f, 1.6f, 4.0f), C(1.0f, 1.5f, 3.2f), ep, ep, 4.6f, "cut_endA1",
                    () => { SetPose(Pose.Idle); ShowDog(true); PlaceDog(buba, 0.4f); WalkErm(V(-5f, 0f, -4.5f), ep, 4.2f); erm.SetArm(-1.4f); }, true);
                Add(C(-1.0f, 1.55f, 0.6f), C(-1.2f, 1.55f, 0.2f), ep + new Vector3(0f, 1.5f, 0f), ep + new Vector3(0f, 1.5f, 0f), 3.8f, "cut_endA2",
                    () => { ErmAt(ep); erm.SetArm(0f); g.Audio.Pop(); });
                Add(C(-1.0f, 0.3f, 0.9f), C(-1.2f, 0.2f, 0.5f), ep + new Vector3(0f, 0.15f, 0.4f), ep + new Vector3(0f, 0.15f, 0.4f), 4.0f, "cut_endA3",
                    () =>
                    {
                        Vector3 bp = V(-0.4f, 0f, -0.4f);
                        PlaceDog(bp, Mathf.Atan2(ep.X - bp.X, ep.Z - bp.Z));
                    });
                Add(C(0.5f, 1.2f, 3.2f), C(0.2f, 1.0f, 2.6f), V(-1.0f, 0.6f, -0.6f), V(-1.0f, 0.5f, -0.8f), 4.4f, "cut_endA4",
                    () => { MakePoop(ep + new Vector3(0.05f, 0f, 0.65f)); g.Audio.Splat(); erm.ShowBang(true); SetPose(Pose.Faint); });
                AddCard(4.5f, () => { });
                break;

            case "endingB":
                Add(C(2.0f, 1.6f, 4.0f), C(1.0f, 1.5f, 3.2f), ep, ep, 4.6f, "cut_endB1",
                    () => { SetPose(Pose.Idle); ShowDog(true); PlaceDog(buba, 0.4f); WalkErm(V(-5f, 0f, -4.5f), ep, 4.2f); }, true);
                Add(C(0.4f, 1.3f, 3.2f), C(0.1f, 1.3f, 2.9f), buba + new Vector3(0f, 0.5f, 0f), ep + new Vector3(0f, 1.3f, 0f), 4.4f, "cut_endB2",
                    () => { ErmAt(ep); erm.ShowBang(true); });
                Add(C(-0.7f, 1.55f, 2.3f), C(0f, 1.5f, 1.7f), V(0f, 1.4f, 0f), V(0f, 1.4f, 0f), 4.0f, "cut_endB3",
                    () => { erm.ShowBang(false); foreach (var a in apronParts) a.Visible = false; foreach (var e in ears) e.Visible = true; g.Audio.Pop(); });
                Add(C(0f, 1.8f, 4.2f), C(0.5f, 2.0f, 4.8f), V(-0.5f, 0.8f, -0.6f), V(-0.5f, 0.8f, -0.6f), 4.2f, "cut_endB4",
                    () => { SetPose(Pose.Cheer); g.Audio.Bark(); });
                Add(C(0.3f, 1.6f, 4.4f), C(0f, 1.2f, 3.6f), V(-0.6f, 0.3f, -0.4f), V(-0.6f, 0.3f, -0.4f), 4.6f, "cut_endB5",
                    () =>
                    {
                        SetPose(Pose.Faint);
                        erm.Rotation = new Vector3(-1.45f, 0f, 0f); erm.Position = ep + new Vector3(0f, 0.15f, 0f);
                        FloatText(V(0f, 0.9f, 0.4f), Loc.T("cut_haha"), new Color(1f, 0.95f, 0.6f));
                        FloatText(ep + new Vector3(0f, 0.9f, 0.5f), Loc.T("cut_haha"), new Color(1f, 0.9f, 1f));
                        g.Audio.Win();
                    });
                AddCard(4.5f, () => { });
                break;
        }
        if (shots.Count == 0) Add(C(0f, 1.6f, 4f), C(0f, 1.6f, 4f), V(0f, 1f, 0f), V(0f, 1f, 0f), 0.1f, "");
    }

    // ------------------------------------------------------------------ playback
    void Next()
    {
        if (finished) return;
        idx++;
        if (idx >= shots.Count) { Finish(); return; }
        t = 0f;
        var s = shots[idx];
        capPanel.Visible = !s.Card && s.Cap != "";
        cardRect.Visible = s.Card;
        if (s.Card) cardRect.Color = new Color(0f, 0f, 0f, 0f);
        caption.Text = s.Cap == "" ? "" : Loc.T(s.Cap);
        caption.VisibleRatio = 0f;
        if (s.Start != null) { try { s.Start(); } catch (Exception ex) { GD.PrintErr("Cutscene shot failed: " + ex); } }
        UpdateCamera(0f);
    }

    void UpdateCamera(float u)
    {
        var s = shots[idx];
        float e = u * u * (3f - 2f * u);
        cam.Position = s.A.Lerp(s.B, e);
        Vector3 look = (s.LookErm && erm != null) ? erm.Position + new Vector3(0f, 1.1f, 0f)
            : s.LookDog ? g.Dog.Position + new Vector3(0f, 0.5f, 0f) : s.LookA.Lerp(s.LookB, e);
        if (look.DistanceTo(cam.Position) > 0.05f) cam.LookAt(look, Vector3.Up);
    }

    public override void _Process(double delta)
    {
        if (finished || idx < 0 || idx >= shots.Count) return;
        float dt = (float)delta;
        clock += dt; t += dt; poseT += dt;
        var s = shots[idx];

        // the hero
        float by = 0f;
        float ra = 0f, la = 0f;
        phone.Visible = pose == Pose.Phone;
        switch (pose)
        {
            case Pose.Idle: by = 0.008f * Mathf.Sin(clock * 2f); break;
            case Pose.Phone: ra = Mathf.Lerp(0f, -2.5f, Mathf.Min(1f, poseT * 2.5f)); by = 0.008f * Mathf.Sin(clock * 2f); break;
            case Pose.Jump: by = poseT < 1.4f ? Mathf.Abs(Mathf.Sin(poseT * 7f)) * 0.22f : 0f; ra = poseT < 1.4f ? -2.6f : 0f; la = ra; break;
            case Pose.Cheer: by = Mathf.Abs(Mathf.Sin(clock * 6f)) * 0.16f; ra = -2.8f; la = -2.8f; break;
            case Pose.Faint: by = 0.12f * Mathf.Min(1f, poseT * 2.5f); ra = 0.3f; la = 0.3f; break;
        }
        hero.Position = S + new Vector3(0f, by, 0f);
        hero.Rotation = pose == Pose.Faint ? new Vector3(-1.45f * Mathf.Min(1f, poseT * 2.5f), 0f, 0f) : Vector3.Zero;
        armR.Rotation = new Vector3(ra, 0f, 0f); armL.Rotation = new Vector3(la, 0f, la == 0f ? -0.3f : 0f);   // at rest the left hand holds the mop

        // phone ringing
        if (rings > 0)
        {
            ringT -= dt;
            if (ringT <= 0f) { g.Audio.Ding(); rings--; ringT = 0.9f; }
        }

        // Buba trotting across (the walk animation only plays while the level is in its title state)
        if (dogTrot)
        {
            dogT += dt;
            float k = Mathf.Min(1f, dogT / dogDur);
            g.Dog.Position = dogFrom.Lerp(dogTo, k);
            g.Dog.Moving = k < 1f;
        }

        // Dona Ermelinda walking in
        if (ermWalk && erm != null)
        {
            ermT += dt;
            float k = Mathf.Min(1f, ermT / ermDur);
            erm.Position = ermFrom.Lerp(ermTo, k) + new Vector3(0f, k < 1f ? Mathf.Abs(Mathf.Sin(clock * 8f)) * 0.04f : 0f, 0f);
            Vector3 d = ermTo - ermFrom;
            erm.Rotation = new Vector3(0f, k < 1f ? Mathf.Atan2(d.X, d.Z) : 0f, 0f);
            if (k >= 1f) ermWalk = false;
        }

        for (int i = 0; i < puffs.Count; i++)
        {
            var p = puffs[i]; if (!GodotObject.IsInstanceValid(p)) continue;
            float f = (clock * 0.45f + i / (float)puffs.Count) % 1f;
            float side = (i % 2 == 0) ? -0.29f : 0.29f;
            p.Position = S + new Vector3(side + 0.05f * Mathf.Sin(clock * 3f + i), 0.8f + f * 0.7f, 0.05f);
            p.Scale = Vector3.One * (0.6f + f * 1.4f);
        }
        for (int i = 0; i < stink.Count; i++)
            if (GodotObject.IsInstanceValid(stink[i])) stink[i].Scale = Vector3.One * (1f + 0.15f * Mathf.Sin(clock * 4f + i));
        if (s.Card) cardRect.Color = new Color(0f, 0f, 0f, Mathf.Clamp(t / 0.8f, 0f, 1f));
        caption.VisibleRatio = Mathf.Clamp(t / 1.4f, 0f, 1f);
        UpdateCamera(Mathf.Clamp(t / s.Dur, 0f, 1f));
        if (t >= s.Dur) Next();
    }

    public override void _Input(InputEvent e)
    {
        if (finished) return;
        if (e is InputEventKey k && k.Pressed && !k.Echo)
        {
            if (k.Keycode == Key.Escape) { GetViewport().SetInputAsHandled(); Finish(); }
            else if (k.Keycode == Key.Space || k.Keycode == Key.Enter || k.Keycode == Key.Right) { GetViewport().SetInputAsHandled(); Next(); }
        }
    }

    // ------------------------------------------------------------------ the end
    void Finish()
    {
        if (finished) return;
        finished = true;
        try
        {
            if (g != null && GodotObject.IsInstanceValid(g))
            {
                if (g.Dog != null) { g.Dog.Position = dogPos; g.Dog.Ang = dogAng; g.Dog.Moving = false; g.Dog.Visible = dogVis; }
                if (g.Cam != null) { g.Cam.Visible = true; g.Cam.Current = true; }
                if (g.Ui != null) g.Ui.Visible = uiWas;
            }
        }
        catch (Exception ex) { GD.PrintErr("Cutscene cleanup failed: " + ex); }
        if (cam != null && GodotObject.IsInstanceValid(cam)) cam.QueueFree();
        if (stage != null && GodotObject.IsInstanceValid(stage)) stage.QueueFree();
        Active = false;
        var cb = done; done = null;
        QueueFree();
        if (cb != null) cb();
    }

    public override void _ExitTree()
    {
        // the level was reloaded while a cutscene was running: do not leave the flag set
        if (!finished) { finished = true; Active = false; }
    }
}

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
        public float Dur;
        public string Cap;              // caption key
        public Action Start;
    }

    enum Pose { Idle, Phone, Jump, Cheer }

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
        dogPos = g.Dog.Position; dogAng = g.Dog.Ang;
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
        var panel = new PanelContainer(); panel.MouseFilter = Control.MouseFilterEnum.Ignore; UiKit.StylePanel(panel); cc.AddChild(panel);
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
    Node3D BuildHero()
    {
        var h = new Node3D();
        var skin = Cfg.Hex("#f1c9a5"); var shirt = Cfg.Hex("#3fa7a0"); var pants = Cfg.Hex("#3d4f7a"); var hair = Cfg.Hex("#5a3b24");
        Gfx.Box(h, new Vector3(0.13f, 0.8f, 0.15f), pants, new Vector3(-0.1f, 0.4f, 0f));
        Gfx.Box(h, new Vector3(0.13f, 0.8f, 0.15f), pants, new Vector3(0.1f, 0.4f, 0f));
        Gfx.Box(h, new Vector3(0.15f, 0.07f, 0.26f), Cfg.Hex("#2b2230"), new Vector3(-0.1f, 0.035f, 0.05f));
        Gfx.Box(h, new Vector3(0.15f, 0.07f, 0.26f), Cfg.Hex("#2b2230"), new Vector3(0.1f, 0.035f, 0.05f));
        Gfx.Box(h, new Vector3(0.46f, 0.62f, 0.26f), shirt, new Vector3(0f, 1.1f, 0f));
        Gfx.Sphere(h, 0.17f, skin, new Vector3(0f, 1.62f, 0f), 1f, false, 14);
        Gfx.Sphere(h, 0.175f, hair, new Vector3(0f, 1.7f, -0.035f), 1f, false, 12);
        for (int s = -1; s <= 1; s += 2)
        {
            Gfx.Sphere(h, 0.032f, Colors.White, new Vector3(s * 0.065f, 1.64f, 0.14f), 1f, false, 8);
            Gfx.Sphere(h, 0.016f, new Color(0.07f, 0.07f, 0.07f), new Vector3(s * 0.065f, 1.64f, 0.17f), 1f, false, 6);
        }
        Gfx.Sphere(h, 0.03f, Cfg.Hex("#e0a98a"), new Vector3(0f, 1.6f, 0.17f), 1f, false, 8);
        Gfx.Box(h, new Vector3(0.15f, 0.03f, 0.03f), hair, new Vector3(0f, 1.55f, 0.165f));          // moustache
        armR = new Node3D(); armR.Position = new Vector3(0.29f, 1.38f, 0f); h.AddChild(armR);
        Gfx.Box(armR, new Vector3(0.09f, 0.55f, 0.09f), shirt, new Vector3(0f, -0.27f, 0f));
        Gfx.Sphere(armR, 0.055f, skin, new Vector3(0f, -0.58f, 0f), 1f, false, 8);
        phone = Gfx.Box(armR, new Vector3(0.05f, 0.1f, 0.016f), new Color(0.08f, 0.08f, 0.1f), new Vector3(0f, -0.62f, 0.05f));
        phone.Visible = false;
        armL = new Node3D(); armL.Position = new Vector3(-0.29f, 1.38f, 0f); h.AddChild(armL);
        Gfx.Box(armL, new Vector3(0.09f, 0.55f, 0.09f), shirt, new Vector3(0f, -0.27f, 0f));
        Gfx.Sphere(armL, 0.055f, skin, new Vector3(0f, -0.58f, 0f), 1f, false, 8);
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

    void Add(Vector3 a, Vector3 b, Vector3 la, Vector3 lb, float dur, string cap, Action start = null, bool lookErm = false)
    {
        shots.Add(new Shot { A = a, B = b, LookA = la, LookB = lb, Dur = dur, Cap = cap, Start = start, LookErm = lookErm });
    }

    void BuildShots()
    {
        Vector3 buba = V(1.4f, 0f, 0.5f);
        if (id == "intro")
        {
            Add(C(-2.5f, 1.7f, 4.2f), C(1.0f, 1.5f, 3.4f), V(0f, 1f, 0f), V(0.3f, 1f, 0f), 4.4f, "cut_intro1",
                () => { SetPose(Pose.Idle); PlaceDog(buba, 0.5f); });
            Add(C(0.3f, 1.5f, 2.3f), C(0.1f, 1.55f, 1.5f), V(0f, 1.45f, 0f), V(0f, 1.5f, 0f), 3.6f, "cut_intro2",
                () => { SetPose(Pose.Phone); rings = 3; ringT = 0f; });
            Add(C(0.9f, 1.6f, 1.7f), C(0.5f, 1.6f, 1.3f), V(0f, 1.6f, 0f), V(0f, 1.6f, 0f), 3.8f, "cut_intro3",
                () => { callL = Gfx.Text(hero, Loc.T("cut_calling"), 0.2f, new Color(1f, 0.95f, 0.6f), new Vector3(0.1f, 2.1f, 0f)); });
            Add(V(2.3f, 0.9f, 2.1f), V(1.9f, 0.8f, 1.7f), V(1.4f, 0.55f, 0.5f), V(1.4f, 0.6f, 0.5f), 4.2f, "cut_intro4",
                () => { if (callL != null) callL.QueueFree(); callL = null; SetPose(Pose.Jump); g.Audio.Bark(); });
        }
        else if (id.StartsWith("pre"))
        {
            string n = id.Substring(3);
            Add(C(-3.5f, 2.4f, 5.0f), C(3.0f, 1.8f, 4.2f), V(2f, 0.3f, -5f), V(-2f, 0.3f, -5f), 4.2f, "cut_pre" + n + "_a",
                () => { SetPose(Pose.Idle); TrotDog(V(-3.5f, 0f, -2.0f), V(3.5f, 0f, -2.0f), 4.4f); });
            Add(C(-0.8f, 1.55f, 2.5f), C(0f, 1.5f, 1.8f), V(0f, 1.45f, 0f), V(0f, 1.45f, 0f), 3.8f, "cut_pre" + n + "_b",
                () =>
                {
                    PlaceDog(buba, 0.3f);
                    if (n == "4") { NeedErm(V(1.8f, 0f, -2.2f)); erm.Rotation = new Vector3(0f, Mathf.Atan2(-1.8f, 2.2f), 0f); erm.ShowBang(true); g.Audio.Ding(); }
                });
        }
        else if (id.StartsWith("post"))
        {
            string n = id.Substring(4);
            Add(C(-2.0f, 1.4f, 3.4f), C(2.0f, 1.2f, 3.0f), V(0f, 1f, 0f), V(0f, 1f, 0f), 3.8f, "cut_post" + n + "_a",
                () => { SetPose(Pose.Cheer); PlaceDog(buba, 0.4f); });
            Add(C(1.8f, 0.9f, 2.3f), C(1.4f, 0.8f, 1.9f), V(1.4f, 0.5f, 0.5f), V(1.4f, 0.55f, 0.5f), 3.8f, "cut_post" + n + "_b",
                () =>
                {
                    SetPose(Pose.Idle);
                    if (n == "3") { WalkErm(V(-3.4f, 0f, -3.2f), V(-2.0f, 0f, -2.0f), 3.2f); erm.ShowBang(true); g.Audio.Ding(); }
                    else g.Audio.Bark();
                });
        }
        else if (id == "ending")
        {
            Add(C(2.0f, 1.6f, 4.0f), C(1.0f, 1.5f, 3.2f), V(-1.5f, 1f, -1.5f), V(-1.5f, 1f, -1.2f), 4.6f, "cut_end1",
                () => { SetPose(Pose.Idle); PlaceDog(buba, 0.4f); WalkErm(V(-5f, 0f, -4.5f), V(-1.4f, 0f, -1.2f), 4.2f); }, true);
            Add(V(-1.0f, 1.0f, 0.7f), V(-1.2f, 0.95f, 0.3f), V(-1.2f, 0.9f, -0.8f), V(-1.2f, 0.9f, -0.8f), 3.8f, "cut_end2",
                () => { NeedErm(V(-1.4f, 0f, -1.2f)); erm.SetArm(-1.4f); });
            Add(V(-1.3f, 1.55f, 0.7f), V(-1.35f, 1.55f, 0.4f), V(-1.4f, 1.52f, -1.2f), V(-1.4f, 1.52f, -1.2f), 4.0f, "cut_end3",
                () => { erm.SetArm(0f); g.Audio.Pop(); });
            Add(C(0.5f, 1.2f, 3.2f), C(0.2f, 1.0f, 2.6f), V(-1.0f, 0.5f, -0.6f), V(-1.0f, 0.4f, -0.8f), 4.4f, "cut_end4",
                () => { PlaceDog(V(-0.6f, 0f, -0.8f), 3.9f); MakePoop(V(-1.15f, 0f, -0.85f)); g.Audio.Splat(); erm.ShowBang(true); SetPose(Pose.Cheer); });
            Add(C(0f, 1.8f, 4.5f), C(0f, 2.2f, 5.5f), V(-0.5f, 0.8f, -0.5f), V(-0.5f, 0.8f, -0.5f), 4.0f, "cut_end5",
                () => { g.Audio.Win(); });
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
        Vector3 look = (s.LookErm && erm != null) ? erm.Position + new Vector3(0f, 1.1f, 0f) : s.LookA.Lerp(s.LookB, e);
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
        }
        hero.Position = S + new Vector3(0f, by, 0f);
        armR.Rotation = new Vector3(ra, 0f, 0f); armL.Rotation = new Vector3(la, 0f, 0f);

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
                if (g.Dog != null) { g.Dog.Position = dogPos; g.Dog.Ang = dogAng; g.Dog.Moving = false; }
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

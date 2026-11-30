using Godot;
using System.Collections.Generic;

// Tiny persistent progress/settings store (user://save.cfg).
public static class Save
{
    const string Path = "user://save.cfg";
    public static int Unlocked = 1;        // highest level the player may start
    public static bool Minimap = true;
    public static bool MusicMuted = false, SfxMuted = false;
    public static float MusicVol = 1f, SfxVol = 1f;      // 0..1, set in Settings
    public static int Coins = 0;
    public static readonly HashSet<string> Owned = new HashSet<string>();
    static bool loaded;

    public static void Load()
    {
        if (loaded) return;
        loaded = true;
        try
        {
            var cf = new ConfigFile();
            if (cf.Load(Path) != Error.Ok) return;
            Unlocked = Mathf.Clamp(cf.GetValue("progress", "unlocked", 1).AsInt32(), 1, Cfg.MaxLevel);
            Minimap = cf.GetValue("settings", "minimap", true).AsBool();
            bool old = cf.GetValue("settings", "muted", false).AsBool();   // older saves had one mute for everything
            MusicMuted = cf.GetValue("settings", "music_muted", old).AsBool();
            SfxMuted = cf.GetValue("settings", "sfx_muted", old).AsBool();
            MusicVol = Mathf.Clamp((float)cf.GetValue("settings", "music_vol", 1.0).AsDouble(), 0f, 1f);
            SfxVol = Mathf.Clamp((float)cf.GetValue("settings", "sfx_vol", 1.0).AsDouble(), 0f, 1f);
            Coins = Mathf.Max(0, cf.GetValue("shop", "coins", 0).AsInt32());
            foreach (var id in cf.GetValue("shop", "owned", "").AsString().Split(',')) if (id != "") Owned.Add(id);
        }
        catch { }
    }

    public static void Store()
    {
        try
        {
            var cf = new ConfigFile();
            cf.Load(Path);
            cf.SetValue("progress", "unlocked", Unlocked);
            cf.SetValue("settings", "minimap", Minimap);
            cf.SetValue("settings", "music_muted", MusicMuted);
            cf.SetValue("settings", "sfx_muted", SfxMuted);
            cf.SetValue("settings", "music_vol", MusicVol);
            cf.SetValue("settings", "sfx_vol", SfxVol);
            cf.SetValue("shop", "coins", Coins);
            cf.SetValue("shop", "owned", string.Join(",", Owned));
            cf.Save(Path);
        }
        catch { }
    }

    public static void Unlock(int level)
    {
        level = Mathf.Min(level, Cfg.MaxLevel);
        if (level > Unlocked) { Unlocked = level; Store(); }
    }
}

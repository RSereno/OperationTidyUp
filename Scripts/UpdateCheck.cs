using Godot;

// Asks GitHub once per run whether a newer release exists and remembers the answer for the menu.
// Repo: Cfg.Repo. The game version is `application/config/version` in project.godot (bump it with every release, e.g. 0.66 for the release tagged v0.66).
// Everything fails silently (no internet, rate limit, bad JSON): the game just does not show the update button.
public partial class UpdateCheck : Node
{
    public static string Latest = "";          // newest release tag found, e.g. "v0.67"
    public static string Url = "";             // page of that release
    public static bool Newer;                  // true when Latest is newer than this build
    static bool started;

    public static string Current
    {
        get { var v = ProjectSettings.GetSetting("application/config/version", "0.0").ToString(); return v; }
    }

    // starts the request the first time only; onDone runs when an answer arrives (only when an update exists)
    public static void Run(Node host, System.Action onDone)
    {
        if (started) return;
        started = true;
        var http = new HttpRequest();
        http.Timeout = 8.0;
        host.AddChild(http);
        http.RequestCompleted += (result, code, headers, body) =>
        {
            try
            {
                if (result == (long)HttpRequest.Result.Success && code == 200)
                {
                    var json = new Json();
                    if (json.Parse(body.GetStringFromUtf8()) == Error.Ok && json.Data.VariantType == Variant.Type.Dictionary)
                    {
                        var d = json.Data.AsGodotDictionary();
                        string tag = d.ContainsKey("tag_name") ? d["tag_name"].ToString() : "";
                        string url = d.ContainsKey("html_url") ? d["html_url"].ToString() : "";
                        if (tag != "" && IsNewer(tag, Current))
                        {
                            Latest = tag; Url = url != "" ? url : "https://github.com/" + Cfg.Repo + "/releases/latest"; Newer = true;
                            if (onDone != null) onDone();
                        }
                    }
                }
                else GD.Print("UpdateCheck: no answer (" + result + ", HTTP " + code + ")");
            }
            catch (System.Exception ex) { GD.PrintErr("UpdateCheck failed: " + ex.Message); }
            http.QueueFree();
        };
        var err = http.Request("https://api.github.com/repos/" + Cfg.Repo + "/releases/latest", new[] { "User-Agent: OperationTidyUp", "Accept: application/vnd.github+json" });
        if (err != Error.Ok) { GD.Print("UpdateCheck: request not sent (" + err + ")"); http.QueueFree(); }
    }

    // "v0.67" vs "0.66": compares the numbers part by part
    public static bool IsNewer(string a, string b)
    {
        var pa = Parts(a); var pb = Parts(b);
        for (int i = 0; i < System.Math.Max(pa.Length, pb.Length); i++)
        {
            int x = i < pa.Length ? pa[i] : 0, y = i < pb.Length ? pb[i] : 0;
            if (x != y) return x > y;
        }
        return false;
    }

    static int[] Parts(string v)
    {
        v = v.Trim().TrimStart('v', 'V');
        int cut = v.IndexOfAny(new[] { '-', '+', ' ' });
        if (cut >= 0) v = v.Substring(0, cut);
        var bits = v.Split('.');
        var r = new int[bits.Length];
        for (int i = 0; i < bits.Length; i++) int.TryParse(bits[i], out r[i]);
        return r;
    }
}

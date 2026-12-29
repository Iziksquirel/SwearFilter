using AddOnsMenuEntry;
using ChaosGate;

namespace SwearFilter;

// Saved to data\pluginConfigs\SwearFilter\config.json.
public sealed class Config
{
    public bool On { get; set; } = true;
    public bool Mild { get; set; } = false;
    public string Extra { get; set; } = "";
    public string Leave { get; set; } = "";
}

// Stars over swear words in the chat, on this screen. The switches are in the plugin's settings, and on the page of AddOns Menu if that is installed.
public sealed class Plugin : IChaosPlugin
{
    private const string Failed = "Swear Filter is NOT working: the chat is shown as it is. If the game was just updated, the addon needs an update too.";
    private const int Longest = 1000;

    private PluginContext _ctx = null!;
    private Config _config = new();
    private readonly Filter _filter = new();
    private AddOnsEntry? _entry;
    private bool _tried;
    private long _typed;                                              // when the word boxes last changed, 0 = in use

    public bool HasSettings => true;

    public void Initialize(PluginContext context)
    {
        _ctx = context;
        _config = _ctx.LoadConfig<Config>() ?? new Config();
        _config.Extra ??= "";
        _config.Leave ??= "";
        _entry = new AddOnsEntry("SwearFilter", "Swear Filter", Options, (row, _) => Change(row));
        _ctx.Update += OnUpdate;
    }

    public void Dispose()
    {
        _ctx.Update -= OnUpdate;
        _entry?.Dispose();
        if (_typed != 0) _ctx.SaveConfig(_config);
        _filter.Dispose();
    }

    private string[] Options() => !_filter.Added
        ? ["Swear Filter\tNot working\tThe addon needs an update for this game version."]
        :
        [
            $"Swear Filter\t{AddOnsEntry.OnOff(_config.On)}\tStars over swear words in new chat, on your screen.",
            $"Milder words too\t{AddOnsEntry.OnOff(_config.Mild)}\tAlso words such as damn, crap and wtf.",
        ];

    private void Change(int row)
    {
        if (!_filter.Added) return;
        if (row == 0) _config.On = !_config.On;
        else if (row == 1) _config.Mild = !_config.Mild;
        Apply();
    }

    private void Apply()
    {
        _typed = 0;
        _filter.Use(_config.On ? Words.Pack(_config.Mild, _config.Extra, _config.Leave) : null);
        _ctx.SaveConfig(_config);
    }

    private void OnUpdate()
    {
        if (_typed != 0 && Environment.TickCount64 - _typed > 1000) Apply();
        if (_tried || !_ctx.Memory.Available) return;
        _tried = true;
        _ctx.Log.Info(_filter.Add(_ctx.Memory));
        if (_filter.Added) Apply();
        else _ctx.Notify("Swear Filter", Failed, NotifyKind.Error);
    }

    public void Draw() { }

    public void DrawSettings()
    {
        if (!_filter.Added)
        {
            Ui.TextWrapped(_tried ? Failed : "Waiting for the game...");
            return;
        }
        Box(0, "Star swear words in the chat", _config.On);
        Box(1, "Milder words too (damn, crap, wtf...)", _config.Mild);
        var extra = _config.Extra;
        if (Ui.InputText("More words to star", ref extra, Longest)) { _config.Extra = extra; _typed = Environment.TickCount64; }
        var leave = _config.Leave;
        if (Ui.InputText("Words to leave alone", ref leave, Longest)) { _config.Leave = leave; _typed = Environment.TickCount64; }
        Ui.TextWrapped("Put commas between words. \"moss\" stars only that word, \"moss*\" also longer ones such as mossy, and \"*moss*\" any word with it inside.");
        Ui.TextWrapped("Only your own screen changes, from the next message on. What you type is sent as you typed it. Board posts and names are not filtered.");
    }

    private void Box(int row, string label, bool on)
    {
        if (Ui.Checkbox(label, ref on)) Change(row);
    }
}

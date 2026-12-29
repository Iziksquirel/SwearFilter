using System.Collections.Concurrent;

namespace AddOnsMenuEntry;

/// <summary>
/// Puts an addon's options on the page of the "AddOns Menu" addon (in the game: main menu > AddOns). Copy this file into any plugin.
/// Neither addon needs the other: the list below is shared by all plugins in the game, uses only .NET's own types, and simply is not
/// looked at while AddOns Menu is not installed. Everything is called on the thread of ChaosGate's Update event.
/// </summary>
internal sealed class AddOnsEntry : IDisposable
{
    private const string Key = "ChaosGate.AddOnsMenu.Entries";
    private readonly string _name;
    private readonly object[] _entry;

    /// <param name="internalName">The plugin's InternalName.</param>
    /// <param name="title">The name shown, up to 28 letters.</param>
    /// <param name="options">The options now, up to 13, each "Label\tValue" or "Label\tValue\tone line about it" (28, 26 and 55 letters).</param>
    /// <param name="change">Called with an option's index and +1 for its next value or -1 for the one before.</param>
    public AddOnsEntry(string internalName, string title, Func<string[]> options, Action<int, int> change)
    {
        _name = internalName;
        _entry = [title, options, change];
        All[_name] = _entry;
    }

    public void Dispose() => All.TryRemove(new(_name, _entry));

    public static ConcurrentDictionary<string, object[]> All
    {
        get
        {
            var domain = AppDomain.CurrentDomain;
            lock (domain)
            {
                if (domain.GetData(Key) is ConcurrentDictionary<string, object[]> all) return all;
                domain.SetData(Key, all = new());
                return all;
            }
        }
    }

    public static string OnOff(bool on) => on ? "On" : "Off";
}

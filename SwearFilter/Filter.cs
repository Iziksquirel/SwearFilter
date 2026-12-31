using System.Buffers.Binary;
using System.Runtime.InteropServices;
using ChaosGate;

namespace SwearFilter;

/// <summary>
/// Everything that touches the game (dev/swear.c). It is only put in when the game code that it relies on looks exactly as in client
/// 0.1.825a. It changes messages that have arrived, before this game shows them. What the player types is sent as it is.
/// </summary>
internal sealed unsafe class Filter : IDisposable
{
    private const string ListSig = "55 41 57 41 56 41 55 41 54 56 57 53 48 81 EC 88 00 00 00 48 8D AC 24 80 00 00 00 48 C7 45 00 FE FF FF FF 44 89 C3 48 89 D7 48 89 CE";
    private const string NotesKey = "ChaosGate.SwearFilter.Notes";
    private const long List = 0x1406C2EA0, Place = 0x1406D7DF0, Back = 0x1406D7DF7;       // in 0.1.825a

    private void** _words;                                            // where the code finds the word list; null = off
    private CodePatch? _patch;

    public bool Added => _patch != null;

    /// <summary>Puts it in; returns what happened, for the log.</summary>
    public string Add(GameMemory mem)
    {
        var list = mem.Resolve("swearfilter.list", ListSig);
        if (list == 0) return "not found";
        foreach (var (at, want) in Code.Expected)
        {
            var now = new byte[want.Length];
            if (mem.ReadBytes((nint)(list + at), now) != now.Length || !now.AsSpan().SequenceEqual(want)) return $"different at {at:X}";
        }

        // This outlives the plugin, as the block does, since the game may still be in it when the plugin is turned off.
        if (!nint.TryParse(Environment.GetEnvironmentVariable(NotesKey), out var notes) || notes == 0)
        {
            notes = (nint)NativeMemory.AllocZeroed(16);
            Environment.SetEnvironmentVariable(NotesKey, notes.ToString());
        }
        _words = (void**)notes;
        Use(null);

        var block = (byte[])Code.Block.Clone();
        var table = BinaryPrimitives.ReadInt32LittleEndian(block.AsSpan(4));
        var place = (nint)(list + (Place - List));
        BinaryPrimitives.WriteInt64LittleEndian(block.AsSpan(table), notes);
        BinaryPrimitives.WriteInt64LittleEndian(block.AsSpan(table + 8), list + (Back - List));
        var cave = mem.WriteCodeCave("swear-filter", block.Length, _ => block);
        if (cave == 0) return "no room for the code";

        var old = new byte[5];
        if (mem.ReadBytes(place, old) != 5) return "not readable";
        var jump = new byte[5];
        jump[0] = 0xE9;
        BinaryPrimitives.WriteInt32LittleEndian(jump.AsSpan(1), checked((int)(cave + BinaryPrimitives.ReadInt32LittleEndian(block) - (place + 5))));
        _patch = mem.PatchCode(place, old, jump);
        return _patch == null ? "not changed" : "added";
    }

    /// <summary>The words to star from the next message on; null for none. A list that was in use is kept, as the game may be reading it.</summary>
    public void Use(byte[]? words)
    {
        if (_words == null) return;
        void* list = null;
        if (words != null)
        {
            list = NativeMemory.Alloc((nuint)words.Length);
            words.CopyTo(new Span<byte>(list, words.Length));
        }
        Volatile.Write(ref *(nint*)_words, (nint)list);
    }

    public void Dispose()
    {
        _patch?.Dispose();
        _patch = null;
        Use(null);
    }
}

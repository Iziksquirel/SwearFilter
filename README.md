# Swear Filter

A [ChaosGate](https://github.com/dotChaosGate/ChaosGate) plugin for .hack//Epitaph. It puts stars over swear words and slurs in chat. Only your own screen changes: what you type is sent as you typed it, and others see it as before.

- **Chat box and speech bubbles**, from the next message on.
- **Common ways around a filter** are caught too, such as swapped, drawn-out and spaced-out letters.
- **Milder words** (damn, crap, wtf...) are a separate switch, off at first.
- **Your own words:** add more words, or list some to leave alone. `moss` stars only that word, `moss*` also longer ones, `*moss*` any word with it inside.

Everything is set in the plugin's settings window. With [AddOns Menu](https://github.com/Iziksquirel/AddOnsMenu) the two switches are also in the game, under **AddOns > Swear Filter**.

## What it does not filter

- Board posts, player names, and messages from before it was turned on.
- Words it doesn't know. No list is complete, and the built-in one is mostly English.

With Flash Mail, new tells are saved with the stars in them.

## How it works

When chat messages arrive, the game puts them in a list, then adds them to the chat log and makes speech bubbles. The plugin goes over that list first and replaces the letters of listed words with stars. It changes only this copy in your own game's memory.

Nothing is sent, nothing is automated, and nothing is saved except the settings. No login data or server address is read.

One instruction is replaced with `GameMemory.PatchCode` by a jump to a block written with `GameMemory.WriteCodeCave`. Turning the plugin off restores it. No game files are changed.

- [`Words.cs`](SwearFilter/Words.cs) has the word lists, so it contains swear words and slurs.
- [`swear.c`](dev/swear.c) and [`entry.s`](dev/entry.s) are the source of the machine code in `Code.cs`. [`build.py`](dev/build.py) builds it with GCC.

Made for client 0.1.825a as updated on December 31, 2026. It is added only if the game code it relies on is exactly as in that version. After a game update it does nothing until it is updated, and a message says so.

## Build

With the .NET 8 SDK, against a ChaosGate checkout or an install:

```
dotnet build SwearFilter -c Release -p:ChaosGateRepo=<full path to a ChaosGate checkout>
dotnet build SwearFilter -c Release -p:ChaosGateFramework=<ChaosGate install>\framework
```

Written with AI (Claude).

## License

[MIT](LICENSE)

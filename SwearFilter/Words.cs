using System.Text;

namespace SwearFilter;

/// <summary>The words, and how they are handed to the code in the game. "word" is only that word; a * stands for more letters before or after it.</summary>
internal static class Words
{
    private const string Strong =
        "*fuck* fuk fuks fuking fuked fuker fck fcks fcking fcked fcker fcuk* phuck* fucc motherf mofo mofos mfer mfers " +
        "shit shits shitty shittier shittiest shitting shithead* shithole* shitface* shitpost* shitshow* shitload* *bullshit* *dipshit* *horseshit* *batshit* apeshit shyt " +
        "ass asses asshole* asshat* asswipe* dumbass* jackass* fatass* smartass* lardass* arse arses arsehole* azz azzhole* " +
        "*bitch* biatch* biotch* beotch* cunt cunts cunty bastard bastards cock cocks cocksuck* dick dicks dickhead* dickwad* " +
        "pussy pussies whore* slut sluts slutty twat twats wank wanks wanker* wanking tits titty titties jizz* cum cums cumming cumshot* " +
        "dildo* blowjob* handjob* piss pissed pissing pisses prick pricks rape raped rapes rapist* raping kys " +
        "nigger* nigga niggas niggaz *faggot* fag fags retard retards retarded kike* spic spics chink chinks gook gooks coon coons " +
        "tranny trannies wetback* dyke dykes paki pakis beaner beaners raghead* towelhead*";

    private const string Mild =
        "damn damned damnit dammit goddam* crap craps crappy badass* boob boobs douche* bollocks bugger* wtf wth stfu gtfo omfg lmfao* lmao ffs jfc milf milfs";

    private const int More = 1, Longer = 2, Leave = 4;               // letters before, letters after, a word that stays (as in dev/swear.c)

    /// <summary>Splits what a player typed: commas or new lines between the words.</summary>
    public static string[] Split(string text) =>
        text.Split(new[] { ',', ';', '\n', '\r', '\u3001' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>For each word its length, how it matches, and its letters; a 0 ends the list.</summary>
    public static byte[] Pack(bool mild, string extra, string leave)
    {
        var list = new List<byte>();
        foreach (var word in Split(leave)) Add(list, word.Trim('*'), Leave);
        foreach (var word in (mild ? Strong + " " + Mild : Strong).Split(' ').Concat(Split(extra)))
            Add(list, word.Trim('*'), (word.StartsWith('*') ? More : 0) | (word.EndsWith('*') ? Longer : 0));
        list.Add(0);
        return list.ToArray();
    }

    private static void Add(List<byte> list, string word, int how)
    {
        var letters = Encoding.UTF8.GetBytes(string.Concat(word.Trim().Select(c => char.IsAscii(c) ? char.ToLowerInvariant(c) : c)));
        if (letters.Length is < 2 or > 60) return;                    // one letter alone would star half the chat
        list.Add((byte)letters.Length);
        list.Add((byte)how);
        list.AddRange(letters);
    }
}

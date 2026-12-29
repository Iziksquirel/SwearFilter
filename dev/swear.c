// Puts stars over the listed words in chat messages. A message is 0xB8 bytes; its text is at +0x28, up to 120 bytes, ended by a 0 if shorter.
// The list: for each word its length, how it matches (below), its letters in small; a length of 0 ends it.
typedef unsigned char u8;
enum { SIZE = 0xB8, TEXT = 0x28, MAX = 120, MORE = 1, LONGER = 2, LEAVE = 4 };

static int lower(int c) { return c >= 'A' && c <= 'Z' ? c + 32 : c; }

// 2 = the letter itself, 1 = something written for it
static int same(int want, int c) {
    if (lower(c) == want) return 2;
    if (c == '0') return want == 'o';
    if (c == '1') return want == 'i' || want == 'l';
    if (c == '!') return want == 'i';
    if (c == '3') return want == 'e';
    if (c == '4' || c == '@') return want == 'a';
    if (c == '5' || c == '$') return want == 's';
    if (c == '7') return want == 't';
    return 0;
}

// Is this byte part of a word? Letters, digits, and the letters of Latin, Greek and Cyrillic outside ASCII. Japanese has no spaces, so there a word can start anywhere.
static int in_word(const u8 *t, int n, int i) {
    if (i < 0 || i >= n) return 0;
    int c = t[i];
    if (c >= 0x80 && c < 0xC0 && i > 0) c = t[i - 1];
    else if (c < 0x80) { c = lower(c); return (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'); }
    return c >= 0xC3 && c <= 0xD4;
}

// The word written here, with letters drawn out ("shiiit") or swapped ("sh1t"): where it ends, or 0. Numbers alone are no word.
static int plain(const u8 *t, int n, int i, const u8 *w, int len) {
    int letters = 0;
    for (int k = 0; k < len; k++, i++) {
        int s = i < n ? same(w[k], t[i]) : 0;
        if (!s) return 0;
        if (s == 2 || t[i] < '0' || t[i] > '9') letters = 1;
        if (w[k] < 0x80 && (k + 1 == len || w[k + 1] != w[k]))
        {
            int more = i;                                           // drawn out means three or more, so that "rapping" is not a word with one p
            while (more + 1 < n && lower(t[more + 1]) == lower(t[i])) more++;
            if (more > i && more >= 2 && lower(t[more - 2]) == lower(t[i])) i = more;
        }
    }
    return letters ? i : 0;
}

// The word with the same mark or space after every letter ("s.h.i.t"): where it ends, or 0
static int spaced(const u8 *t, int n, int i, const u8 *w, int len) {
    if (len < 3 || i + 2 * len - 1 > n) return 0;
    int mark = t[i + 1], letters = 0;
    if (mark != ' ' && mark != '.' && mark != '-' && mark != '_' && mark != '*' && mark != ',') return 0;
    for (int k = 0; k < len; k++, i += 2) {
        int s = same(w[k], t[i]);
        if (!s || w[k] >= 0x80 || (k + 1 < len && t[i + 1] != mark)) return 0;
        if (s == 2 || t[i] < '0' || t[i] > '9') letters = 1;
    }
    return letters ? i - 1 : 0;
}

__attribute__((noinline)) static int stays(const u8 *t, int from, int to, const u8 *list) {
    for (; list[0]; list += 2 + list[0])
        if (list[1] & LEAVE && plain(t, to, from, list + 2, list[0]) == to) return 1;
    return 0;
}

// Looks for a word that starts at i; stars it and returns where to go on
static int star(u8 *t, int n, int i, const u8 *list) {
    int first = !in_word(t, n, i - 1);
    for (const u8 *w = list; w[0]; w += 2 + w[0]) {
        int how = w[1], from = i, to;
        if (how & LEAVE) continue;
        if ((first || how & MORE) && (to = plain(t, n, i, w + 2, w[0])) && (how & LONGER || !in_word(t, n, to))) {
            while (in_word(t, n, from - 1)) from--;
            while (in_word(t, n, to)) to++;
        } else if (first && (to = spaced(t, n, i, w + 2, w[0])) && !in_word(t, n, to)) {
            int mark = t[i + 1];                                    // not in the middle of a longer word that is spelled out
            if (!(how & MORE) && i > 1 && t[i - 1] == mark && in_word(t, n, i - 2) && !in_word(t, n, i - 3)) continue;
            if (!(how & LONGER) && to + 1 < n && t[to] == mark && in_word(t, n, to + 1) && !in_word(t, n, to + 2)) continue;
        } else continue;
        if (stays(t, from, to, list)) continue;
        for (int k = from; k < to; k++) if (t[k] != ' ') t[k] = '*';
        return to;
    }
    return i + 1;
}

__attribute__((visibility("hidden"))) void filter(u8 *messages, long long count, const u8 *list) {
    if (!list || !messages || count <= 0 || count > 4096) return;
    for (; count; count--, messages += SIZE) {
        u8 *t = messages + TEXT;
        int n = 0;
        while (n < MAX && t[n]) n++;
        for (int i = 0; i < n;) i = t[i] >= 0x80 && t[i] < 0xC0 ? i + 1 : star(t, n, i, list);
    }
}

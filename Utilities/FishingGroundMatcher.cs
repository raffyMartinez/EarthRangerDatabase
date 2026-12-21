using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
/// <summary>
/// 
/// Obviously not made by me but by my twin - Gemini
/// 
/// The code here is to resolve noisy, bilingual Philippine fishing ground names, 
/// where typed inputs contain English nautical abbreviations (shl, bk, rk), 
/// Tagalog/Bisaya maritime shorthand (bhr, tkt, bto, pl, pta), 
/// phonetic vowel/consonant shifts (o/u, e/i, c/k, p/f, b/v), 
/// glottal-stop punctuation (da-an vs daan), 
/// and word-order swaps ("Reef Apo" vs "Apo Reef"). This is known as fuzzy entity resolution
/// 
/// Fuzzy entity resolution is the process of linking messy, inconsistent records that refer to the same 
/// real-world thing—like a person, place, vessel, or SKU—using approximate (fuzzy) similarity alongside 
/// broader record context and clustering. Rather than stopping at a pairwise similarity score, 
/// it groups records into canonical entities with provenance and ongoing updates
/// 
/// Here is the complete, consolidated C# class combining everything discussed—pre-caching your master list for speed, 
/// handling all English + Tagalog/Bisaya abbreviations, 
/// normalizing Philippine phonetics, 
/// scoring with Damerau-Levenshtein + Jaro-Winkler + Token-Sort, 
/// returning null with top 5 near-misses below a threshold, 
/// and safely adding confirmed new names.
/// 
/// 
/// How the Workflow Runs End-to-End

/// 1. Initialize once. Load your master list into var matcher = new FishingGroundMatcher(masterList); 
/// so every master entry's normalized and phonetic forms are pre-cached in memory.
/// 2. Query typed input. Call string match = matcher.FindMostLikelyMatch(userInput, out var top5, minScoreThreshold: 70);.
/// 3.Handle the result:
///	• If match != null: Accept or auto-fill match (e.g., "tkt batu" -> "Takot Bato").
///	• If match == null: Show the user the top5 near-misses so they can pick one if it was a heavy typo, 
///	  or let them click "Add New" to call matcher.TryAddNewFishingGround(userInput, out string added).
/// If you're ready to integrate this into your app, let me know:
/// • How your master list is stored (e.g., CSV, SQLite, PostgreSQL, or a shapefile attribute table) so I can show
///  how to persist GetMasterList() updates
/// • If you want to test it against 10–20 sample messy entries from your actual catch logs to fine-tune the 70 threshold
/// </summary>
public class FishingGroundMatcher
{
    private class MasterEntry
    {
        public string OriginalName { get; set; }
        public string Clean { get; set; }
        public string Phonetic { get; set; }
        public string SortedPhonetic { get; set; }
    }

    private readonly List<MasterEntry> _entries = new List<MasterEntry>();

    private static readonly Dictionary<string, string> MaritimeAbbreviations =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // English Nautical Chart Abbreviations
            { "is", "island" }, { "isl", "island" }, { "isld", "island" }, { "isls", "islands" },
            { "ist", "islet" }, { "rk", "rock" }, { "rks", "rocks" },
            { "rf", "reef" }, { "rfs", "reefs" }, { "shl", "shoal" }, { "shls", "shoals" },
            { "bk", "bank" }, { "bks", "banks" }, { "ldg", "ledge" }, { "pinn", "pinnacle" },
            { "pt", "point" }, { "pts", "points" }, { "hd", "head" }, { "hdl", "headland" },
            { "cv", "cove" }, { "hr", "harbor" }, { "hbr", "harbor" }, { "anch", "anchorage" },
            { "ch", "channel" }, { "chan", "channel" }, { "pass", "passage" }, { "str", "strait" },
            { "ent", "entrance" }, { "cr", "creek" }, { "est", "estuary" }, { "lag", "lagoon" },
            { "bch", "beach" }, { "mt", "mount" }, { "mtn", "mountain" }, { "pk", "peak" },
            { "hl", "hill" }, { "lt", "light" }, { "ltho", "lighthouse" }, { "bcn", "beacon" },
            { "wk", "wreck" }, { "wks", "wrecks" },
            { "ne", "northeast" }, { "nw", "northwest" }, { "se", "southeast" }, { "sw", "southwest" },

            // Tagalog, Filipino & Bisaya Maritime Terms
            { "sta", "santa" }, { "sto", "santo" }, { "sn", "san" },
            { "brgy", "barangay" }, { "pob", "poblacion" }, { "sit", "sitio" },
            { "pta", "punta" }, { "bto", "bato" }, { "pl", "pulo" }, { "plo", "pulo" },
            { "bhr", "bahura" }, { "tkt", "takot" }, { "knt", "kantong" }, { "ktg", "kantong" },
            { "lwd", "lawod" }, { "mbw", "mabaw" }, { "llm", "lalom" }, { "mlm", "malalim" },
            { "luk", "luok" }, { "slg", "sulog" }, { "bkb", "bukana" },
            { "hun", "hunasan" }, { "hns", "hunasan" }, { "pnd", "punduhan" },
            { "gmy", "gamay" }, { "dko", "dako" }, { "mlt", "maliit" }, { "mlk", "malaki" }
        };

    private static readonly Regex AbbreviationRegex = new Regex(
        @"\b(" + string.Join("|", MaritimeAbbreviations.Keys.Select(Regex.Escape)) + @")\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Initializes and pre-normalizes the master list once for fast repeated lookups.
    /// </summary>
    public FishingGroundMatcher(IEnumerable<string> masterList)
    {
        if (masterList == null) return;

        foreach (string name in masterList.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct())
        {
            AddInternal(name);
        }
    }

    /// <summary>
    /// Returns the most likely fishing ground name if its score >= minScoreThreshold;
    /// otherwise returns null while still populating top5Matches with the closest candidates.
    /// </summary>
    public string FindMostLikelyMatch(
        string typedInput,
        out Dictionary<string, int> top5Matches,
        int minScoreThreshold = 70)
    {
        top5Matches = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(typedInput) || _entries.Count == 0)
        {
            return null;
        }

        string cleanInput = NormalizeBasic(typedInput);
        string phonInput = NormalizePhilippinePhonetics(cleanInput);
        string sortedPhonInput = SortTokens(phonInput);

        var ranked = _entries
            .Select(entry =>
            {
                int score = ComputeScore(
                    cleanInput, entry.Clean,
                    phonInput, entry.Phonetic,
                    sortedPhonInput, entry.SortedPhonetic);

                return new
                {
                    Name = entry.OriginalName,
                    Score = score,
                    LengthDiff = Math.Abs(entry.OriginalName.Length - typedInput.Trim().Length)
                };
            })
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.LengthDiff)
            .Take(5)
            .ToList();

        foreach (var item in ranked)
        {
            top5Matches[item.Name] = item.Score;
        }

        if (ranked.Count == 0 || ranked[0].Score < minScoreThreshold)
        {
            return null;
        }

        return ranked[0].Name;
    }

    /// <summary>
    /// Adds a newly confirmed fishing ground name to the active master list and pre-caches its forms.
    /// </summary>
    public bool TryAddNewFishingGround(string newName, out string standardizedName)
    {
        standardizedName = null;
        if (string.IsNullOrWhiteSpace(newName)) return false;

        string trimmed = Regex.Replace(newName.Trim(), @"\s+", " ");

        // 1. Store in a regular local variable first
        string candidateName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(trimmed.ToLower());

        // 2. Use the local variable inside the LINQ lambda (no CS1628 error)
        if (_entries.Any(e => string.Equals(e.OriginalName, candidateName, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        // 3. Assign to the 'out' parameter outside the lambda
        standardizedName = candidateName;
        AddInternal(standardizedName);
        return true;
    }

    public List<string> GetMasterList() => _entries.Select(e => e.OriginalName).ToList();

    private void AddInternal(string originalName)
    {
        string clean = NormalizeBasic(originalName);
        string phon = NormalizePhilippinePhonetics(clean);
        _entries.Add(new MasterEntry
        {
            OriginalName = originalName,
            Clean = clean,
            Phonetic = phon,
            SortedPhonetic = SortTokens(phon)
        });
    }

    private static string NormalizeBasic(string text)
    {
        // 1. Strip diacritics (ñ -> n)
        string decomposed = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }

        string clean = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();

        // 2. Separate digit-letter boundaries joined by hyphens or glued together
        // e.g., "7-line" -> "7 line", "7line" -> "7 line", "zone-3" -> "zone 3"
        clean = Regex.Replace(clean, @"(\d)[-\s]*([a-z])", "$1 $2");
        clean = Regex.Replace(clean, @"([a-z])[-\s]*(\d)", "$1 $2");

        // 3. Collapse remaining letter-to-letter glottal hyphens/apostrophes ("da-an" -> "daan")
        clean = Regex.Replace(clean, @"[-']", "");

        // 4. Replace other punctuation with spaces and collapse whitespace
        clean = Regex.Replace(clean, @"[^\w\s]", " ");
        clean = Regex.Replace(clean, @"\s+", " ").Trim();

        // 5. Convert digits, ordinals, and Roman numerals to words ("7 line" -> "seven line")
        clean = NumberTokenRegex.Replace(clean, m => NumberWords[m.Value]);

        // 6. Expand maritime & vernacular abbreviations
        clean = AbbreviationRegex.Replace(clean, m => MaritimeAbbreviations[m.Value]);

        return clean;
    }

    private static string NormalizePhilippinePhonetics(string cleanText)
    {
        string p = cleanText;

        // Spanish/Vernacular consonant shifts
        p = Regex.Replace(p, @"qu", "k");
        p = Regex.Replace(p, @"c(?=[aouk\s]|$)", "k");
        p = Regex.Replace(p, @"c(?=[ei])", "s");
        p = p.Replace('f', 'p');
        p = p.Replace('v', 'b');
        p = p.Replace('z', 's');
        p = Regex.Replace(p, @"ph", "p");

        // Tagalog/Bisaya interchangeable vowels
        p = p.Replace('u', 'o');
        p = p.Replace('e', 'i');

        // Collapse accidental double letters ("batto" -> "bato")
        p = Regex.Replace(p, @"([a-z])\1+", "$1");

        return p;
    }

    private static string SortTokens(string text)
    {
        return string.Join(" ", text.Split(' ').OrderBy(t => t));
    }

    private static int ComputeScore(
        string clean1, string clean2,
        string phon1, string phon2,
        string sorted1, string sorted2)
    {
        if (clean1 == clean2) return 100;
        if (clean1.Length == 0 || clean2.Length == 0) return 0;

        double directSim = BlendedSim(clean1, clean2);
        double phonSim = BlendedSim(phon1, phon2);
        double tokenSim = BlendedSim(sorted1, sorted2);

        double weighted = (directSim * 0.40) + (phonSim * 0.40) + (tokenSim * 0.20);
        return (int)Math.Round(weighted * 100);
    }

    private static double BlendedSim(string s1, string s2)
    {
        if (s1 == s2) return 1.0;
        int maxLen = Math.Max(s1.Length, s2.Length);
        if (maxLen == 0) return 1.0;

        int dist = ComputeDamerauLevenshtein(s1, s2);
        double damerau = 1.0 - ((double)dist / maxLen);
        double jaroWinkler = ComputeJaroWinkler(s1, s2);

        return (damerau * 0.6) + (jaroWinkler * 0.4);
    }

    private static int ComputeDamerauLevenshtein(string source, string target)
    {
        int n = source.Length, m = target.Length;
        int[,] d = new int[n + 1, m + 1];

        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                int cost = (source[i - 1] == target[j - 1]) ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);

                if (i > 1 && j > 1 &&
                    source[i - 1] == target[j - 2] &&
                    source[i - 2] == target[j - 1])
                {
                    d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + cost);
                }
            }
        }
        return d[n, m];
    }

    private static readonly Dictionary<string, string> NumberWords =
    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        // Cardinal digits (0-20 + tens)
        { "0", "zero" }, { "1", "one" }, { "2", "two" }, { "3", "three" }, { "4", "four" },
        { "5", "five" }, { "6", "six" }, { "7", "seven" }, { "8", "eight" }, { "9", "nine" },
        { "10", "ten" }, { "11", "eleven" }, { "12", "twelve" }, { "13", "thirteen" },
        { "14", "fourteen" }, { "15", "fifteen" }, { "16", "sixteen" }, { "17", "seventeen" },
        { "18", "eighteen" }, { "19", "nineteen" }, { "20", "twenty" },
        { "30", "thirty" }, { "40", "forty" }, { "50", "fifty" },

        // Ordinals (e.g., "1st Reef" -> "first reef")
        { "1st", "first" }, { "2nd", "second" }, { "3rd", "third" }, { "4th", "fourth" },
        { "5th", "fifth" }, { "6th", "sixth" }, { "7th", "seventh" }, { "8th", "eighth" },
        { "9th", "ninth" }, { "10th", "tenth" },

        // Common Roman numerals used on charts/zones (I to X)
        // Note: "i" is excluded to avoid colliding with vowel/pronoun uses; "ii"-"x" are safe
        { "ii", "two" }, { "iii", "three" }, { "iv", "four" }, { "v", "five" },
        { "vi", "six" }, { "vii", "seven" }, { "viii", "eight" }, { "ix", "nine" }, { "x", "ten" }
    };

    private static readonly Regex NumberTokenRegex = new Regex(
        @"\b(" + string.Join("|", NumberWords.Keys.Select(Regex.Escape)) + @")\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static double ComputeJaroWinkler(string s1, string s2)
    {
        int matchDistance = Math.Max(s1.Length, s2.Length) / 2 - 1;
        if (matchDistance < 0) matchDistance = 0;

        bool[] s1Matches = new bool[s1.Length];
        bool[] s2Matches = new bool[s2.Length];

        int matches = 0;
        for (int i = 0; i < s1.Length; i++)
        {
            int start = Math.Max(0, i - matchDistance);
            int end = Math.Min(i + matchDistance + 1, s2.Length);

            for (int j = start; j < end; j++)
            {
                if (s2Matches[j] || s1[i] != s2[j]) continue;
                s1Matches[i] = true;
                s2Matches[j] = true;
                matches++;
                break;
            }
        }

        if (matches == 0) return 0.0;

        double transpositions = 0;
        int k = 0;
        for (int i = 0; i < s1.Length; i++)
        {
            if (!s1Matches[i]) continue;
            while (!s2Matches[k]) k++;
            if (s1[i] != s2[k]) transpositions++;
            k++;
        }

        double jaro = ((matches / (double)s1.Length) +
                       (matches / (double)s2.Length) +
                       ((matches - transpositions / 2.0) / matches)) / 3.0;

        int prefix = 0;
        for (int i = 0; i < Math.Min(4, Math.Min(s1.Length, s2.Length)); i++)
        {
            if (s1[i] == s2[i]) prefix++;
            else break;
        }

        return jaro + (prefix * 0.1 * (1.0 - jaro));
    }
}


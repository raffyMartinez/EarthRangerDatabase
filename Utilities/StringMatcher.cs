using System;
using System.Collections.Generic;
using System.Linq;

public class StringMatcher
{
    /// <summary>
    /// Finds the closest string in the candidates list to the input string,
    /// and populates a dictionary of the top 5 closest matches with their similarity scores (0-100).
    /// </summary>
    public static string FindClosestMatches(
        string input,
        List<string> candidates,
        out Dictionary<string, int> top5Matches)
    {
        top5Matches = new Dictionary<string, int>();

        if (string.IsNullOrEmpty(input) || candidates == null || candidates.Count == 0)
        {
            return null;
        }

        // Rank distinct candidates by similarity score descending, then by raw edit distance ascending
        var ranked = candidates
            .Where(c => c != null)
            .Distinct()
            .Select(candidate =>
            {
                int distance = ComputeLevenshteinDistance(input.ToLowerInvariant(), candidate.ToLowerInvariant());
                int maxLength = Math.Max(input.Length, candidate.Length);
                int similarityScore = maxLength == 0
                    ? 100
                    : (int)Math.Round((1.0 - (double)distance / maxLength) * 100);

                return new
                {
                    Text = candidate,
                    Distance = distance,
                    Score = similarityScore
                };
            })
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Distance)
            .Take(5)
            .ToList();

        foreach (var item in ranked)
        {
            top5Matches[item.Text] = item.Score;
        }

        return ranked.Count > 0 ? ranked[0].Text : null;
    }

    /// <summary>
    /// Computes the Levenshtein edit distance between two strings.
    /// </summary>
    private static int ComputeLevenshteinDistance(string source, string target)
    {
        int n = source.Length;
        int m = target.Length;

        if (n == 0) return m;
        if (m == 0) return n;

        int[,] d = new int[n + 1, m + 1];

        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;

                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }

        return d[n, m];
    }
}

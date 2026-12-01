namespace LlamaLogic.TuningArchive;

/// <summary>
/// Finds the items two long lists have in common, in order, with Myers' difference algorithm, whose cost grows with how much the lists differ rather than with the product of their lengths
/// </summary>
static class TuningListDiff
{
    /// <summary>
    /// Gets the pairs of indexes, in order, of a longest sequence of items <paramref name="a"/> and <paramref name="b"/> have in common, or <see langword="null"/> if finding them would take more than <paramref name="maximumCells"/> cells, as when the lists differ too much
    /// </summary>
    public static List<(int a, int b)>? FindMatches(IReadOnlyList<string> a, IReadOnlyList<string> b, long maximumCells)
    {
        var n = a.Count;
        var m = b.Count;
        var max = n + m;
        var offset = max + 1;
        var v = new int[2 * max + 3];
        var trace = new List<int[]>();
        long cells = 0;
        for (var d = 0; d <= max; ++d)
        {
            cells += 2 * d + 3;
            if (cells > maximumCells)
                return null;
            var snapshot = new int[2 * d + 3];
            Array.Copy(v, offset - d - 1, snapshot, 0, snapshot.Length);
            trace.Add(snapshot);
            for (var k = -d; k <= d; k += 2)
            {
                var x = k == -d || (k != d && v[offset + k - 1] < v[offset + k + 1]) ? v[offset + k + 1] : v[offset + k - 1] + 1;
                var y = x - k;
                while (x < n && y < m && string.Equals(a[x], b[y], StringComparison.Ordinal))
                {
                    ++x;
                    ++y;
                }
                v[offset + k] = x;
                if (x >= n && y >= m)
                    return Backtrack(a, b, trace);
            }
        }
        return null;
    }

    static List<(int a, int b)> Backtrack(IReadOnlyList<string> a, IReadOnlyList<string> b, List<int[]> trace)
    {
        var matches = new List<(int a, int b)>();
        var x = a.Count;
        var y = b.Count;
        for (var d = trace.Count - 1; d >= 0; --d)
        {
            var snapshot = trace[d];
            int at(int k) =>
                snapshot[k + d + 1];
            var k = x - y;
            var previousK = k == -d || (k != d && at(k - 1) < at(k + 1)) ? k + 1 : k - 1;
            var previousX = at(previousK);
            var previousY = previousX - previousK;
            while (x > previousX && y > previousY)
            {
                --x;
                --y;
                matches.Add((x, y));
            }
            if (d > 0)
            {
                x = previousX;
                y = previousY;
            }
        }
        matches.Reverse();
        return matches;
    }
}
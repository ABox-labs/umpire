namespace ABox.Umpire.App.Plugins.Settings.Infrastructure;

internal sealed class NearestKey(IEnumerable<string> keys)
{
    public string To(string key)
    {
        return keys.MinBy(other => Distance(other, key))!;
    }

    private int Distance(string left, string right)
    {
        int[] row = Enumerable.Range(0, right.Length + 1).ToArray();
        for(int i = 1; i <= left.Length; i++)
        {
            int diagonal = row[0];
            row[0] = i;
            for(int j = 1; j <= right.Length; j++)
            {
                int above = row[j];
                row[j] = Math.Min(Math.Min(row[j] + 1, row[j - 1] + 1), diagonal + (left[i - 1] == right[j - 1] ? 0 : 1));
                diagonal = above;
            }
        }
        return row[right.Length];
    }
}

static class CommitStats
{
    // Условие: README.md, пункт 3.
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        var result = new Dictionary<string, int>();
        foreach (Commit commit in commits)
        {
            if (result.ContainsKey(commit.Author))
                result[commit.Author]++;
            else
                result[commit.Author] = 1;
        }

        return result;
    }

    // Условие: README.md, пункт 4.
    public static int BusiestHour(List<Commit> commits)
    {
        if (commits.Count == 0)
            return -1;

        int[] counts = new int[24];
        foreach (Commit commit in commits)
        {
            if (commit.Hour >= 0 && commit.Hour < 24)
                counts[commit.Hour]++;
        }

        int bestHour = 0;
        for (int h = 1; h < 24; h++)
        {
            if (counts[h] > counts[bestHour])
                bestHour = h;
        }

        return bestHour;
    }
}

static class CommitParser
{
    // Условие: README.md, пункт 1.
    public static Commit? ParseLine(string line)
    {
        if (string.IsNullOrEmpty(line))
            return null;

        string[] parts = line.Split('|', 3);
        if (parts.Length < 3)
            return null;

        string author = parts[0];
        string[] dateTimeParts = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (dateTimeParts.Length < 2)
            return null;

        string date = dateTimeParts[0];
        string[] timeParts = dateTimeParts[1].Split(':');
        if (timeParts.Length == 0 || !int.TryParse(timeParts[0], out int hour) || hour < 0 || hour > 23)
            return null;

        string message = parts[2];
        return new Commit(author, date, hour, message);
    }
}

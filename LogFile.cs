static class LogFile
{
    // Условие: README.md, пункт 2.
    public static List<Commit> Load(string path)
    {
        var result = new List<Commit>();
        if (!File.Exists(path))
            return result;

        foreach (string line in File.ReadAllLines(path))
        {
            Commit? commit = CommitParser.ParseLine(line);
            if (commit != null)
                result.Add(commit);
        }

        return result;
    }
}

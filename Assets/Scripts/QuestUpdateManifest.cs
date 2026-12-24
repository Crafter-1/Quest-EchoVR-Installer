using System;

// Shared checks for file names and checksums.
public static class QuestUpdateManifest
{
    public static bool IsSha256(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length != 64)
            return false;

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            bool isHex = (c >= '0' && c <= '9') ||
                         (c >= 'a' && c <= 'f') ||
                         (c >= 'A' && c <= 'F');
            if (!isHex)
                return false;
        }

        return true;
    }

    public static bool TryNormalizeRelativePath(string value, out string normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        string candidate = value.Replace('\\', '/').Trim();
        if (candidate.StartsWith("/", StringComparison.Ordinal) ||
            candidate.Contains(":"))
            return false;

        string[] segments = candidate.Split('/');
        for (int i = 0; i < segments.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(segments[i]) ||
                segments[i] == "." || segments[i] == "..")
                return false;
        }

        normalized = string.Join("/", segments);
        return true;
    }
}

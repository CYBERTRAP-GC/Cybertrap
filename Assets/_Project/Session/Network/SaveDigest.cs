namespace Cybertrap.Session.Network
{
    /// <summary>A short mark of a save: two machines holding the same game write the same one (FNV-1a).</summary>
    public static class SaveDigest
    {
        private const ulong Offset = 14695981039346656037;
        private const ulong Prime = 1099511628211;

        public static string Of(string save)
        {
            ulong digest = Offset;
            foreach (char character in save)
            {
                digest = unchecked((digest ^ character) * Prime);
            }

            return digest.ToString("x16");
        }
    }
}

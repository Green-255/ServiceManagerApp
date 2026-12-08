namespace ServiceManagerApp.Utilities
{
    public static class TextHelper
    {
        public static string GenerateTitleFromDescription(string description)
        {
            int limit = 4;
            string[] parsed = description.Split();

            return parsed.Length < limit ? string.Join(" ", parsed) : string.Join(" ", parsed[0..limit]);
        }


        public static string GetDescriptionFromComments(ICollection<string> commentsToParse) // needs renaming
        {
            return string.Join("\n", commentsToParse);
        }

        public static ICollection<string> ParseDescription(string description)
        {
            return description.Split();
        }
    }
}

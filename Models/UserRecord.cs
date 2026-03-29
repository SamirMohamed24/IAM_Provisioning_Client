namespace IAM.Provisioning.Client.Models
{
    public class UserRecord
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string GetFormattedFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public string GetFormattedEmail()
        {
            string first = Normalize(FirstName);
            string last = Normalize(LastName);
            return $"{first}.{last}@tssab.com";
        }

        private static string Normalize(string value)
        {
            return value.Trim()
                .ToLower()
                .Replace("å", "a")
                .Replace("ä", "a")
                .Replace("ö", "o")
                .Replace(" ", "");
        }
    }
}
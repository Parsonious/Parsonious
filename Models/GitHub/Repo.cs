namespace Parsonious.Models.GitHub
{
    public class Repo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string HtmlUrl { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ForksCount { get; set; }
        public int StargazersCount { get; set; }

    }
}

namespace Parsonious.Models.GitHub
{
    public class Repo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string HtmlUrl { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int StargazersCount { get; set; }
        public string Language { get; set; }
        public string ReadMeContent { get; set; }
        public string Link { get; set; }
        public string Image { get; set; }

    }
}

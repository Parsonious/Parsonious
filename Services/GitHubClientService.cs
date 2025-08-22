namespace Parsonious.Services;

using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

using Parsonious.Models.GitHub;

public class GitHubClientService
{
    private readonly HttpClient _httpClient;
    private const string GitHubApiBase = "https://api.github.com";
    private const string GitHubUserName = "Parsonious";


    public GitHubClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(GitHubApiBase);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github.v3+json"));
        _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Parsonious", "1.0"));
    }
    
   public async Task<List<Repo>> GetPublicRepositoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"/users/{GitHubUserName}/repos?type=public&sort=updated&direction=desc");

            if ( !response.IsSuccessStatusCode )
            {

            }
            return new List<Repo>();
        }
        catch ( Exception ex )
        {
            return new List<Repo>();

        }
    }

}

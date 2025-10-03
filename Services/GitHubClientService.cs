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
    private const string _gitHubApiBase = "https://api.github.com";
    private const string _gitHubUserName = "Parsonious";


    public GitHubClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(_gitHubApiBase);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github.v3+json"));
        _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Parsonious", "1.0"));
    }
    
   public async Task<List<Repo>> GetPublicRepositoriesAsync()
    {
        const int maxRetries = 3;
        const int baseDelayMs = 1000;
        while(true)
        {
            try
            {
                var response =
                    await _httpClient.GetAsync(
                        $"/users/{_gitHubUserName}/repos?type=public&sort=updated&direction=desc");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Repo>>(content);
                }

                //Handle non-success status codes
                if ((int)response.StatusCode >= 500 ||
                    response.StatusCode == System.Net.HttpStatusCode.RequestTimeout) { }

            }
            catch
            {
                //eat the errors for now
            }
        }
        
    }

}

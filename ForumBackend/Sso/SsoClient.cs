namespace ForumBackend.Sso;

/// <summary>
/// This represents a connection to an SSO microservice which handles user log in and sessions.
/// We use it to authenticate and authorize users by their session ids.
/// The microservice does however not exist, because we don't need it when doing CDCT.
/// </summary>
public sealed class SsoClient : ISso
{
    private readonly HttpClient _httpClient;

    public SsoClient()
    {
        _httpClient = new();
        _httpClient.BaseAddress = new Uri("https://localhost:8463");
    }
    
    /// <summary>
    /// This will never work because no SSO service exists for it to connect to!
    /// </summary>
    /// <param name="sessionId"></param>
    /// <returns></returns>
    public async Task<int?> GetUserId(string sessionId)
    {
        HttpRequestMessage request = new(HttpMethod.Post, $"/authenticate");
        request.Content = JsonContent.Create(new { sessionId });

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode) return null;
        
        var content = await response.Content.ReadAsStringAsync();
        try
        {
            return int.Parse(content);
        }
        catch
        {
            return null;
        }
    }
}
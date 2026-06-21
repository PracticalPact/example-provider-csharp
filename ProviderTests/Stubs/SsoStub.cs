using ForumBackend.Sso;

namespace ContractTests.Stubs;

public sealed class SsoStub : ISso
{
    private readonly Dictionary<string, int> _users = [];
    
    public Task<int?> GetUserId(string sessionId)
    {
        if (_users.TryGetValue(sessionId, out int playerId))
        {
            return Task.FromResult<int?>(playerId);
        }
        else
        {
            return Task.FromResult<int?>(null);
        }
    }
    
    public int[] SetUsers(string[] sessionTokens) 
    {
        _users.Clear();
        int[] ids = new int[sessionTokens.Length];
        for (int i = 0; i < sessionTokens.Length; i++)
        {
            int id = i;
            ids[i] = id;
            _users.Add(sessionTokens[i], id);
        }
        return ids;
    }
}
namespace ForumBackend.Sso;

public interface ISso
{
    /// <summary>
    /// Get the id of a logged in user.
    /// </summary>
    /// <param name="sessionId">The session id of the logged in user.</param>
    /// <returns>User id</returns>
    Task<int?> GetUserId(string sessionId);
}
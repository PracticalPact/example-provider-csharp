namespace ForumBackend.Posts;

/// <summary>
/// This connects to a database to handle post storage.
/// It has been left unimplemented as it is irrelevant to the example.
/// </summary>
public sealed class DatabasePostRepository : IPostRepository
{
    private const string Message = "Unable to connect to the database... This has been left unimplemented as it is irrelevant to the example. In CDCT you can not access external services, and you must therefore stub this!";

    public IEnumerable<string> GetAll(int userId)
    {
        throw new NotImplementedException(Message);
    }

    public Post? GetPost(string postId)
    {
        throw new NotImplementedException(Message);
    }

    public string Add(int userId, string title, string content)
    {
        throw new NotImplementedException(Message);
    }
}
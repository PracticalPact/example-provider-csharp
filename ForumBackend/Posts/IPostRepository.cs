namespace ForumBackend.Posts;

public interface IPostRepository
{
    IEnumerable<string> GetAll(int userId);

    Post? GetPost(string postId);
    
    string Add(int userId, string title, string content);
}
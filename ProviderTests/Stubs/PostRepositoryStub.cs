using ForumBackend.Posts;

namespace ContractTests.Stubs;

public sealed class PostRepositoryStub : IPostRepository
{
    private readonly Dictionary<int, string[]> _postIds = [];
    private readonly Dictionary<string, Post> _posts = [];
    
    public void SetPostsForUser(int userId, string[] postIds)
    {
        _postIds[userId] = postIds;
    }

    public void SetPost(string postId, Post post)
    {
        _posts[postId] = post;
    }
    
    public IEnumerable<string> GetAll(int userId)
    {
        return _postIds[userId];
    }

    public Post? GetPost(string postId)
    {
        return _posts.GetValueOrDefault(postId);
    }

    public string Add(int userId, string title, string content)
    {
        return "id-of-the-new-post";
    }
}
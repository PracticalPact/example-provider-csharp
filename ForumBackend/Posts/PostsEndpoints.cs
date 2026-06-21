using ForumBackend.Sso;
using Microsoft.AspNetCore.Mvc;

namespace ForumBackend.Posts;

public static class PostsEndpoints
{
    private const string SessionIdKey = "session-id"; 
    
    public static void MapPostsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/posts");
        group.MapGet("/", GetAllPosts);
        group.MapGet("/{postId}", GetPostDetails);
        group.MapPost("/", CreatePost);
    }
    
    private static async Task<IResult> GetAllPosts(
        [FromHeader(Name = SessionIdKey)] string sessionId,
        IPostRepository postRepository, ISso sso)
    {
        int? userId = await sso.GetUserId(sessionId);
        if (userId == null)
        {
            return TypedResults.Unauthorized();
        }
        
        IEnumerable<string> postIds = postRepository.GetAll(userId.Value);
        return TypedResults.Ok(new { posts = postIds.ToArray() });
    }
    
    private static async Task<IResult> GetPostDetails(
        string postId,
        IPostRepository postRepository, ISso sso)
    {
        Post? post = postRepository.GetPost(postId);
        if (post == null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(post);
    }

    private static async Task<IResult> CreatePost(
        [FromHeader(Name = SessionIdKey)] string sessionId, 
        Post body, 
        IPostRepository postRepository, ISso sso)
    {
        int? userId = await sso.GetUserId(sessionId);
        if (userId == null)
        {
            return TypedResults.Unauthorized();
        }
        
        string postId = postRepository.Add(userId.Value, body.Title, body.Content);
        return TypedResults.Created($"/posts/{postId}", new { id = postId, title = body.Title, content = body.Content });
    }
}
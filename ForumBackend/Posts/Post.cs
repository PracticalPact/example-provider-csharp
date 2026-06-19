namespace ForumBackend.Posts;

/// <summary>
/// Represents a Post.
/// Is for simplicity also used as input when creating a new Post. Obviously, be very careful about doing that in a real API.
/// </summary>
public record Post
{
    public required string Title { get; set; }
    public required string Content { get; set; }
}
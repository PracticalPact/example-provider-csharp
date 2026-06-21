using ForumBackend.Posts;
using ForumBackend.Sso;

var app = CreateApp(args);
app.Run();

public partial class Program
{
    public static WebApplication CreateApp(string[] args, Action<WebApplicationBuilder>? configureBuilder = null)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();

        // Add our external dependencies
        builder.Services.AddSingleton<ISso, SsoClient>();
        builder.Services.AddSingleton<IPostRepository, DatabasePostRepository>();
        
        // Customize builder (used in testing)
        configureBuilder?.Invoke(builder);

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.MapPostsEndpoints();

        return app;
    }
}

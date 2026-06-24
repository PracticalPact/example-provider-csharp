using ForumBackend.Posts;
using ForumBackend.Sso;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Add our external dependencies
builder.Services.AddSingleton<ISso, SsoClient>();
builder.Services.AddSingleton<IPostRepository, DatabasePostRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPostsEndpoints();

app.Run();
public partial class Program { }

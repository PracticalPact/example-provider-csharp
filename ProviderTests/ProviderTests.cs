using ContractTests.Stubs;
using ForumBackend.Posts;
using ForumBackend.Sso;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PracticalPact.Utilities;
using PactNet;
using PactNet.Verifier;
using Xunit.Abstractions;
using PactNet.Output.Xunit;

namespace ContractTests;

public class ProviderTests(ITestOutputHelper output)
{
    [Fact]
    [Trait("TestCategory", "Contract")]
    [Trait("ContractRole", "Provider")]
    public async Task ProviderContractTest()
    {
        var app = Program.CreateApp([], builder =>
        {
            builder.Services.Replace(ServiceDescriptor.Singleton<ISso, SsoStub>());
            builder.Services.Replace(ServiceDescriptor.Singleton<IPostRepository, PostRepositoryStub>());
        });
        
        AddProviderStateEndpoint(app);
        app.UseRouting();

        await app.StartAsync();
        
        // Run Pact
        var config = new PactVerifierConfig
        {
            Outputters = [new XunitOutput(output)],
            LogLevel = PactLogLevel.Information
        };

        EnvVerifierSourceFactory sourceFactory = new("example-provider-csharp", "http://localhost:9292");
        sourceFactory.SetPublishFromLocalFallback();  // This enables result publishing when running locally. This is fine for initial testing, but should not be used otherwise.
        
        IPactVerifier pactVerifier = new PactVerifier(sourceFactory.GetApplicationName(), config);
        pactVerifier.WithHttpEndpoint(new Uri(app.Urls.First()));

        IPactVerifierSource verifierSource = sourceFactory.ProduceVerifierSource(pactVerifier);
        //var verifierSource = pactVerifier.WithDirectorySource(new DirectoryInfo("../../../../../example-consumer-csharp/pacts"));

        verifierSource
            .WithProviderStateUrl(new Uri($"{app.Urls.First()}/provider-states"))
            .Verify();
    }
    
    /// <summary>
    /// Pact will send requests to /provider-states with "given" strings. This method enables that endpoint.
    /// </summary>
    /// <param name="app"></param>
    /// <exception cref="Exception"></exception>
    private void AddProviderStateEndpoint(WebApplication app)
    {
        app.MapPost("/provider-states", (ProviderState providerState, ISso sso, IPostRepository postRepo) =>
        {
            if (sso is SsoStub ssoStub && postRepo is PostRepositoryStub postRepoStub)
            {
                switch (providerState.State)
                {
                    case "a user with at least one post is logged in with session id: valid-token":
                        int[] userIds = ssoStub.SetUsers(["valid-token"]);
                        postRepoStub.SetPostsForUser(userIds[0], ["some-post-id"]);
                        break;
                    case "no user exists with session id: invalid-token":
                        ssoStub.SetUsers([]);
                        break;
                    case "a user is logged in with session id: valid-token":
                        ssoStub.SetUsers(["valid-token"]);
                        break;
                    case "a post exists with id: some-post-id":
                        postRepoStub.SetPost("some-post-id", new Post {Title = "Title", Content = "Content"});
                        break;
                    default:
                        throw new Exception("Failed to set up provider state: " + providerState.State);
                }
            }
            else
            {
                throw new Exception("Provider states endpoint did not get the necessary stubs");
            }
        });
    }
}
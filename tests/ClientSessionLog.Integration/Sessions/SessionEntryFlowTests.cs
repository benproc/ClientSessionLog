using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ClientSessionLog.Integration.Sessions;

public sealed class SessionEntryFlowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SessionEntryFlowTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Factory_IsAvailable_ForSessionEntryScenarios()
    {
        Assert.NotNull(_factory);
    }
}

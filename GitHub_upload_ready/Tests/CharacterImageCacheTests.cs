using Infra.WebApi;
using Xunit;

public sealed class CharacterImageCacheTests
{
    [Fact]
    public async Task DownloadsPortraitOnceAndThenUsesLocalCache()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var handler = new CountingHandler();
        using var client = new HttpClient(handler);
        var cache = new CharacterImageCache(directory, client);
        try
        {
            var first = await cache.GetPortraitAsync("amber");
            var second = await cache.GetPortraitAsync("amber");
            Assert.Equal(first, second);
            Assert.True(File.Exists(first));
            Assert.Equal(1, handler.RequestCount);
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    private sealed class CountingHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            { Content = new ByteArrayContent(new byte[] { 1, 2, 3, 4 }) });
        }
    }
}

namespace WebApi.Helpers
{
    public static class StaticHttpClient
    {
        private static readonly SocketsHttpHandler handler = new()
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(2),
            MaxConnectionsPerServer = 10
        };
        public static readonly HttpClient staticClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://dummyjson.com/")
        };
    }
}

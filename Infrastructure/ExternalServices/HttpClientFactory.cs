using System;
using System.Net.Http;

namespace CadastroClientes.Infrastructure.ExternalServices
{
    public static class HttpClientFactory
    {
        private static readonly Lazy<HttpClient> _httpClient = new(() =>
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(10)
            };
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            return client;
        });

        public static HttpClient Create() => _httpClient.Value;
    }
}

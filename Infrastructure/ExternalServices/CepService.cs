using CadastroClientes.Application.DTOs;
using CadastroClientes.Application.Interfaces;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CadastroClientes.Infrastructure.ExternalServices
{
    public class CepService : ICepService
    {
        private readonly HttpClient _httpClient;

        public CepService()
        {
            _httpClient = HttpClientFactory.Create();
        }

        public class ErrorResponse
        {
            [JsonPropertyName("message")]
            public string Message { get; set; }
        }

        public async Task<CepDTO> BuscarCepAsync(string cep)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://viacep.com.br/ws/{cep}/json/");
                var json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    CepDTO cepData = JsonSerializer.Deserialize<CepDTO>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (cepData.Cep != null)
                        return cepData;
                }

                ErrorResponse errorData = JsonSerializer.Deserialize<ErrorResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (errorData.Message != null)
                    throw new Exception($"{errorData.Message}");

                throw new Exception("Erro ao buscar CEP.");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

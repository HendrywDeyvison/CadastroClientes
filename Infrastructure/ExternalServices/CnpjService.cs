using CadastroClientes.Application.DTOs;
using CadastroClientes.Application.Interfaces;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CadastroClientes.Infrastructure.ExternalServices
{
    public class CnpjService : ICnpjService
    {
        private readonly HttpClient _httpClient;

        public CnpjService()
        {
            _httpClient = HttpClientFactory.Create();
        }

        public class ErrorResponse
        {
            [JsonPropertyName("error")]
            public JsonElement Error { get; set; }

            public string GetMessage()
            {
                if (Error.TryGetProperty("message", out var msgProp))
                    return msgProp.GetString();

                return null;
            }
        }

        public async Task<CnpjDTO> BuscarCnpjAsync(string cnpj)
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"https://brasilapi.com.br/api/cnpj/v1/{cnpj}");
                dynamic json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    CnpjDTO cnpjData = JsonSerializer.Deserialize<CnpjDTO>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (cnpjData != null)
                        return cnpjData;
                }

                ErrorResponse errorData = JsonSerializer.Deserialize<ErrorResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (errorData != null)
                    throw new Exception($"{errorData.GetMessage()}");

                throw new Exception("Erro ao buscar CNPJ.");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}

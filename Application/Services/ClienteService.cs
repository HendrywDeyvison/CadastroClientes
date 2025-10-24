using CadastroClientes.Application.DTOs;
using CadastroClientes.Application.Interfaces;
using CadastroClientes.Domain.Interfaces;
using CadastroClientes.Infrastructure.ExternalServices;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CadastroClientes.Application.Services
{
    public class ClienteService: IClienteService
    {
        private readonly IClienteRepository _repo;
        private readonly CepService cepService = new();
        private readonly CnpjService cnpjService = new();

        public ClienteService(IClienteRepository repo)
        {
            this._repo = repo;
        }

        public async Task Salvar(ClienteDTO cliente)
        {
            
            if (cliente.Id > 0) {
                await _repo.Update(cliente);
            } else {
                await _repo.Add(cliente);
            }
        }

        public async Task SalvarFoto(ClienteDTO cliente)
        {
            await _repo.UpdateImage(cliente);
        }

        public async Task<ClienteDTO> Buscar(int id)
        {
            var cliente = await _repo.GetById(id);
            if (cliente == null) return null;

            return new ClienteDTO(cliente);
        }

        public async Task<List<ClienteDTO>> ListarTodos(string criteriosBuscaClientes = "")
        {
            var clientes = await _repo.GetAll(criteriosBuscaClientes);

            return clientes
                .Select(c => new ClienteDTO(c))
                .ToList();
        }

        public async Task<CepDTO> BuscarEndereco(string cep)
        {
            CepDTO dadosEndereco = await cepService.BuscarCepAsync(cep);

            return dadosEndereco;
        }

        public async Task<CnpjDTO> BuscarCnpj(string cnpj)
        {
            CnpjDTO dadosCnpj = await cnpjService.BuscarCnpjAsync(cnpj);

            return dadosCnpj;
        }
    }
}

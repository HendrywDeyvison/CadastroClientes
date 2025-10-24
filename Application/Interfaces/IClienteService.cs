using CadastroClientes.Application.DTOs;
using CadastroClientes.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClientes.Application.Interfaces
{
    public interface IClienteService
    {
        Task<List<ClienteDTO>> ListarTodos(string criteriosBuscaClientes);
        Task Salvar(ClienteDTO cliente);
        Task SalvarFoto(ClienteDTO cliente);
        Task<ClienteDTO> Buscar(int  id);
        Task<CepDTO> BuscarEndereco(string cep);
        Task<CnpjDTO> BuscarCnpj(string cnpj);
    }
}

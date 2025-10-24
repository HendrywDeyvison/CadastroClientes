using CadastroClientes.Application.DTOs;
using CadastroClientes.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClientes.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task Add(Cliente cliente);

        Task Update(Cliente cliente);

        Task UpdateImage(Cliente cliente);

        Task<Cliente> GetById(int idCliente);

        Task<List<Cliente>> GetAll(string criteriosBuscaClientes = "");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClientes.Application.Interfaces
{
    using CadastroClientes.Application.DTOs;
    using System.Threading.Tasks;

    public interface ICepService
    {
        Task<CepDTO> BuscarCepAsync(string cep);
    }
}

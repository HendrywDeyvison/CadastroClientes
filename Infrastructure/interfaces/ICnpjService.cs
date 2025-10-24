using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClientes.Application.Interfaces
{
    using CadastroClientes.Application.DTOs;
    using System.Threading.Tasks;

    public interface ICnpjService
    {
        Task<CnpjDTO> BuscarCnpjAsync(string cep);
    }
}

using CadastroClientes.Application.DTOs;
using CadastroClientes.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClientes.UI.Interfaces
{
    public interface IMenuClientesView
    {
        event EventHandler AdicionarCliente;
        event EventHandler EditarCliente;
        event EventHandler DeletarCliente;
        event EventHandler BuscarCliente;
        event EventHandler BuscarListaClientes;
        event EventHandler MostrarFichaCadastral;
        event EventHandler GerarRelatorioClientes;

        string GetIdClienteSelecionado();
        string GerarCriteriosBuscaClientes();
        void MostrarListaClientes(List<ClienteDTO> clientes);
        void MostrarMensagem(string msg);
        void RelatorioClientes(List<ClienteDTO> dadosClientes);
        void MostrarFicharCadastralCliente(ClienteDTO clientes);

    }
}

using CadastroClientes.Application.DTOs;
using CadastroClientes.Application.Services;
using CadastroClientes.UI.Interfaces;
using System;
using System.Collections.Generic;

namespace CadastroClientes.UI.Presenters
{
    internal class MenuPresenter
    {
        private readonly IMenuClientesView view;
        private readonly ClienteService service;

        public MenuPresenter(IMenuClientesView view, ClienteService service)
        {
            this.view = view;
            this.service = service;
            view.BuscarListaClientes += OnListarTodos;
            view.AdicionarCliente += OnAdicionarCliente;
            view.EditarCliente += OnEditarCliente;
            view.MostrarFichaCadastral += OnMostrarFicharCadastralCliente;
            view.GerarRelatorioClientes += OnRelatorioClientes;
        }

        private void AbrirModalCliente(string idCliente = "")
        {
            FrmCadCliente formCad = new(idCliente);

            formCad.ShowDialog();

        }

        private async void OnListarTodos(object sender, EventArgs e)
        {
            try
            {
                string criterios = view.GerarCriteriosBuscaClientes();
                var dados = await service.ListarTodos(criterios);

                view.MostrarListaClientes(dados);
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private void OnAdicionarCliente(object sender, EventArgs e)
        {
            try {
                AbrirModalCliente();
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private void OnEditarCliente(object sender, EventArgs e)
        {
            try
            {
                string idCliente = view.GetIdClienteSelecionado();
            
                AbrirModalCliente(idCliente);
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private async void OnRelatorioClientes(object sender, EventArgs e)
        {
            try
            {
                string criterios = view.GerarCriteriosBuscaClientes();

                List<ClienteDTO> clientes = await service.ListarTodos(criterios);

                view.RelatorioClientes(clientes);
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private async void OnMostrarFicharCadastralCliente(object sender, EventArgs e)
        {
            try
            {
                string idCliente = view.GetIdClienteSelecionado();

                ClienteDTO cliente = await service.Buscar(int.Parse(idCliente));

                view.MostrarFicharCadastralCliente(cliente);
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }
    }
}

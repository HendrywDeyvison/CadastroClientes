using CadastroClientes.Application.DTOs;
using CadastroClientes.Application.Interfaces;
using CadastroClientes.Application.Services;
using CadastroClientes.UI.Views;
using System;
using System.Windows.Forms;

namespace CadastroClientes.UI.Presenters
{
    public class ClientePresenter
    {
        private readonly IClienteView view;
        private readonly ClienteService service;

        public ClientePresenter(IClienteView view, ClienteService service)
        {
            this.view = view;
            this.service = service;
            view.SalvarCliente += OnSalvarCliente;
            view.SalvarFotoCliente += OnSalvarFotoCliente;
            view.BuscarCliente += OnBuscarCliente;
            view.BuscarEnderecoCep += OnBuscarCep;
            view.BuscarDadosCnpj += OnBuscarCnpj;
        }

        private async void OnSalvarCliente(object sender, EventArgs e)
        {
            try
            {
                var dadosCliente = new ClienteDTO
                {
                    Id = int.TryParse(view.Id, out var id) ? id : 0,
                    Nome = view.Nome,
                    CpfCnpj = view.CpfCnpj,
                    TipoPessoa = view.TipoPessoa,
                    Genero = view.Genero,
                    NumeroRg = view.NumeroRg,
                    EstadoCivil = view.EstadoCivil,
                    DataNascimento = view.DataNascimento,
                    Cep = view.Cep,
                    Endereco = view.Endereco,
                    Numero = view.Numero,
                    Bairro = view.Bairro,
                    Cidade = view.Cidade,
                    Uf = view.Uf,
                    NumeroContato1 = view.NumeroContato1,
                    NumeroContato2 = view.NumeroContato2,
                    EmailContato1 = view.EmailContato1,
                    EmailContato2 = view.EmailContato2,
                    Observacoes = view.Observacoes,
                    SituacaoCadastral = view.SituacaoCadastral
                };

                await service.Salvar(dadosCliente);

                view.MostrarMensagem("Cliente salvo com sucesso!");

                view.CloseForm();
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private async void OnSalvarFotoCliente(object sender, EventArgs e)
        {
            try
            {
                var dadosCliente = new ClienteDTO
                {
                    Id = int.TryParse(view.Id, out var id) ? id : 0,
                    Foto = view.Foto,
                };

                await service.SalvarFoto(dadosCliente);

                view.MostrarMensagem("Foto salva com sucesso!");

                view.CloseForm();
            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private async void OnBuscarCliente(object sender, EventArgs e)
        {
            try
            {

                var dados = await service.Buscar(Convert.ToInt32(view.Id));

                MessageBox.Show(dados.Foto?.Length.ToString());

                view.PreencherCampos(dados);

            }
            catch (Exception ex)
            {
                 view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private async void OnBuscarCep(object sender, EventArgs e)
        {
            try
            {

                string cep = view.Cep;
                CepDTO dadosEndereco = await service.BuscarEndereco(cep);

                view.PreencheEnderecoComCep(dadosEndereco);

            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }

        private async void OnBuscarCnpj(object sender, EventArgs e)
        {
            try
            {

                string cnpj = view.CpfCnpj;
                CnpjDTO dadosCnpj = await service.BuscarCnpj(cnpj);

                view.PreencheDadosComCnpj(dadosCnpj);

            }
            catch (Exception ex)
            {
                view.MostrarMensagem($"Erro: {ex.Message}");
            }
        }
    }
}

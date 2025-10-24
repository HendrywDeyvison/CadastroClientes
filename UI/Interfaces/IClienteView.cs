using CadastroClientes.Application.DTOs;
using System;

namespace CadastroClientes.UI.Views
{
    public interface IClienteView
    {
        string Id { get; set; }
        string Nome { get; set; }
        byte[] Foto { get; set; }
        string CpfCnpj { get; set; }
        string TipoPessoa { get; set; }
        string Genero { get; set; }
        string NumeroRg { get; set; }
        string EstadoCivil { get; set; }
        string DataNascimento { get; set; }
        string Cep { get; set; }
        string Endereco { get; set; }
        string Numero { get; set; }
        string Bairro { get; set; }
        string Cidade { get; set; }
        string Uf { get; set; }
        string NumeroContato1 { get; set; }
        string NumeroContato2 { get; set; }
        string EmailContato1 { get; set; }
        string EmailContato2 { get; set; }
        string Observacoes { get; set; }
        string SituacaoCadastral { get; set; }

        event EventHandler SalvarCliente;
        event EventHandler SalvarFotoCliente;
        event EventHandler DeletarCliente;
        event EventHandler BuscarCliente;
        event EventHandler BuscarEnderecoCep;
        event EventHandler BuscarDadosCnpj;

        void PreencherCampos(ClienteDTO cliente);
        void PreencheEnderecoComCep(CepDTO dadosEndereco);
        void PreencheDadosComCnpj(CnpjDTO dadosCnpj);
        void MostrarMensagem(string msg);
        void CloseForm();
    }
}

using CadastroClientes.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroClientes.Application.DTOs
{
    public class ClienteDTO: Cliente
    {
        public ClienteDTO() { }

        public ClienteDTO(Cliente cliente)
        {
            if (cliente == null) throw new ArgumentNullException(nameof(cliente));

            Id = cliente.Id;
            Nome = cliente.Nome;
            Foto = cliente.Foto;
            CpfCnpj = cliente.CpfCnpj;
            TipoPessoa = cliente.TipoPessoa;
            Genero = cliente.Genero;
            NumeroRg = cliente.NumeroRg;
            EstadoCivil = cliente.EstadoCivil;
            DataNascimento = cliente.DataNascimento.Replace(" 00:00:00", "");
            Cep = cliente.Cep;
            Endereco = cliente.Endereco;
            Numero = cliente.Numero;
            Bairro = cliente.Bairro;
            Cidade = cliente.Cidade;
            Uf = cliente.Uf;
            NumeroContato1 = cliente.NumeroContato1;
            NumeroContato2 = cliente.NumeroContato2;
            EmailContato1 = cliente.EmailContato1;
            EmailContato2 = cliente.EmailContato2;
            Observacoes = cliente.Observacoes;
            SituacaoCadastral = cliente.SituacaoCadastral;
        }
    }
}

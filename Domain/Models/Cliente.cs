namespace CadastroClientes.Domain.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public byte[] Foto { get; set; }
        public string TipoPessoa { get; set; }
        public string CpfCnpj { get; set; }
        public string Genero { get; set; }
        public string NumeroRg { get; set; }
        public string EstadoCivil { get; set; }
        public string DataNascimento { get; set; }
        public string Cep { get; set; }
        public string Endereco { get; set; }
        public string Numero { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Uf { get; set; }
        public string NumeroContato1 { get; set; }
        public string NumeroContato2 { get; set; }
        public string EmailContato1 { get; set; }
        public string EmailContato2 { get; set; }
        public string Observacoes { get; set; }
        public string SituacaoCadastral { get; set; }

    }
}

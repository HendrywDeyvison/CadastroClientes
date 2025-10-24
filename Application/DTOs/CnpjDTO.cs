using System;
using System.Text.Json.Serialization;

namespace CadastroClientes.Application.DTOs
{
    public class CnpjDTO
    {
        public string Uf { get; set; }
        public string Cep { get; set; }
        public string Cnpj { get; set; }
        public string Pais { get; set; }
        public string Email { get; set; }
        public string Porte { get; set; }
        public string Bairro { get; set; }
        public string Numero { get; set; }
        public string DddFax { get; set; }
        public string Municipio { get; set; }
        public string Logradouro { get; set; }
        public long CnaeFiscal { get; set; }
        public string CodigoPais { get; set; }
        public string Complemento { get; set; }
        public int CodigoPorte { get; set; }
        [JsonPropertyName("razao_social")]
        public string RazaoSocial { get; set; }
        [JsonPropertyName("nome_fantasia")]
        public string NomeFantasia { get; set; }
        public decimal CapitalSocial { get; set; }
        [JsonPropertyName("ddd_telefone_1")]
        public string DddTelefone1 { get; set; }
        public string DddTelefone2 { get; set; }
        public bool? OpcaoPeloMei { get; set; }
        public string DescricaoPorte { get; set; }
        public int CodigoMunicipio { get; set; }
        public string NaturezaJuridica { get; set; }
        public string SituacaoEspecial { get; set; }
        public bool? OpcaoPeloSimples { get; set; }
        public int SituacaoCadastral { get; set; }
        public DateTime? DataOpcaoPeloMei { get; set; }
        public DateTime? DataExclusaoDoMei { get; set; }
        public string CnaeFiscalDescricao { get; set; }
        public int CodigoMunicipioIbge { get; set; }
        [JsonPropertyName("data_inicio_atividade")]
        public DateTime DataInicioAtividade { get; set; }
        public DateTime? DataSituacaoEspecial { get; set; }
        public DateTime? DataOpcaoPeloSimples { get; set; }
        public DateTime DataSituacaoCadastral { get; set; }
        public string NomeCidadeNoExterior { get; set; }
        public int CodigoNaturezaJuridica { get; set; }
        public DateTime? DataExclusaoDoSimples { get; set; }
        public int MotivoSituacaoCadastral { get; set; }
        public string EnteFederativoResponsavel { get; set; }
        public int IdentificadorMatrizFilial { get; set; }
        public int QualificacaoDoResponsavel { get; set; }
        public string DescricaoSituacaoCadastral { get; set; }
        public string DescricaoTipoDeLogradouro { get; set; }
        public string DescricaoMotivoSituacaoCadastral { get; set; }
        public string DescricaoIdentificadorMatrizFilial { get; set; }
    }
}

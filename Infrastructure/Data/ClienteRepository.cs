using CadastroClientes.Domain.Interfaces;
using CadastroClientes.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CadastroClientes.Infrastructure.Data
{
    public class ClienteRepository : RepositoryBase<Cliente>, IClienteRepository
    {
        public ClienteRepository()
        {
        }

        public async Task Add(Cliente cliente)
        {
            var sqlCommand = @"
                        INSERT INTO Clientes (
                            NOME,
	                        TIPO_PESSOA,
	                        CPF_CNPJ,
	                        GENERO,
	                        NUMERO_RG,
	                        ESTADO_CIVIL,
	                        DATA_NASCIMENTO,
	                        CEP,
	                        ENDERECO,
	                        NUMERO,
	                        BAIRRO,
	                        CIDADE,
	                        UF,
	                        NUMERO_CONTATO_1,
	                        NUMERO_CONTATO_2,
	                        EMAIL_CONTATO_1,
	                        EMAIL_CONTATO_2,
	                        OBSERVACOES,
	                        SITUACAO_CADASTRAL
                        )
                        VALUES (
	                        @NOME,
	                        @TIPO_PESSOA,
	                        @CPF_CNPJ,
	                        @GENERO,
	                        @NUMERO_RG,
	                        @ESTADO_CIVIL,
	                        @DATA_NASCIMENTO,
	                        @CEP,
	                        @ENDERECO,
	                        @NUMERO,
	                        @BAIRRO,
	                        @CIDADE,
	                        @UF,
	                        @NUMERO_CONTATO_1,
	                        @NUMERO_CONTATO_2,
	                        @EMAIL_CONTATO_1,
	                        @EMAIL_CONTATO_2,
	                        @OBSERVACOES,
	                        @SITUACAO_CADASTRAL
                        )
                    ";

            await ExecuteNonQuery(sqlCommand, cmd => AddClienteParameters(cmd, cliente, false));
        }

        public async Task Update(Cliente cliente)
        {
            var sqlCommand = @"
                UPDATE Clientes SET 
                    NOME = @NOME,
                    TIPO_PESSOA = @TIPO_PESSOA,
                    CPF_CNPJ = @CPF_CNPJ,
                    GENERO = @GENERO,
                    NUMERO_RG = @NUMERO_RG,
                    ESTADO_CIVIL = @ESTADO_CIVIL,
                    DATA_NASCIMENTO = @DATA_NASCIMENTO,
                    CEP = @CEP,
                    ENDERECO = @ENDERECO,
                    NUMERO = @NUMERO,
                    BAIRRO = @BAIRRO,
                    CIDADE = @CIDADE,
                    UF = @UF,
                    NUMERO_CONTATO_1 = @NUMERO_CONTATO_1,
                    NUMERO_CONTATO_2 = @NUMERO_CONTATO_2,
                    EMAIL_CONTATO_1 = @EMAIL_CONTATO_1,
                    EMAIL_CONTATO_2 = @EMAIL_CONTATO_2,
                    OBSERVACOES = @OBSERVACOES,
                    SITUACAO_CADASTRAL = @SITUACAO_CADASTRAL
                WHERE ID = @ID
            ";

            await ExecuteNonQuery(sqlCommand, cmd => AddClienteParameters(cmd, cliente, true));
        }

        public async Task UpdateImage(Cliente cliente)
        {
            var sqlCommand = $@"
                UPDATE 
                    Clientes 
                SET 
                    FOTO = @FOTO
                WHERE 
                    ID = @ID
            ";

            //MessageBox.Show("UpdateImage: "+cliente.Foto.Length.ToString());

            await ExecuteNonQuery(sqlCommand, 
                cmd => {
                    cmd.Parameters.AddWithValue("@FOTO", (object)cliente.Foto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ID", cliente.Id);
                }
            );
        }

        public async Task<Cliente> GetById(int idCliente)
        {
            var sqlCommand = "SELECT * FROM Clientes WHERE ID = @ID";

            var reader = await ExecuteReader(sqlCommand, cmd => cmd.Parameters.AddWithValue("@ID", idCliente));
            
            return reader.Read() ? MapCliente(reader) : null;
        }

        public async Task<List<Cliente>> GetAll(string criteriosBuscaClientes = "")
        {
            var lista = new List<Cliente>();
            var sqlCommand = $"SELECT * FROM Clientes WHERE 1 = 1 {criteriosBuscaClientes} ORDER BY ID";

            var reader = await ExecuteReader(sqlCommand, null);

            while (reader.Read())
            {
                lista.Add(MapCliente(reader));
            }

            return lista;
        }

        public async Task Remove(int id)
        {
            var sqlCommand = "DELETE FROM Clientes WHERE ID = @ID";

            await ExecuteNonQuery(sqlCommand, cmd => cmd.Parameters.AddWithValue("@ID", id));
        }


        private void AddClienteParameters(OleDbCommand cmd, Cliente cliente, bool includeId)
        {
            cmd.Parameters.AddWithValue("@NOME", cliente.Nome);
            cmd.Parameters.AddWithValue("@TIPO_PESSOA", cliente.TipoPessoa);
            cmd.Parameters.AddWithValue("@CPF_CNPJ", cliente.CpfCnpj);
            cmd.Parameters.AddWithValue("@GENERO", cliente.Genero);
            cmd.Parameters.AddWithValue("@NUMERO_RG", cliente.NumeroRg);
            cmd.Parameters.AddWithValue("@ESTADO_CIVIL", cliente.EstadoCivil);
            cmd.Parameters.AddWithValue("@DATA_NASCIMENTO", cliente.DataNascimento);
            cmd.Parameters.AddWithValue("@CEP", cliente.Cep);
            cmd.Parameters.AddWithValue("@ENDERECO", cliente.Endereco);
            cmd.Parameters.AddWithValue("@NUMERO", cliente.Numero);
            cmd.Parameters.AddWithValue("@BAIRRO", cliente.Bairro);
            cmd.Parameters.AddWithValue("@CIDADE", cliente.Cidade);
            cmd.Parameters.AddWithValue("@UF", cliente.Uf);
            cmd.Parameters.AddWithValue("@NUMERO_CONTATO_1", cliente.NumeroContato1);
            cmd.Parameters.AddWithValue("@NUMERO_CONTATO_2", cliente.NumeroContato2);
            cmd.Parameters.AddWithValue("@EMAIL_CONTATO_1", cliente.EmailContato1);
            cmd.Parameters.AddWithValue("@EMAIL_CONTATO_2", cliente.EmailContato2);
            cmd.Parameters.AddWithValue("@OBSERVACOES", cliente.Observacoes);
            cmd.Parameters.AddWithValue("@SITUACAO_CADASTRAL", cliente.SituacaoCadastral);

            if (includeId)
                cmd.Parameters.AddWithValue("@ID", cliente.Id);
        }

        private Cliente MapCliente(IDataRecord record)
        {
            return new Cliente
            {
                Id = Convert.ToInt32(record["ID"]),
                Nome = record["NOME"].ToString(),
                Foto = record["Foto"] != DBNull.Value ? (byte[])record["Foto"] : null,
                TipoPessoa = record["TIPO_PESSOA"].ToString(),
                CpfCnpj = record["CPF_CNPJ"].ToString(),
                Genero = record["GENERO"].ToString(),
                NumeroRg = record["NUMERO_RG"].ToString(),
                EstadoCivil = record["ESTADO_CIVIL"].ToString(),
                DataNascimento = record["DATA_NASCIMENTO"].ToString(),
                Cep = record["CEP"].ToString(),
                Endereco = record["ENDERECO"].ToString(),
                Numero = record["NUMERO"].ToString(),
                Bairro = record["BAIRRO"].ToString(),
                Cidade = record["CIDADE"].ToString(),
                Uf = record["UF"].ToString(),
                NumeroContato1 = record["NUMERO_CONTATO_1"].ToString(),
                NumeroContato2 = record["NUMERO_CONTATO_2"].ToString(),
                EmailContato1 = record["EMAIL_CONTATO_1"].ToString(),
                EmailContato2 = record["EMAIL_CONTATO_2"].ToString(),
                Observacoes = record["OBSERVACOES"].ToString(),
                SituacaoCadastral = record["SITUACAO_CADASTRAL"].ToString()
            };
        }

    }
}

using CadastroClientes.Infrastructure.Configuration;
using CadastroClientes.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Threading.Tasks;

namespace CadastroClientes.Infrastructure.Data
{
    public abstract class RepositoryBase<T>
    {
        private readonly IConnectionFactory _connectionFactory;

        protected RepositoryBase()
        {
            _connectionFactory = new AccessConnectionFactory();
        }

        protected async Task ExecuteNonQuery(string commandText, Action<OleDbCommand> parameterize)
        {
            using (var conn = _connectionFactory.CreateConnection())
            {
                await conn.OpenAsync();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = commandText;
                    parameterize?.Invoke(cmd);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        protected async Task<OleDbDataReader> ExecuteReader(string commandText, Action<OleDbCommand> parameterize)
        {
            var conn = _connectionFactory.CreateConnection();
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = commandText;
            parameterize?.Invoke(cmd);

            return cmd.ExecuteReader(CommandBehavior.CloseConnection);
        }
    }

}

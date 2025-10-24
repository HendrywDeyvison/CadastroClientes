using System.Configuration;
using System.Data.OleDb;

namespace CadastroClientes.Infrastructure.Configuration
{
    public interface IConnectionFactory
    {
        OleDbConnection CreateConnection();
    }

    public class AccessConnectionFactory : IConnectionFactory
    {
        private readonly string _connectionString;

        public AccessConnectionFactory()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["AccessDbConnection"].ConnectionString;
        }

        public OleDbConnection CreateConnection()
        {
            return new OleDbConnection(_connectionString);
        }
    }
}

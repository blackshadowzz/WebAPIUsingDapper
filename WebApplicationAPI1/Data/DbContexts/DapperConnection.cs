using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplicationAPI1.Data.DbContexts
{
    public class DapperConnection : IDapperConnection
    {
        private readonly string _connectionString;
        public DapperConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}

using System.Data;

namespace WebApplicationAPI1.Data.DbContexts
{
    public interface IDapperConnection
    {
        public IDbConnection CreateConnection();
    }
}

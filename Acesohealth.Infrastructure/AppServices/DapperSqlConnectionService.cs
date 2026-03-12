using Acesohealth.Core.Common.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace Acesohealth.Infrastructure.AppServices
{
    public class DapperSqlConnectionService : IDapperSqlConnectionService
    {
        private readonly string _connectionString;
        public DapperSqlConnectionService(string connectionString)
        {
            _connectionString = connectionString;
        }
        public IDbConnection GetDapperConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}

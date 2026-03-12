using System.Data;

namespace Acesohealth.Core.Common.Interfaces
{
    public interface IDapperSqlConnectionService
    {
        IDbConnection GetDapperConnection();
    }
}

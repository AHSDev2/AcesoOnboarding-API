namespace Acesohealth.Core.Common.Interfaces
{
    public interface IConnectionStringService
    {
        string GetMsSqlConnectionString();
        string GetPostgreConnectionString();
    }
}

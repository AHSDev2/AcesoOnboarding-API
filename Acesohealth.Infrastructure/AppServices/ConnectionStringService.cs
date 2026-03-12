using Acesohealth.Core.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Acesohealth.Infrastructure.AppServices
{
    public class ConnectionStringService : IConnectionStringService
    {

        private readonly IConfiguration _Configuration;
        private readonly IHostEnvironment _WebHostEnvironment;

        public ConnectionStringService(IConfiguration Configuration, IHostEnvironment WebHostEnvironment)
        {
            _Configuration = Configuration;
            _WebHostEnvironment = WebHostEnvironment;
        }

        public string GetMsSqlConnectionString()
        {
            return _Configuration.GetConnectionString("AppSqlConnection");
        }

        public string GetPostgreConnectionString()
        {
            return _Configuration.GetConnectionString("AppPostgresConnection");
        }
    }
}

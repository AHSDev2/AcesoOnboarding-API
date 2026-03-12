using Acesohealth.Core.Common.Interfaces;
using Acesohealth.Core.Common.Models;
using Acesohealth.Core.Interfaces;
using Acesohealth.Infrastructure.AppServices;
using Acesohealth.Infrastructure.Extensions;
using Acesohealth.Infrastructure.Implementation;
using Acesohealth.Infrastructure.Implementation.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Text;

namespace Acesohealth.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {

            // configure strongly typed settings object
            services.Configure<JwtSetting>(configuration.GetSection("JWTSettings"));

            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["JWTSettings:Authority"],
                    ValidAudience = configuration["JWTSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWTSettings:Key"]))
                };
            });

            //services.AddDbContext<ApplicationDbContext>(options =>
            //    options.UseSqlServer(configuration.GetConnectionString("AppConnectionString"),
            //        builder =>
            //        {
            //            builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            //            builder.MigrationsHistoryTable(tableName: "__EFMigrationsHistory", schema: "_dbo");
            //        }));

            //-------------Add Services ------------------------
            services.AddTransient<IConnectionStringService, ConnectionStringService>();
            services.AddSingleton<IDapperSqlConnectionService>(new DapperSqlConnectionService(configuration.GetConnectionString("AppConnectionString")));
            services.RegisterApplicationServices(Assembly.GetExecutingAssembly());

            services.AddScoped<IBaseRepository, BaseRepository>();
            services.AddScoped<IMailRepository, MailService>();
            services.AddScoped<IUserRepository, UserService>();


        }
    }
}

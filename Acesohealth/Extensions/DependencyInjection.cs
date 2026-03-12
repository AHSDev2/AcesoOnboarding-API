using Acesohealth.Core.Common.Interfaces;
using Acesohealth.Extensions.AppServices;
using Microsoft.OpenApi.Models;

namespace Acesohealth.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpContextAccessor();
            services.AddSingleton<ICurrentUserService, CurrentUserService>();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "AcesoHealth", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Type = ReferenceType.SecurityScheme,
                                        Id = "Bearer"
                                    }
                                },
                                Array.Empty<string>()
                        }
                    });

                // Set the comments path for the Swagger JSON and UI.
                //var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                //var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                //c.IncludeXmlComments(xmlPath);
            });
            services.AddSignalR();
            services.AddCors(options =>
            {
                options.AddPolicy("corsapp", builder =>
                {
                    builder.WithOrigins(configuration.GetSection("ApplicationUrl").ToString(), "http://localhost:4200")
                           .SetPreflightMaxAge(TimeSpan.FromSeconds(86400))
                           .AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });

            //StripeConfiguration.AppInfo = new AppInfo
            //{
            //    Name = "stripe-samples/checkout-single-subscription",
            //    Url = "https://github.com/stripe-samples/checkout-single-subscription",
            //    Version = "0.0.1",
            //};

            //services.Configure<StripeOptions>(options =>
            //{
            //    options.PublishableKey = configuration.GetSection("Stripe:SecretKey").ToString();
            //    options.SecretKey = configuration.GetSection("Stripe:PublishableKey").ToString();
            //});
            //services.AddControllersWithViews().AddNewtonsoftJson(options =>
            //  options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            // );
            return services;
        }
    }
}

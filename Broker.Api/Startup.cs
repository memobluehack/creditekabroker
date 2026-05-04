using Broker.Api.Services;
using Broker.BusinessLogic.Business;
using Broker.BusinessLogic.Interfaces;
using Broker.DataAccess.Dapper;
using Broker.DataAccess.Data;
using Broker.DataAccess.Interfaces;
using Broker.Models;
using Broker.Models.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Text;

namespace Broker.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            string dbConnectionString = Configuration.GetConnectionString("BrokerDB");

            services.AddAutoMapper(typeof(Startup));
            services.AddControllers();
            services.AddHttpContextAccessor();
            services.Configure<TwilioSettings>(Configuration.GetSection("TwilioSettings"));
            services.Configure<ConstantesSettings>(Configuration.GetSection("ConstantesSettings"));
            services.Configure<RelacionClienteSettings>(Configuration.GetSection("RelacionClienteSettings"));
            services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            services.AddTransient<IDbConnection>((sp) => new MySqlConnection(dbConnectionString));

            services.AddTransient<DapperContext>();
            services.AddTransient<IBancosData, BancosData>();
            services.AddTransient<IDiagnosticadorData, DiagnosticadorData>();
            services.AddTransient<ICuestionarioData, CuestionarioData>();
            services.AddTransient<ICuestionarioBusiness, CuestionarioBusiness>();
            services.AddTransient<IDireccionClienteData, DireccionClienteData>();
            services.AddTransient<IDireccionClienteBusiness, DireccionClienteBusiness>();
            services.AddTransient<INumeroNipData, NumeroNipData>();
            services.AddTransient<INumeroNipBusiness, NumeroNipBusiness>();
            services.AddTransient<IUsuariosData, UsuarioData>();
            services.AddTransient<IUsuarioBusiness, UsuarioBusiness>();
            services.AddTransient<ICirculoCreditoData, CirculoCreditoData>();
            //services.AddTransient<ICirculoCreditoBusiness, CirculoCreditoBusiness>();
            services.AddTransient<IPrecalificaData, PrecalificaData>();
            services.AddTransient<IPrecalificaBusiness, PrecalificaBusiness>();
            services.AddTransient<IPreautorizaBusiness, PreautorizaBusiness>();
            services.AddTransient<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
            services.AddTransient<TokenService>();

            //Accedemos a la sección JwtSettings del archivo appsettings.json
            var jwtSettings = Configuration.GetSection("JwtSettings");
            //Obtenemos la clave secreta guardada en JwtSettings:SecretKey
            string secretKey = jwtSettings.GetValue<string>("SecretKey");
            //Obtenemos el tiempo de vida en minutos del Jwt guardada en JwtSettings:MinutesToExpiration
            int minutes = jwtSettings.GetValue<int>("MinutesToExpiration");
            //Obtenemos el valor del emisor del token en JwtSettings:Issuer
            string issuer = jwtSettings.GetValue<string>("Issuer");
            //Obtenemos el valor de la audiencia a la que está destinado el Jwt en JwtSettings:Audience
            string audience = jwtSettings.GetValue<string>("Audience");

            var key = Encoding.ASCII.GetBytes(secretKey);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;//En el pase a prod o al servidor se debe cambiar a true
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(minutes)
                };
            });

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                   builder =>
                   builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   //.AllowCredentials()
                   );
            });

            services.AddSwaggerGen(c => {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Broker Api",
                    Version = "v1",
                    Description = "",
                    Contact = new OpenApiContact
                    {
                        Name = "Crediteka Team",
                        Email = string.Empty,
                        Url = new Uri("https://crediteka.com/"),
                    },
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else {
                app.UseHsts();
            }

            app.UseCors("CorsPolicy");

            app.UseSwagger();
            app.UseSwaggerUI(c => {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Broker Crediteka API V1");
                c.RoutePrefix = string.Empty;
            });

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();


            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}

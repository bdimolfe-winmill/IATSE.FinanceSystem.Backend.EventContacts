using Microsoft.AspNetCore.OData;
using System.Text.Json;
using System.Text.Json.Serialization;
using IATSE.Common.Library.APIFilters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using IATSE.Common.Library;

namespace IATSE.EventContacts.Services
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            AzureSecretHelper secretHelper = new AzureSecretHelper(
                ServiceHelper.GetAppSetting("keyVaultName"),
                ServiceHelper.GetAppSetting("Tenant"),
                ServiceHelper.GetAppSetting("ClientId"),
                ServiceHelper.GetAppSetting("ClientSecret")
            );

            // Add services to the container.
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add(typeof(RBACFilter));
                options.Filters.Add(typeof(ExceptionHandlingFilter));
            }).AddOData(options => options.Select().Expand().Filter().OrderBy().EnableQueryFeatures(maxTopValue: 500).Count())
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretHelper.GetSecret("JwtKey")))
                };
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseMiddleware<RequestLoggingMiddleware>();


            app.MapControllers();

            app.Run();
        }
    }
}

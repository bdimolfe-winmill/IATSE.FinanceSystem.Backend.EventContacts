using Microsoft.AspNetCore.OData;
using System.Text.Json;
using System.Text.Json.Serialization;
using IATSE.Common.Library.APIFilters;

namespace IATSE.Locals.Services
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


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

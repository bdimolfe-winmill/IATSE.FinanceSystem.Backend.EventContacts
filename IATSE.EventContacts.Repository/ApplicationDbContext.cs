using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using IATSE.Common.Library;

namespace IATSE.EventContacts.Repository
{
    public class ApplicationDbContext : DbContext
    {
        protected readonly IConfiguration _configuration;
        AzureSecretHelper secretHelper = new AzureSecretHelper(
                ServiceHelper.GetAppSetting("keyVaultName"),
                ServiceHelper.GetAppSetting("Tenant"),
                ServiceHelper.GetAppSetting("ClientId"),
                ServiceHelper.GetAppSetting("ClientSecret")
                );

        public ApplicationDbContext(IConfiguration options)
        {
            _configuration = options;

        }

        private String _connectionString;
        public ApplicationDbContext(String connectionString)
        {
            this._connectionString = connectionString;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            GlobalModel.Build(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (String.IsNullOrEmpty(this._connectionString))
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();

                try
                {
                    _connectionString = secretHelper.GetSecret("ApplicationDbContext");
                }
                catch (Exception)
                {

                    _connectionString = String.Empty;
                }
            }
            if (string.IsNullOrEmpty(this._connectionString))
            {
                throw new Exception("No connectionstring specified for IATSE.EventContacts.Repository");
            }
            optionsBuilder.UseSqlServer(_connectionString);
        }
        public DbSet<Entities.Queries.SpEventContactSearchResult> SpEventContactSearchResults { get; set; }
        public DbSet<Entities.Queries.SpEventContactResult> SpEventContactResults { get; set; }
        public DbSet<Entities.Queries.SpAddEventContactResult> SpAddEventContactResults { get; set; }
        public DbSet<Entities.Queries.SpUpdateEventContactResult> SpUpdateEventContactResults { get; set; }
        public DbSet<Entities.Queries.SpGetEventContactEventsResult> SpGetEventContactEventsResults { get; set; }
        public DbSet<Entities.Queries.SpAddEventContactEventResult> SpAddEventContactEventResults { get; set; }
        public DbSet<Entities.Queries.SpUpdateEventContactEventResult> SpUpdateEventContactEventResults { get; set; }
        public DbSet<Entities.Queries.SpDeleteEventContactEventResult> SpDeleteEventContactEventResults { get; set; }
    }
}

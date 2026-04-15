using Microsoft.Extensions.Configuration;
using ETLProject.Models;

namespace ETLProjectDW.Services
{
    public class ConfigService
    {
        public static Config Cargar()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false);

            var configRoot = builder.Build();

            return new Config
            {
                ConnectionString = configRoot.GetConnectionString("Default") ?? "",
                RutaBase = configRoot["Archivos:RutaBase"] ?? ""
            };
        }
    }
}

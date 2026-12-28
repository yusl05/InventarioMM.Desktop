using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Supabase;
using System.Threading.Tasks;

namespace InventarioMM.Desktop
{
    public static class SupabaseService
    {
        private static Client _client;

        public static async Task<Client> GetInstanceAsync()
        {
            if (_client == null)
            {
                await InitializeAsync();
            }
            return _client;
        }

        public static async Task InitializeAsync()
        {
            if (_client != null) return;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var supabaseUrl = configuration["Supabase:Url"]?.Trim();
            var supabaseKey = configuration["Supabase:Key"]?.Trim();

            if (string.IsNullOrEmpty(supabaseUrl) || string.IsNullOrEmpty(supabaseKey))
            {
                throw new InvalidOperationException("Las credenciales de Supabase no están configuradas en el appsettings.json.");
            }

            var options = new SupabaseOptions
            {
                AutoConnectRealtime = false,
                AutoRefreshToken = false
            };

            // Creamos el cliente directamente sin invocar InitializeAsync() global
            _client = new Client(supabaseUrl, supabaseKey, options);
        }
    }
}
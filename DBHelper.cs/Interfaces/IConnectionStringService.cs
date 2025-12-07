using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBHelper.cs.Interfaces
{
    public interface IConnectionStringService
    {
        Task<string> GetConnectionStringAsync(string key);
    }
    // 3. Service implementation with ADO.NET
    public class ConnectionStringService : IConnectionStringService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly string _masterConnectionString; // Connection to DB storing connection strings
        private const string CachePrefix = "ConnStr_";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromHours(1);

        public ConnectionStringService(IMemoryCache memoryCache, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _masterConnectionString = configuration.GetConnectionString("MasterConnection");
        }

        public async Task<string> GetConnectionStringAsync(string key)
        {
            string cacheKey = $"{CachePrefix}{key}";

            // Try to get from cache first
            if (_memoryCache.TryGetValue(cacheKey, out string cachedConnectionString))
            {
                return cachedConnectionString;
            }

            // If not in cache, get from database using ADO.NET
            string connectionString = await GetConnectionStringFromDbAsync(key);

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new Exception($"Connection string with key '{key}' not found");
            }

            // Store in cache
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _cacheExpiration,
                SlidingExpiration = TimeSpan.FromMinutes(30)
            };

            _memoryCache.Set(cacheKey, connectionString, cacheOptions);

            return connectionString;
        }

        private async Task<string> GetConnectionStringFromDbAsync(string key)
        {
            using var connection = new SqlConnection(_masterConnectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand(
                "SELECT value as ConnectionString FROM GlobleConfigInfo WHERE IsActive = 1 and Name = @Key",
                connection);

            command.Parameters.AddWithValue("@Key", key);

            var result = await command.ExecuteScalarAsync();
            return result?.ToString();
        }
    }
}

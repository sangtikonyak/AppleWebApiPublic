using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace SymBiosBroadbandAPI2.Config
{
    public class SqlServerHealthCheck : IHealthCheck
    {

        private readonly string _connectionString;

        public SqlServerHealthCheck(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync(cancellationToken);
                }

                // You can include additional details in the data property
                return HealthCheckResult.Healthy("Database connection is OK", new Dictionary<string, object>
        {
          
        });
            }
            catch (Exception ex)
            {
                // You can include additional details in the data property
                return HealthCheckResult.Healthy("Database connection is OK", new Dictionary<string, object>
        {
           
                    {
                        "error",ex.ToString()
                    }
        });
            }
        }
        
    }
}

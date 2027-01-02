namespace EmployeeDep.Repository.Test;

/// <summary>
/// Test database configuration helper class
/// </summary>
public static class TestDatabase
{
    /// <summary>
    /// Connection string for the test database
    /// Configure this with your test SQL Server instance
    /// Tries multiple connection string formats for flexibility
    /// </summary>
    public static string ConnectionString
    {
        get
        {
            // Try to get from environment variable first
            var envConnectionString = Environment.GetEnvironmentVariable("TEST_CONNECTION_STRING");
            if (!string.IsNullOrEmpty(envConnectionString))
            {
                return envConnectionString;
            }

            // Default connection string - modify for your environment
            // Options:
            // 1. For Local SQL Server: "Server=(localdb)\\mssqllocaldb;Database=EmployeeDepTest;Integrated Security=true;TrustServerCertificate=true;"
            // 2. For SQL Server Express: "Server=.\\SQLEXPRESS;Database=EmployeeDepTest;Trusted_Connection=true;TrustServerCertificate=true;"
            // 3. For named instance: "Server=localhost\\INSTANCENAME;Database=EmployeeDepTest;Trusted_Connection=true;TrustServerCertificate=true;"
            return "Server=(localdb)\\mssqllocaldb;Database=EmployeeDepTest;Integrated Security=true;TrustServerCertificate=true;";
        }
    }
}


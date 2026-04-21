using System.Data.SqlClient;

namespace Weiqi.Data;

public static class DbConnection
{
    public static string ConnectionString { get; set; } =
        @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\WeiqiDB.mdf;Integrated Security=True;Connect Timeout=30";

    public static SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public static bool EnsureDatabaseExists()
    {
        try
        {
            var masterConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True";
            using var connection = new SqlConnection(masterConnectionString);
            connection.Open();

            var dbName = "WeiqiDB";
            var checkCmd = new SqlCommand($"SELECT database_id FROM sys.databases WHERE name = @dbName", connection);
            checkCmd.Parameters.AddWithValue("@dbName", dbName);
            var result = checkCmd.ExecuteScalar();

            if (result == null)
            {
                var createCmd = new SqlCommand($"CREATE DATABASE {dbName}", connection);
                createCmd.ExecuteNonQuery();
                return true;
            }
            return true;
        }
        catch
        {
            return false;
        }
    }
}

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

Console.WriteLine($"Runtime version: {Environment.Version}");

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string? cs = config.GetConnectionString("StudentDB");
if (string.IsNullOrWhiteSpace(cs))
{
    Console.WriteLine("Connection string 'StudentDB' not found. Set it with dotnet user-secrets.");
    return;
}

try
{
    await using var conn = new SqlConnection(cs);
    await conn.OpenAsync();

    await using var cmd = new SqlCommand("SELECT COUNT(*) FROM Studentet", conn);
    var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

    Console.WriteLine($"Rows in Studentet: {count}");
}
catch (SqlException ex)
{
    Console.WriteLine($"Database error: {ex.Message}");
}
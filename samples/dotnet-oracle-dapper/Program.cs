using System.Data;
using Dapper;
using Oracle.ManagedDataAccess.Client;

var connectionString = Environment.GetEnvironmentVariable("ORACLE_CONNECTION_STRING")
    ?? "User Id=appuser;Password=AppPass123!;Data Source=localhost:1521/XEPDB1;";

await using var connection = new OracleConnection(connectionString);
await connection.OpenAsync();

// Ensure demo table exists (ignores ORA-00955: name already used by an existing object).
const string createTableSql = @"
BEGIN
  EXECUTE IMMEDIATE '
    CREATE TABLE demo_items (
      id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
      name VARCHAR2(100) NOT NULL,
      created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
    )';
EXCEPTION
  WHEN OTHERS THEN
    IF SQLCODE != -955 THEN RAISE; END IF;
END;";

await connection.ExecuteAsync(createTableSql);

// Insert a row and get the generated id.
var parameters = new DynamicParameters();
parameters.Add("name", $"Hello from Dapper @ {DateTimeOffset.UtcNow:O}");
parameters.Add("id", dbType: DbType.Int32, direction: ParameterDirection.Output);

const string insertSql = "INSERT INTO demo_items (name) VALUES (:name) RETURNING id INTO :id";
await connection.ExecuteAsync(insertSql, parameters);
var newId = parameters.Get<int>("id");

// Read rows back.
var rows = await connection.QueryAsync<(int Id, string Name, DateTime CreatedAt)>(
    "SELECT id, name, created_at FROM demo_items ORDER BY id DESC FETCH FIRST 5 ROWS ONLY");

Console.WriteLine($"Inserted row id: {newId}");
Console.WriteLine("Last 5 rows:");
foreach (var row in rows)
{
    Console.WriteLine($"- {row.Id}: {row.Name} (created_at={row.CreatedAt:O})");
}

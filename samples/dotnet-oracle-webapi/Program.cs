using System.Data;
using System.ComponentModel.DataAnnotations;
using Dapper;
using Oracle.ManagedDataAccess.Client;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetValue<string>(
    "ORACLE_CONNECTION_STRING",
    Environment.GetEnvironmentVariable("ORACLE_CONNECTION_STRING") ??
    "User Id=appuser;Password=AppPass123!;Data Source=localhost:1521/XEPDB1;");

builder.Services.AddSingleton(new OracleConnectionStringBuilder(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();

app.MapGet("/", async () => 
{
    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");
    return Results.File(await System.IO.File.ReadAllBytesAsync(filePath), "text/html");
});
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/items", async (OracleConnectionStringBuilder csb) =>
{
    await using var conn = await Open(csb);
    await EnsureTable(conn);
    var rows = await conn.QueryAsync<DemoItem>(
        "SELECT id, name, created_at AS CreatedAt FROM demo_items ORDER BY id DESC");
    return Results.Ok(rows);
});

app.MapGet("/api/items/{id:int}", async (int id, OracleConnectionStringBuilder csb) =>
{
    await using var conn = await Open(csb);
    await EnsureTable(conn);
    var item = await conn.QuerySingleOrDefaultAsync<DemoItem>(
        "SELECT id, name, created_at AS CreatedAt FROM demo_items WHERE id = :id",
        new { id });
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapPost("/api/items", async (CreateItemRequest body, OracleConnectionStringBuilder csb) =>
{
    if (string.IsNullOrWhiteSpace(body.Name))
        return Results.BadRequest("Name is required");

    await using var conn = await Open(csb);
    await EnsureTable(conn);

    var parameters = new DynamicParameters();
    parameters.Add("name", body.Name.Trim());
    parameters.Add("id", dbType: DbType.Int32, direction: ParameterDirection.Output);

    const string insertSql = "INSERT INTO demo_items (name) VALUES (:name) RETURNING id INTO :id";
    await conn.ExecuteAsync(insertSql, parameters);
    var newId = parameters.Get<int>("id");

    var item = await conn.QuerySingleAsync<DemoItem>(
        "SELECT id, name, created_at AS CreatedAt FROM demo_items WHERE id = :id",
        new { id = newId });

    return Results.Created($"/api/items/{newId}", item);
})
.Accepts<CreateItemRequest>("application/json")
.Produces<DemoItem>(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest)
;

app.MapPut("/api/items/{id:int}", async (int id, UpdateItemRequest body, OracleConnectionStringBuilder csb) =>
{
    if (string.IsNullOrWhiteSpace(body.Name))
        return Results.BadRequest("Name is required");

    await using var conn = await Open(csb);
    await EnsureTable(conn);

    var affected = await conn.ExecuteAsync(
        "UPDATE demo_items SET name = :name WHERE id = :id",
        new { id, name = body.Name.Trim() });

    if (affected == 0)
        return Results.NotFound();

    var item = await conn.QuerySingleAsync<DemoItem>(
        "SELECT id, name, created_at AS CreatedAt FROM demo_items WHERE id = :id",
        new { id });
    return Results.Ok(item);
})
.Accepts<UpdateItemRequest>("application/json")
.Produces<DemoItem>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.Produces(StatusCodes.Status400BadRequest)
;

app.MapDelete("/api/items/{id:int}", async (int id, OracleConnectionStringBuilder csb) =>
{
    await using var conn = await Open(csb);
    var affected = await conn.ExecuteAsync("DELETE FROM demo_items WHERE id = :id", new { id });
    return affected == 0 ? Results.NotFound() : Results.NoContent();
});

app.Run();

static async Task<OracleConnection> Open(OracleConnectionStringBuilder csb)
{
    var conn = new OracleConnection(csb.ConnectionString);
    await conn.OpenAsync();
    return conn;
}

static async Task EnsureTable(OracleConnection conn)
{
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

    await conn.ExecuteAsync(createTableSql);
}

record DemoItem(decimal Id, string Name, DateTime CreatedAt);

class CreateItemRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;
}

class UpdateItemRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; init; } = string.Empty;
}

using System.Data;
using Microsoft.Data.SqlClient;
namespace IncidentLog.Data;

public interface IIncidentStore
{
    Task<List<IncidentRow>> SearchAsync(int institutionId, DateOnly from, DateOnly to);
    Task<IncidentInput?> GetAsync(int id);
    Task<int> SaveAsync(IncidentInput input, string user);
}

// Calls stored procedures with parameters, so user input is never glued into SQL text.
public class SqlIncidentStore(IConfiguration config) : IIncidentStore
{
    private async Task<SqlCommand> CommandAsync(string procedure)
    {
        var connection = new SqlConnection(config.GetConnectionString("IncidentLog"));
        await connection.OpenAsync();
        return new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure };
    }

    public async Task<List<IncidentRow>> SearchAsync(int institutionId, DateOnly from, DateOnly to)
    {
        await using var command = await CommandAsync("dbo.SearchIncidents");
        await using var connection = command.Connection;
        command.Parameters.Add("@InstitutionId", SqlDbType.Int).Value = institutionId;
        command.Parameters.Add("@From", SqlDbType.Date).Value = from.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@To", SqlDbType.Date).Value = to.ToDateTime(TimeOnly.MinValue);
        var rows = new List<IncidentRow>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            rows.Add(new(reader.GetInt32(0), reader.GetDateTime(1), reader.GetString(2), reader.GetString(3), reader.GetString(4)));
        return rows;
    }

    public async Task<IncidentInput?> GetAsync(int id)
    {
        await using var command = await CommandAsync("dbo.GetIncident");
        await using var connection = command.Connection;
        command.Parameters.Add("@IncidentId", SqlDbType.Int).Value = id;
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;
        return new IncidentInput
        {
            IncidentId = reader.GetInt32(0), InstitutionId = reader.GetInt32(1), CategoryId = reader.GetInt32(2),
            OccurredOn = reader.GetDateTime(3), Status = reader.GetString(4), Summary = reader.GetString(5)
        };
    }

    public async Task<int> SaveAsync(IncidentInput input, string user)
    {
        await using var command = await CommandAsync("dbo.SaveIncident");
        await using var connection = command.Connection;
        var p = command.Parameters;
        p.Add("@IncidentId", SqlDbType.Int).Value = input.IncidentId;
        p.Add("@InstitutionId", SqlDbType.Int).Value = input.InstitutionId;
        p.Add("@CategoryId", SqlDbType.Int).Value = input.CategoryId;
        p.Add("@OccurredOn", SqlDbType.DateTime2).Value = input.OccurredOn;
        p.Add("@Status", SqlDbType.VarChar, 10).Value = input.Status;
        p.Add("@Summary", SqlDbType.NVarChar, 200).Value = input.Summary;
        p.Add("@User", SqlDbType.NVarChar, 100).Value = user;
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }
}

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NewStock.EFModels;
using NewStock.Models;
using System.Data;
using System.Text.Json;

namespace NewStock.Services;

public sealed class BacktestService(NewStockContext db)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<BacktestResponse> RunAsync(
        IReadOnlyList<BacktestSignal> signals,
        CancellationToken cancellationToken = default)
    {
        var json = new SqlParameter("@SignalsJson", SqlDbType.NVarChar, -1)
        {
            Value = JsonSerializer.Serialize(signals, JsonOptions)
        };
        var rows = await db.Database
            .SqlQueryRaw<BacktestResult>("EXEC dbo.BacktestStockSignals @Signals = @SignalsJson", json)
            .ToListAsync(cancellationToken);
        return new BacktestResponse(rows);
    }
}

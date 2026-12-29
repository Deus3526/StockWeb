using Microsoft.EntityFrameworkCore;
using NewStock.EFModels;
using NewStock.Models;

namespace NewStock.Services;

/// <summary>
/// 策略預存程序呼叫（對齊 StockWeb：<c>_db.Database.SqlQuery&lt;T&gt;($"exec … @date={date}")</c>）。
/// </summary>
public sealed class StrategyService(NewStockContext db)
{
    /// <summary>
    /// 執行 <c>[dbo].[Strategy突破15日盤整]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyBreakoutAfter15DaysRow>> GetBreakoutAfter15DaysAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Database
            .SqlQuery<StrategyBreakoutAfter15DaysRow>($"exec [dbo].[Strategy突破15日盤整] @date={date}")
            .ToListAsync(cancellationToken);

        return rows;
    }

    /// <summary>
    /// 執行 <c>[dbo].[Strategy隔日沖]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyDayTradeRow>> GetDayTradeAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Database
            .SqlQuery<StrategyDayTradeRow>($"exec [dbo].[Strategy隔日沖] @date={date}")
            .ToListAsync(cancellationToken);

        return rows;
    }

    /// <summary>
    /// 執行 <c>[dbo].[Strategy隔日沖V2]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyDayTradeV2Row>> GetDayTradeV2Async(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Database
            .SqlQuery<StrategyDayTradeV2Row>($"exec [dbo].[Strategy隔日沖V2] @date={date}")
            .ToListAsync(cancellationToken);

        return rows;
    }

    /// <summary>
    /// 執行 <c>[dbo].[Strategy隔日沖V3昨日漲停]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyDayTradeV3PreviousLimitUpRow>> GetDayTradeV3PreviousLimitUpAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Database
            .SqlQuery<StrategyDayTradeV3PreviousLimitUpRow>($"exec [dbo].[Strategy隔日沖V3昨日漲停] @date={date}")
            .ToListAsync(cancellationToken);

        return rows;
    }

    /// <summary>
    /// 執行日期區間的 <c>[dbo].[Strategy隔日沖V4]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyDayTradeV4Row>> GetDayTradeV4Async(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await db.Database
            .SqlQuery<StrategyDayTradeV4Row>($"exec [dbo].[Strategy隔日沖V4] @startDate={startDate}, @endDate={endDate}")
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 執行日期區間的 <c>[dbo].[Strategy隔日沖V5]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyDayTradeV5Row>> GetDayTradeV5Async(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return await db.Database
            .SqlQuery<StrategyDayTradeV5Row>($"exec [dbo].[Strategy隔日沖V5] @startDate={startDate}, @endDate={endDate}")
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 執行 <c>[dbo].[Strategy10日線放量上漲]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyTenDayLineVolumeRiseRow>> GetTenDayLineVolumeRiseAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Database
            .SqlQuery<StrategyTenDayLineVolumeRiseRow>($"exec [dbo].[Strategy10日線放量上漲] @date={date}")
            .ToListAsync(cancellationToken);

        return rows;
    }

    /// <summary>
    /// 執行 <c>[dbo].[Strategy創高後拉回止跌]</c>。
    /// </summary>
    public async Task<IReadOnlyList<StrategyNewHighPullbackReversalRow>> GetNewHighPullbackReversalAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var rows = await db.Database
            .SqlQuery<StrategyNewHighPullbackReversalRow>($"exec [dbo].[Strategy創高後拉回止跌] @date={date}")
            .ToListAsync(cancellationToken);

        return rows;
    }
}
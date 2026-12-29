using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using NewStock.Models;
using NewStock.Services;
using System.Text.Json.Serialization;

namespace NewStock.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class StrategyController(StrategyService strategyService) : ControllerBase
{
    /// <summary>
    /// 15日盤整後突破（對應 SP <c>dbo.[Strategy突破15日盤整]</c>，邏輯同 StockWeb Strategy25）。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(StrategyBreakoutAfter15DaysResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StrategyBreakoutAfter15DaysResponse>> BreakoutAfter15Days(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var rows = await strategyService.GetBreakoutAfter15DaysAsync(date, cancellationToken).ConfigureAwait(false);
        var summary = rows.Select(static r => new StrategyBreakoutAfter15DaysStockSummary(r.StockId, r.StockName)).ToArray();
        return Ok(new StrategyBreakoutAfter15DaysResponse(rows.Count, summary, rows));
    }

    /// <summary>
    /// 隔日沖候選（對應 SP <c>dbo.[Strategy隔日沖]</c>）。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(StrategyDayTradeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StrategyDayTradeResponse>> DayTrade(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var rows = await strategyService.GetDayTradeAsync(date, cancellationToken).ConfigureAwait(false);
        var summary = rows.Select(static r => new StrategyDayTradeStockSummary(r.StockId, r.StockName)).ToArray();
        return Ok(new StrategyDayTradeResponse(rows.Count, summary, rows));
    }

    /// <summary>
    /// 隔日沖 V2 候選（對應 SP <c>dbo.[Strategy隔日沖V2]</c>）。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(StrategyDayTradeV2Response), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StrategyDayTradeV2Response>> DayTradeV2(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var rows = await strategyService.GetDayTradeV2Async(date, cancellationToken).ConfigureAwait(false);
        var summary = rows.Select(static r => new StrategyDayTradeStockSummary(r.StockId, r.StockName)).ToArray();
        return Ok(new StrategyDayTradeV2Response(rows.Count, summary, rows));
    }

    /// <summary>
    /// 隔日沖 V3 昨日漲停候選（對應 SP <c>dbo.[Strategy隔日沖V3昨日漲停]</c>）。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(StrategyDayTradeV3PreviousLimitUpResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StrategyDayTradeV3PreviousLimitUpResponse>> DayTradeV3PreviousLimitUp(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var rows = await strategyService.GetDayTradeV3PreviousLimitUpAsync(date, cancellationToken).ConfigureAwait(false);
        var summary = rows.Select(static r => new StrategyDayTradeStockSummary(r.StockId, r.StockName)).ToArray();
        return Ok(new StrategyDayTradeV3PreviousLimitUpResponse(rows.Count, summary, rows));
    }

    /// <summary>
    /// 隔日沖 V4 候選；起訖日期皆含，回傳股票、日期、收盤價及四條均線。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StrategyDayTradeV4Row>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<StrategyDayTradeV4Row>>> DayTradeV4(
        [FromQuery, BindRequired] DateOnly startDate,
        [FromQuery, BindRequired] DateOnly endDate,
        CancellationToken cancellationToken)
    {
        if (startDate > endDate)
        {
            ModelState.AddModelError(nameof(endDate), "endDate 不可早於 startDate。");
            return ValidationProblem(ModelState);
        }

        var rows = await strategyService.GetDayTradeV4Async(startDate, endDate, cancellationToken);
        return Ok(rows);
    }

    /// <summary>
    /// 隔日沖 V5 候選；起訖日期皆含，回傳股票、日期及收盤價。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StrategyDayTradeV5Row>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<StrategyDayTradeV5Row>>> DayTradeV5(
        [FromQuery, BindRequired] DateOnly startDate,
        [FromQuery, BindRequired] DateOnly endDate,
        CancellationToken cancellationToken)
    {
        if (startDate > endDate)
        {
            ModelState.AddModelError(nameof(endDate), "endDate 不可早於 startDate。");
            return ValidationProblem(ModelState);
        }

        var rows = await strategyService.GetDayTradeV5Async(startDate, endDate, cancellationToken);
        return Ok(rows);
    }

    /// <summary>
    /// 10日線放量上漲候選（對應 SP <c>dbo.[Strategy10日線放量上漲]</c>）。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(StrategyTenDayLineVolumeRiseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StrategyTenDayLineVolumeRiseResponse>> TenDayLineVolumeRise(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var rows = await strategyService.GetTenDayLineVolumeRiseAsync(date, cancellationToken).ConfigureAwait(false);
        var summary = rows.Select(static r => new StrategyDayTradeStockSummary(r.StockId, r.StockName)).ToArray();
        return Ok(new StrategyTenDayLineVolumeRiseResponse(rows.Count, summary, rows));
    }

    /// <summary>
    /// 創高後拉回止跌候選（對應 SP <c>dbo.[Strategy創高後拉回止跌]</c>）。
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(StrategyNewHighPullbackReversalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StrategyNewHighPullbackReversalResponse>> NewHighPullbackReversal(
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var rows = await strategyService.GetNewHighPullbackReversalAsync(date, cancellationToken).ConfigureAwait(false);
        var summary = rows.Select(static r => new StrategyDayTradeStockSummary(r.StockId, r.StockName)).ToArray();
        return Ok(new StrategyNewHighPullbackReversalResponse(rows.Count, summary, rows));
    }
}

/// <summary>
/// 與 StockWeb <c>Strategy25</c> API 相同：<c>Result</c> 為簡表（StockId、StockName），<c>DetailResult</c> 為完整欄位。
/// </summary>
public sealed record StrategyBreakoutAfter15DaysStockSummary(short StockId, string StockName);

public sealed record StrategyBreakoutAfter15DaysResponse(
    [property: JsonPropertyOrder(0)] int Count,
    [property: JsonPropertyOrder(1)] IReadOnlyList<StrategyBreakoutAfter15DaysStockSummary> Result,
    [property: JsonPropertyOrder(2)] IReadOnlyList<StrategyBreakoutAfter15DaysRow> DetailResult);

/// <summary>
/// 隔日沖策略 API：<c>Result</c> 為簡表（StockId、StockName），<c>DetailResult</c> 為完整欄位。
/// </summary>
public sealed record StrategyDayTradeStockSummary(short StockId, string StockName);

public sealed record StrategyDayTradeResponse(
    [property: JsonPropertyOrder(0)] int Count,
    [property: JsonPropertyOrder(1)] IReadOnlyList<StrategyDayTradeStockSummary> Result,
    [property: JsonPropertyOrder(2)] IReadOnlyList<StrategyDayTradeRow> DetailResult);

public sealed record StrategyDayTradeV2Response(
    [property: JsonPropertyOrder(0)] int Count,
    [property: JsonPropertyOrder(1)] IReadOnlyList<StrategyDayTradeStockSummary> Result,
    [property: JsonPropertyOrder(2)] IReadOnlyList<StrategyDayTradeV2Row> DetailResult);

public sealed record StrategyDayTradeV3PreviousLimitUpResponse(
    [property: JsonPropertyOrder(0)] int Count,
    [property: JsonPropertyOrder(1)] IReadOnlyList<StrategyDayTradeStockSummary> Result,
    [property: JsonPropertyOrder(2)] IReadOnlyList<StrategyDayTradeV3PreviousLimitUpRow> DetailResult);

public sealed record StrategyTenDayLineVolumeRiseResponse(
    [property: JsonPropertyOrder(0)] int Count,
    [property: JsonPropertyOrder(1)] IReadOnlyList<StrategyDayTradeStockSummary> Result,
    [property: JsonPropertyOrder(2)] IReadOnlyList<StrategyTenDayLineVolumeRiseRow> DetailResult);

public sealed record StrategyNewHighPullbackReversalResponse(
    [property: JsonPropertyOrder(0)] int Count,
    [property: JsonPropertyOrder(1)] IReadOnlyList<StrategyDayTradeStockSummary> Result,
    [property: JsonPropertyOrder(2)] IReadOnlyList<StrategyNewHighPullbackReversalRow> DetailResult);

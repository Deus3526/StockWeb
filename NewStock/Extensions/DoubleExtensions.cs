using System.Globalization;

namespace NewStock.Extensions
{
    public static class DoubleExtensions
    {
        /// <summary>
        /// 將0.06轉換為6%
        /// </summary>
        /// <param name="rate"></param>
        /// <returns></returns>
        public static string? ToPercentageText(this double? rate) => rate?.ToString("0.##%", CultureInfo.InvariantCulture);
        /// <summary>
        /// 將0.06轉換為6%
        /// </summary>
        /// <param name="rate"></param>
        /// <returns></returns>
        public static string ToPercentageText(this double rate) => rate.ToString("0.##%", CultureInfo.InvariantCulture);
    }
}

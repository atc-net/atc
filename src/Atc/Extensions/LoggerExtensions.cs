// ReSharper disable once CheckNamespace
namespace Atc;

[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class LoggerExtensions
{
    /// <param name="logger">The logger.</param>
    extension(ILogger logger)
    {
        /// <summary>Logs the key value item.</summary>
        /// <param name="logKeyValueItem">The log key value item.</param>
        /// <param name="includeKey">if set to <see langword="true" /> [include key].</param>
        /// <param name="includeDescription">if set to <see langword="true" /> [include description].</param>
        public void LogKeyValueItem(
            LogKeyValueItem logKeyValueItem,
            bool includeKey = true,
            bool includeDescription = true)
        {
            ArgumentNullException.ThrowIfNull(logger);

            if (logKeyValueItem is null)
            {
                throw new ArgumentNullException(nameof(logKeyValueItem));
            }

            var message = logKeyValueItem.GetLogMessage(includeKey, includeDescription);

            switch (logKeyValueItem.LogCategory)
            {
                case LogCategoryType.Critical:
                    logger.LogCritical("{Message}", message);
                    break;
                case LogCategoryType.Error:
                    logger.LogError("{Message}", message);
                    break;
                case LogCategoryType.Warning:
                    logger.LogWarning("{Message}", message);
                    break;
                case LogCategoryType.Security:
                case LogCategoryType.Audit:
                case LogCategoryType.Service:
                case LogCategoryType.UI:
                case LogCategoryType.Information:
                    logger.LogInformation("{Message}", message);
                    break;
                case LogCategoryType.Debug:
                    logger.LogDebug("{Message}", message);
                    break;
                case LogCategoryType.Trace:
                    logger.LogTrace("{Message}", message);
                    break;
                default:
                    throw new SwitchCaseDefaultException(logKeyValueItem.LogCategory);
            }
        }

        /// <summary>Logs the key value items.</summary>
        /// <param name="logKeyValueItems">The log key value items.</param>
        /// <param name="includeKey">if set to <see langword="true" /> [include key].</param>
        /// <param name="includeDescription">if set to <see langword="true" /> [include description].</param>
        public void LogKeyValueItems(
            List<LogKeyValueItem> logKeyValueItems,
            bool includeKey = true,
            bool includeDescription = true)
        {
            ArgumentNullException.ThrowIfNull(logger);

            if (logKeyValueItems is null)
            {
                throw new ArgumentNullException(nameof(logKeyValueItems));
            }

            foreach (var item in logKeyValueItems)
            {
                logger.LogKeyValueItem(item, includeKey, includeDescription);
            }
        }
    }
}
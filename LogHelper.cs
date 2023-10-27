using Microsoft.Extensions.Logging;
using MuTian.Sky.LogManager.Dtos;
using MuTian.Sky.LogManager.Interfaces;

namespace MuTian.Sky.LogManager
{
    public class LogHelper : ILogHelper
    {

        private readonly ILogger<LogHelper> _logger;

        public LogHelper(ILogger<LogHelper> logger)
        {
            _logger = logger;
        }

        public Task LogRequestInfo(HttpLogInfoDto logInfo)
        {
            return Task.Run(() =>
            {
                _logger.LogInformation(LogTemplate.RequestTemplate(logInfo));
            });
        }

        public Task LogRequestError(HttpLogInfoDto logInfo)
        {
            return Task.Run(() =>
            {
                _logger.LogError(LogTemplate.RequestErrorTemplate(logInfo));
            });
        }
    }
}


using Microsoft.Extensions.Logging;
using MuTian.Sky.LogManager.Dtos;
using MuTian.Sky.LogManager.Interfaces;
using NLog;

namespace MuTian.Sky.LogManager
{
    public class LogManager : ILogManager
    {

        private readonly ILogger<LogManager> _logger;

        public LogManager(ILogger<LogManager> logger)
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


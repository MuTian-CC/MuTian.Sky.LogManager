using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MuTian.Sky.LogManager.Dtos;
using NLog.Web;
using Serilog;

namespace MuTian.Sky.LogManager.Extensions
{
    public static class ILoggingBuilderExtensions
    {
        public static ILoggingBuilder AddSysNLog(this ILoggingBuilder logging)
        {
            logging.AddNLog("ConfigFile/Nlog.config");
            return logging;
        }

        public static ILoggingBuilder AddSysSerilog(this ILoggingBuilder logging, IConfiguration configuration)
        {
            var serilogSettings = configuration.GetSection("Logging:FileLog").Get<List<SerilogSettingDto>>();
            if (serilogSettings.Count > 0)
            {
                var logConfiguration = new LoggerConfiguration().MinimumLevel.Debug().Enrich.FromLogContext();
                foreach (var setting in serilogSettings)
                {
                    var conf = logConfiguration.WriteTo;
                    if (setting.FilterLevel != null)
                    {
                        conf.Logger(c => c.Filter.ByIncludingOnly(x => x.Level == setting.FilterLevel)
                        .WriteTo.Async(a => a.File(
                            path: setting.Path,
                            outputTemplate: setting.OutputTemplate,
                            rollingInterval: Enum.Parse<RollingInterval>(setting.RollingInterval),
                            fileSizeLimitBytes: setting.FileSizeLimit,
                            retainedFileCountLimit: setting.FileCountLimit,
                            retainedFileTimeLimit: setting.FileTimeLimit == -1 ? null : TimeSpan.FromDays(setting.FileTimeLimit)
                        )));
                    }
                    else
                    {
                        conf.Async(a => a.File(
                            path: setting.Path,
                            outputTemplate: setting.OutputTemplate,
                            rollingInterval: Enum.Parse<RollingInterval>(setting.RollingInterval),
                            fileSizeLimitBytes: setting.FileSizeLimit,
                            retainedFileCountLimit: setting.FileCountLimit,
                            retainedFileTimeLimit: setting.FileTimeLimit == -1 ? null : TimeSpan.FromDays(setting.FileTimeLimit)
                        ));
                    }

                }
                Log.Logger = logConfiguration.CreateLogger();
                logging.AddSerilog();
            }
            return logging;
        }
    }
}

using Autofac.Extensions.DependencyInjection;
using Autofac;
using Microsoft.AspNetCore.Builder;
using MuTian.Sky.Core.Extensions;
using MuTian.Sky.LogManager.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using MuTian.Sky.LogManager.Extensions;
using Microsoft.Extensions.Configuration;
using MuTian.Sky.LogManager.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Events;
using MuTian.Sky.Core;

namespace MuTian.Sky.LogManager.Test
{
    public class LogHelperTest
    {
        [Fact]
        public void LogRequestInfoTest()
        {
            HttpLogInfoDto httpLogInfoDto = new HttpLogInfoDto()
            {
                ActionName = "Action",
                BeginTime = DateTime.Now,
                ControllerName = "Action",
                Message = "Message",
                Ip = "123",
                Method = "123dd"
            };
            var builder = WebApplication.CreateBuilder();
            var cfgBuild = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            IConfiguration configuration = cfgBuild.Build();
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
            {
                containerBuilder.RegisterInstance(configuration).As<IConfiguration>();
                containerBuilder.RegisterModule<MuTianAutomaticInjectionModule>();
                containerBuilder.RegisterModule<MuTianLogManagerModule>();
            });
            builder.Logging.AddSysSerilog(configuration);
            var app = builder.Build();
            var logger = app.Services.GetService<ILogManager>();
            logger.LogRequestError(httpLogInfoDto);
            var serilogSettings = configuration.GetSection("Logging:FileLog").Get<List<SerilogSettingDto>>();
            var dirPath = Directory.GetCurrentDirectory() + "/" + serilogSettings.First(c => c.FilterLevel == LogEventLevel.Error).Path;
            Assert.True(Directory.Exists(Path.GetDirectoryName(dirPath)));
        }
    }
}

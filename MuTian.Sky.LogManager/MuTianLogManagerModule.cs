using Autofac;
using MuTian.Sky.LogManager.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.LogManager
{
    public class MuTianLogManagerModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<LogManager>().As<ILogManager>().SingleInstance().PropertiesAutowired();
        }
    }
}

using MuTian.Sky.Core.Dependency;
using MuTian.Sky.LogManager.Dtos;

namespace MuTian.Sky.LogManager.Interfaces
{
    public interface ILogManager : IDependencySingleton
    {
        Task LogRequestError(HttpLogInfoDto logInfo);

        Task LogRequestInfo(HttpLogInfoDto logInfo);
    }
}

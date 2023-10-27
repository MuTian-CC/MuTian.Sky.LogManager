using Serilog.Events;

namespace MuTian.Sky.LogManager.Dtos
{
    public class SerilogSettingDto
    {
        public LogEventLevel? FilterLevel { set; get; }
        public string Path { set; get; }
        public string RollingInterval { set; get; }
        public long FileSizeLimit { set; get; }
        public int FileCountLimit { set; get; }
        public int FileTimeLimit { set; get; }
        public string OutputTemplate { set; get; }
    }
}

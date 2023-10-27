namespace MuTian.Sky.LogManager.Dtos
{
    public class HttpLogInfoDto
    {
        public string? ActionName { get; set; }
        public string? ControllerName { get; set; }
        public string? Method { get; set; }
        public DateTime BeginTime { set; get; }
        public double CostTime { set; get; }
        public string? Token { set; get; }
        public string? Ip { set; get; }
        public string? Url { set; get; }
        public string? RequestParams { set; get; }
        public string? ResponseParams { set; get; }

        public string? Message { set; get; }
        public string? StackTrace { set; get; }

    }
}

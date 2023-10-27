namespace MuTian.Sky.LogManager.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class LogSettingAttribute : Attribute
    {
        public bool IsRecordRequestParams { set; get; } = true;
        public bool IsRecordResponseParams { set; get; } = true;
    }
}

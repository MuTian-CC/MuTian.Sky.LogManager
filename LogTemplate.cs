using MuTian.Sky.LogManager.Dtos;
using System.Text;

namespace MuTian.Sky.LogManager
{
    public class LogTemplate
    {
        public static string RequestErrorTemplate(HttpLogInfoDto logInfo)
        {
            StringBuilder strInfo = new StringBuilder();
            strInfo.AppendLine("请求时间: " + logInfo.BeginTime);
            strInfo.AppendLine("请求方法: " + logInfo.Method);
            strInfo.AppendLine("请求地址: " + logInfo.Url);
            strInfo.AppendLine("操作人:   " + logInfo.Token);
            strInfo.AppendLine("IP地址:  " + logInfo.Ip);
            strInfo.AppendLine("请求内容: " + logInfo.RequestParams);
            strInfo.AppendLine("错误内容: " + logInfo.Message);
            strInfo.AppendLine("错误跟踪: " + logInfo.StackTrace);
            strInfo.AppendLine("-----------------------------------------------------------------------------------------------------------------------------");
            return strInfo.ToString();
        }

        public static string RequestTemplate(HttpLogInfoDto logInfo)
        {
            StringBuilder strInfo = new StringBuilder();
            strInfo.AppendLine("请求时间: " + logInfo.BeginTime);
            strInfo.AppendLine("请求方法: " + logInfo.Method);
            strInfo.AppendLine("请求地址: " + logInfo.Url);
            strInfo.AppendLine("控制器方法: " + logInfo.ControllerName + "/" + logInfo.ActionName);
            strInfo.AppendLine("操作人: " + logInfo.Token);
            strInfo.AppendLine("耗费时间: " + logInfo.CostTime);
            strInfo.AppendLine("IP地址: " + logInfo.Ip);
            strInfo.AppendLine("请求内容: " + logInfo.RequestParams);
            strInfo.AppendLine("响应内容: " + logInfo.ResponseParams);
            strInfo.AppendLine("-----------------------------------------------------------------------------------------------------------------------------");
            return strInfo.ToString();
        }
    }
}

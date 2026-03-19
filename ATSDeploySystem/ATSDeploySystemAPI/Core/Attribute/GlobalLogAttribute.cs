using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ATSDeploySystemAPI.Core.Attribute
{
    public class GlobalLogAttribute : ActionFilterAttribute
    {
        private ILogger<GlobalLogAttribute> _logger;
        //注入一个日志服务
        public GlobalLogAttribute(ILogger<GlobalLogAttribute> logger)
        {
            _logger = logger;
        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            try
            {
                var requestParams = filterContext.HttpContext.Items["_GlobalApiLog_RequestParams"] as string ?? "";

                string responseStr = GetResultAsString(filterContext.Result);

                // 如果你也需要 HTTP 狀態碼等，可從 filterContext.HttpContext.Response 取得
                var statusCode = filterContext.HttpContext.Response?.StatusCode ?? 200;
                //var title = $"{filterContext.ActionDescriptor.ControllerDescriptor.ControllerName}/{filterContext.ActionDescriptor.ActionName} [{statusCode}]";

                // 儲存或處理 log（可覆寫 SaveLog）
                //SaveLog(title, requestParams, responseStr);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GlobalApiLog OnResultExecuted Error: " + ex);
            }

            base.OnResultExecuted(filterContext);

        }

        // 將常見的 ActionResult 轉成可序列化字串
        private string GetResultAsString(ActionResult result)
        {
            if (result == null) return null;

            // ContentResult（文字或 JSON）
            if (result is ContentResult contentResult)
            {
                // ContentType 可能為 application/json 或 null
                return contentResult.Content;
            }

            // JsonResult（MVC5 有 Data 屬性）
            if (result is JsonResult jsonResult)
            {
                try
                {
                    return JsonConvert.SerializeObject(jsonResult.Data);
                }
                catch
                {
                    return jsonResult.Data?.ToString();
                }
            }

            // Redirect 類型：紀錄導向位置
            if (result is RedirectResult redirect)
            {
                return JsonConvert.SerializeObject(new { RedirectUrl = redirect.Url });
            }
            if (result is RedirectToRouteResult redirectRoute)
            {
                return JsonConvert.SerializeObject(new { RouteValues = redirectRoute.RouteValues });
            }

            // ViewResult：通常不適合序列化完整 ViewModel（可能很大），僅取 Model 的序列化
            if (result is ViewResult view)
            {
                try
                {
                    return JsonConvert.SerializeObject(view.Model);
                }
                catch
                {
                    return view.Model?.ToString();
                }
            }

            // FileResult、StreamResult 等二進位資料不建議序列化
            if (result is FileResult)
            {
                return "[FileResult: binary data skipped]";
            }

            // 其他自訂 ActionResult：嘗試序列化其型別為標記
            try
            {
                return JsonConvert.SerializeObject(result);
            }
            catch
            {
                return result.ToString();
            }
        }
    }
}
using System.Text;
using System.Text.RegularExpressions;

namespace LTWEB_QuaMonHai_CuoiKy.Middlewares
{
    /// <summary>
    /// Middleware phát hiện và ngăn chặn tấn công XSS trên QueryString và Request Body (Chương 5 - Prevent XSS).
    /// </summary>
    public class AntiXssMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly Regex XssRegex = new(
            @"<\s*script.*?>|<\s*/\s*script\s*>|javascript\s*:|on(error|load|click|mouseover|focus)\s*=|<\s*(iframe|object|embed|svg)\b|eval\s*\(",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public AntiXssMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // 1. Kiểm tra QueryString
            if (context.Request.QueryString.HasValue)
            {
                foreach (var query in context.Request.Query)
                {
                    if (ContainsXss(query.Value.ToString()))
                    {
                        await RejectXssAsync(context);
                        return;
                    }
                }
            }

            // 2. Kiểm tra Body với POST / PUT / PATCH
            if (HttpMethods.IsPost(context.Request.Method) ||
                HttpMethods.IsPut(context.Request.Method) ||
                HttpMethods.IsPatch(context.Request.Method))
            {
                if (context.Request.HasFormContentType)
                {
                    // Đọc riêng các trường text của Form để không đọc nhầm dữ liệu binary của file upload
                    var form = await context.Request.ReadFormAsync();
                    foreach (var field in form)
                    {
                        if (ContainsXss(field.Value.ToString()))
                        {
                            await RejectXssAsync(context);
                            return;
                        }
                    }
                }
                else
                {
                    context.Request.EnableBuffering();
                    using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
                    {
                        var body = await reader.ReadToEndAsync();
                        context.Request.Body.Position = 0;

                        if (ContainsXss(body))
                        {
                            await RejectXssAsync(context);
                            return;
                        }
                    }
                }
            }

            await _next(context);
        }

        private static bool ContainsXss(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            return XssRegex.IsMatch(input);
        }

        private static async Task RejectXssAsync(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Bad Request: Potential XSS attack detected.");
        }
    }
}

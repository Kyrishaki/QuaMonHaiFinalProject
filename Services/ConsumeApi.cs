using LTWEB_QuaMonHai_CuoiKy.ViewModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;

namespace LTWEB_QuaMonHai_CuoiKy.Services
{
    public class ConsumeApi : IConsumeApi
    {
        private readonly HttpClient _httpClient;
        private readonly Uri _baseAddress;

        public ConsumeApi(IAppSettings appSettings, IHttpClientFactory clientFactory)
        {
            var apiSettings = appSettings.GetApiSettings();
            _baseAddress = new Uri(apiSettings.UrlApi);
            _httpClient = clientFactory.CreateClient("ApiClient");
        }

        public Task<ResponseData> GetAsync(string endpoint, Dictionary<string, dynamic>? dictPars = null, string accessToken = "")
        {
            return SendRequestAsync(HttpMethod.Get, endpoint, dictPars, null, accessToken);
        }

        public Task<ResponseData> PostAsync(string endpoint, object? bodyData = null, string accessToken = "")
        {
            HttpContent? content = bodyData != null
                ? new StringContent(JsonConvert.SerializeObject(bodyData), Encoding.UTF8, "application/json")
                : null;
            return SendRequestAsync(HttpMethod.Post, endpoint, null, content, accessToken);
        }

        public Task<ResponseData> PostFormAsync(string endpoint, MultipartFormDataContent formContent, string accessToken = "")
        {
            return SendRequestAsync(HttpMethod.Post, endpoint, null, formContent, accessToken);
        }

        public Task<ResponseData> PutAsync(string endpoint, object? bodyData = null, string accessToken = "")
        {
            HttpContent? content = bodyData != null
                ? new StringContent(JsonConvert.SerializeObject(bodyData), Encoding.UTF8, "application/json")
                : null;
            return SendRequestAsync(HttpMethod.Put, endpoint, null, content, accessToken);
        }

        public Task<ResponseData> PutFormAsync(string endpoint, MultipartFormDataContent formContent, string accessToken = "")
        {
            return SendRequestAsync(HttpMethod.Put, endpoint, null, formContent, accessToken);
        }

        public Task<ResponseData> DeleteAsync(string endpoint, Dictionary<string, dynamic>? dictPars = null, string accessToken = "")
        {
            return SendRequestAsync(HttpMethod.Delete, endpoint, dictPars, null, accessToken);
        }

        private async Task<ResponseData> SendRequestAsync(
            HttpMethod method,
            string endpoint,
            Dictionary<string, dynamic>? dictPars,
            HttpContent? content,
            string accessToken)
        {
            var uriApi = BuildRequestUri(endpoint, dictPars);

            using var request = new HttpRequestMessage(method, uriApi);
            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            if (content != null)
            {
                request.Content = content;
            }

            try
            {
                using var response = await _httpClient.SendAsync(request);
                var statusCode = Convert.ToInt32(response.StatusCode);
                var isSuccess = response.IsSuccessStatusCode;
                var rawContent = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(rawContent))
                {
                    return new ResponseData(
                        isSuccess,
                        isSuccess ? "Request successful" : GetDefaultStatusMessage(statusCode, response.ReasonPhrase),
                        null,
                        isSuccess ? string.Empty : (response.ReasonPhrase ?? string.Empty),
                        statusCode);
                }

                ResponseData? parsed = null;
                bool hasSuccessProperty = false;
                string? problemDetailTitle = null;

                try
                {
                    var jToken = JToken.Parse(rawContent);
                    if (jToken is JObject jObj)
                    {
                        hasSuccessProperty = jObj.Properties().Any(p =>
                            string.Equals(p.Name, "success", StringComparison.OrdinalIgnoreCase));
                        problemDetailTitle = jObj["title"]?.ToString();
                    }

                    parsed = jToken.ToObject<ResponseData>();
                }
                catch (JsonException)
                {
                    // API trả về text thuần hoặc HTML lỗi thay vì JSON ResponseData
                    return new ResponseData(
                        isSuccess,
                        isSuccess ? rawContent : GetDefaultStatusMessage(statusCode, rawContent),
                        null,
                        isSuccess ? string.Empty : rawContent,
                        statusCode);
                }

                var res = parsed ?? new ResponseData();
                res.StatusCode = statusCode;

                if (!isSuccess)
                {
                    res.Success = false;
                    if (string.IsNullOrWhiteSpace(res.Message))
                    {
                        res.Message = !string.IsNullOrWhiteSpace(problemDetailTitle)
                            ? problemDetailTitle
                            : GetDefaultStatusMessage(statusCode, response.ReasonPhrase);
                    }
                }
                else if (!hasSuccessProperty)
                {
                    // API trả 2xx nhưng không bọc trường "success"
                    res.Success = true;
                }

                return res;
            }
            catch (TaskCanceledException ex)
            {
                return new ResponseData(false, "Hết thời gian chờ kết nối tới API.", null, ex.Message, 408);
            }
            catch (Exception ex)
            {
                return new ResponseData(false, "Lỗi kết nối tới API: " + ex.Message, null, ex.ToString(), 503);
            }
        }

        private string BuildRequestUri(string endpoint, Dictionary<string, dynamic>? dictPars)
        {
            var normalizedEndpoint = endpoint.TrimStart('/');
            var uriBuilder = new StringBuilder(_baseAddress.ToString());
            uriBuilder.Append(normalizedEndpoint);

            if (dictPars != null && dictPars.Any())
            {
                bool hasQuery = normalizedEndpoint.Contains('?');
                foreach (var item in dictPars)
                {
                    if (item.Value != null)
                    {
                        uriBuilder.Append(hasQuery ? '&' : '?');
                        uriBuilder.Append(Uri.EscapeDataString(item.Key));
                        uriBuilder.Append('=');
                        uriBuilder.Append(Uri.EscapeDataString(item.Value.ToString() ?? string.Empty));
                        hasQuery = true;
                    }
                }
            }

            return uriBuilder.ToString();
        }

        private static string GetDefaultStatusMessage(int statusCode, string? fallback)
        {
            return statusCode switch
            {
                400 => "Dữ liệu gửi lên không hợp lệ (400 Bad Request).",
                401 => "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại (401 Unauthorized).",
                403 => "Bạn không có quyền thực hiện thao tác này (403 Forbidden).",
                404 => "Không tìm thấy dữ liệu yêu cầu (404 Not Found).",
                405 => "Phương thức HTTP không được hỗ trợ (405 Method Not Allowed).",
                429 => "Bạn thao tác quá nhanh, vui lòng thử lại sau (429 Too Many Requests).",
                >= 500 => "Lỗi hệ thống máy chủ API (500 Internal Server Error).",
                _ => string.IsNullOrWhiteSpace(fallback) ? $"Yêu cầu thất bại (HTTP {statusCode})." : fallback
            };
        }
    }
}

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LTWEB_QuaMonHai_CuoiKy.ViewModels
{
    /// <summary>
    /// Chuẩn ResponseData theo Chương 6 (Simple ResponseData) có bổ sung StatusCode và helper chuyển kiểu an toàn.
    /// </summary>
    public class ResponseData
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public dynamic? Data { get; set; }
        public long Time { get; set; }
        public string Error { get; set; } = string.Empty;

        [JsonIgnore]
        public int StatusCode { get; set; }

        public ResponseData()
        {
            Success = false;
            Message = string.Empty;
            Time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Data = null;
            Error = string.Empty;
        }

        public ResponseData(bool success, string message, dynamic? data = null, string error = "", int statusCode = 200)
        {
            Success = success;
            Message = message;
            Data = data;
            Time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Error = error;
            StatusCode = statusCode;
        }

        public T? GetData<T>()
        {
            if (Data == null) return default;

            if (Data is T typedValue)
            {
                return typedValue;
            }

            if (Data is JToken token)
            {
                return token.ToObject<T>();
            }

            return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(Data));
        }
    }
}

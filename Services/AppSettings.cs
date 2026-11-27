using LTWEB_QuaMonHai_CuoiKy.Helpers;
using LTWEB_QuaMonHai_CuoiKy.Models;

namespace LTWEB_QuaMonHai_CuoiKy.Services
{
    public class AppSettings : IAppSettings
    {
        private readonly IConfiguration _configuration;

        public AppSettings(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetValueSetting(string key)
        {
            return _configuration[key] ?? string.Empty;
        }

        public string GetDecryptedSetting(string key)
        {
            var rawValue = _configuration[key];
            var secretKey = _configuration["EncryptionSettings:SecretKey"] ?? string.Empty;
            return AesEncryptionHelper.DecryptIfEncrypted(rawValue, secretKey);
        }

        public ApiSettings GetApiSettings(string sectionKey = "ApiSettings")
        {
            var settings = new ApiSettings();
            _configuration.GetSection(sectionKey).Bind(settings);

            var secretKey = _configuration["EncryptionSettings:SecretKey"] ?? string.Empty;
            var resolvedUrl = AesEncryptionHelper.DecryptIfEncrypted(settings.UrlApi, secretKey);
            if (!string.IsNullOrWhiteSpace(resolvedUrl))
            {
                settings.UrlApi = resolvedUrl.EndsWith("/") ? resolvedUrl : resolvedUrl + "/";
            }

            if (settings.TimeoutSeconds <= 0)
            {
                settings.TimeoutSeconds = 30;
            }

            return settings;
        }
    }
}

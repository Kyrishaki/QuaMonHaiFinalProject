using LTWEB_QuaMonHai_CuoiKy.Models;

namespace LTWEB_QuaMonHai_CuoiKy.Services
{
    /// <summary>
    /// Quản lý cấu hình ứng dụng theo mô hình Singleton DI (Chương 4 - Advanced DI).
    /// </summary>
    public interface IAppSettings
    {
        string GetValueSetting(string key);
        string GetDecryptedSetting(string key);
        ApiSettings GetApiSettings(string sectionKey = "ApiSettings");
    }
}

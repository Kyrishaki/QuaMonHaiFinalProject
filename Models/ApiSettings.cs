namespace LTWEB_QuaMonHai_CuoiKy.Models
{
    public class ApiSettings
    {
        public string UrlApi { get; set; } = "https://localhost:7224/api/";
        public int TimeoutSeconds { get; set; } = 30;
    }
}

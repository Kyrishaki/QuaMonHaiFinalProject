# LTWEB_QuaMonHai_CuoiKy (MVC Frontend Consumer)

Ứng dụng ASP.NET Core MVC (.NET 8) đóng vai trò Frontend tiêu thụ RESTful Web API (`https://localhost:7224/api/`), đã được chuẩn hóa theo nội dung môn **ASP.NET Core Web API** (Chương 4–6).

## Cấu trúc chuẩn hóa theo giáo trình

- **Chương 4 — Advanced Dependency Injection & AppSettings:**
  - `Extensions/ServiceExtensions.cs`: Gom toàn bộ cấu hình DI, HttpClientFactory, Cookie Auth, Session, Antiforgery và CookiePolicy vào `ConfigureCustomServices(...)`.
  - `Services/IAppSettings.cs`, `Services/AppSettings.cs`, `Models/ApiSettings.cs`: Quản lý cấu hình dạng Singleton DI.
- **Chương 5 — API Security Basic:**
  - `Helpers/AesEncryptionHelper.cs`: Mã hóa / giải mã AES cho giá trị nhạy cảm trong `appsettings.json` (hỗ trợ tự giải mã giá trị có tiền tố `ENC:`).
  - `Middlewares/AntiXssMiddleware.cs`: Kiểm tra và chặn tấn công XSS trên QueryString, Form fields và JSON/text body (trả về `400 Bad Request`).
  - **Prevent CSRF:** Bật toàn cục `AutoValidateAntiforgeryTokenAttribute`, `AddAntiforgery` với header `X-CSRF-TOKEN`, `CookiePolicyOptions` (`SameSiteMode.Strict`, `HttpOnly`), và chuyển toàn bộ hành động thay đổi dữ liệu (`AddToCart`, `UpdateQuantity`, `Delete`, `DangXuat`) sang HTTP `POST`.
  - **Input Validation & DTO/ViewModel:** Tách `ProfileVM` thay cho việc bind thẳng entity `KhachHang` (không lộ `MatKhau`, `RandomKey`, `HieuLuc` ra HTML), đầy đủ DataAnnotations trên `LoginVM`, `RegisterVM`, `CheckoutVM`, `ProfileVM`, `HangHoa`.
- **Chương 6 — Response Data & Consume APIs:**
  - `ViewModels/ResponseData.cs`: Giữ chuẩn `Success`, `Message`, `Data`, `Time`, `Error`, bổ sung `StatusCode` và helper `GetData<T>()`.
  - `Services/IConsumeApi.cs`, `Services/ConsumeApi.cs`: Gọi API qua `IHttpClientFactory`, gắn `Bearer` token theo từng request, kiểm tra chặt `response.IsSuccessStatusCode` và `response.StatusCode` (tự xử lý 401/403/404/400/500).

## Hướng dẫn chạy dự án

1. Chạy trước project **Backend Web API** ở địa chỉ `https://localhost:7224/api/` (hoặc cập nhật lại `ApiSettings:UrlApi` trong `appsettings.json`).
2. Mở `LTWEB_QuaMonHai_CuoiKy.sln` bằng Visual Studio 2022+ (hoặc chạy `dotnet run` nếu đã cài .NET 8 SDK).
3. Truy cập `https://localhost:7080` hoặc `http://localhost:5176`.

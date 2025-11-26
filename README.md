# WebLEGO Backend – ASP.NET Core Web API

API quản lý toàn bộ nghiệp vụ cửa hàng LEGO BoBrick: sản phẩm, giỏ hàng, đơn hàng, thanh toán MoMo, người dùng, webhook cho chatbot LangGraph.

![.NET](https://img.shields.io/badge/.NET%208-512BD4?logo=dotnet)

## ⚙️ Tech Stack
- **Framework:** ASP.NET Core 8 Web API
- **Language:** C#
- **ORM:** Entity Framework Core (SQL Server)
- **Auth:** JWT Bearer + BCrypt password hashing
- **Docs:** Swagger / OpenAPI
- **Integration:** MoMo Payment Gateway, FastAPI Chatbot (LangGraph), React frontend (Vite)

## 🚀 Quick Start

### 1. Yêu cầu
- .NET SDK 8.0+
- SQL Server (local hoặc Azure SQL)

### 2. Cấu hình appsettings
Sao chép `appsettings.json` → `appsettings.Development.json` (nếu cần) và cập nhật:

```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TimPC;Database=webLEGO;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyThatIsLongEnoughAndComplex",
    "Issuer": "weblego-api",
    "Audience": "weblego-client",
    "ExpirationInMinutes": 60
  },
  "MomoApi": {
    "ApiUrl": "https://test-payment.momo.vn/gw_payment/transactionProcessor",
    "SecretKey": "...",
    "AccessKey": "...",
    "ReturnUrl": "https://localhost:7191/api/payment/momo/return",
    "NotifyUrl": "https://localhost:7191/api/payment/momo/notify",
    "FrontendRedirectUrl": "http://localhost:5173/payment/momo/result"
  },
  "ChatbotApi": {
    "BaseUrl": "http://localhost:8000",
    "ApiKey": "Bearer lego-chatbot-2024"
  }
}
```

### 3. Database
```bash
# Tùy chọn A: dùng database đã seed sẵn (webLEGO)
# Tùy chọn B: chạy script từ ../weblego_sqlquery/*.sql để tạo schema & dữ liệu mẫu
```

### 4. Restore & chạy
```powershell
dotnet restore
dotnet run --urls "https://localhost:7191"
# Swagger: https://localhost:7191/swagger
```

### 5. Chạy bằng Docker
(Tùy chọn, khi bạn container hoá API)

```powershell
docker build -t weblego-backend .
docker run -p 7191:8080 --env-file .env.docker weblego-backend
```

## 📁 Project Structure (rút gọn)

```
weblego_backend_aspdotnet/
├── Controllers/              # Auth, Users, Products, Cart, Orders, Admin*, Payment, Chatbot
├── Services/
│   ├── Interfaces/           # DI contracts (IAuthService, IOrderService, ...)
│   └── Implementations/      # Business logic, EF queries
├── Data/
│   └── WebLegoContext.cs     # EF Core DbContext + entity mappings
├── Models/
│   ├── Auth/ DTOs            # Login/Register/Profile
│   ├── Admin/ DTOs           # CRUD quản trị
│   └── Entities/             # POCO map sang database
├── Authentication/           # JwtHelper, PasswordHelper (BCrypt)
├── Configurations/           # JwtSettings, ProductImageOptions, MomoApiOptions
├── Program.cs                # CORS, DI, JWT, HttpClients, Swagger
└── appsettings*.json         # Connection strings & external services
```

## ✨ Tính năng chính
1. **Quản lý người dùng & auth** – Đăng ký, đăng nhập, hồ sơ, phân quyền admin/customer, JWT Bearer.
2. **Catalogue** – CRUD sản phẩm, chủ đề, hình ảnh, số lượng tồn (AdminProductsController).
3. **Giỏ hàng & Wishlist** – API đồng bộ với frontend, cập nhật realtime.
4. **Đơn hàng & Thanh toán** – Checkout, lịch sử order, kiểm soát trạng thái, tích hợp MoMo (PaymentController).
5. **Webhook Chatbot** – Endpoint `/api/chatbot/...` + service `ChatbotService` để gửi sự kiện CRUD sang FastAPI cho auto-index.
6. **Tracking vị trí** – API địa lý (province/ward) phục vụ form giao hàng.
7. **Swagger Docs** – Tự động bật ở chế độ Development.

## 🔐 Authentication Flow
- Người dùng gửi `POST /api/auth/login` → server kiểm tra với BCrypt, tạo JWT (`JwtHelper`).
- JWT lưu ở frontend (localStorage). Mọi request cần auth phải gửi header `Authorization: Bearer <token>`.
- `Program.cs` cấu hình `AddAuthentication().AddJwtBearer(...)` với issuer/audience/secret từ `JwtSettings`.

## 🌐 CORS & tích hợp dịch vụ
- CORS policy `AllowMyOrigin` cho phép `http://localhost:5173` (frontend) và `http://localhost:8000` (chatbot).
- **Frontend React** (port 5173) gọi trực tiếp `https://localhost:7191/api/...` (được dùng trong `src/services/api.js`).
- **FastAPI Chatbot** (port 8000) gọi webhook `/api/chatbot/...` để refresh vector store (LangGraph) và dùng API ASP.NET làm data source khi auto-seed.
- **MoMo Payment** trả kết quả về cả backend (`/api/payment/momo/return|notify`) và frontend (`/payment/momo/result`).

## 📡 API Highlight
| Controller | Route base | Ghi chú |
|------------|------------|---------|
| `AuthController` | `/api/auth` | login, register, profile (GET/PUT) |
| `UsersController` | `/api/users` | CRUD user, admin-only |
| `ProductsController` + `AdminProductsController` | `/api/products`, `/api/admin/products` | Public list/detail & admin CRUD |
| `CartController` | `/api/cart` | Get/update cart items |
| `WishlistController` | `/api/wishlist` | Thêm/xóa sản phẩm yêu thích |
| `OrderController` / `AdminOrdersController` | `/api/orders`, `/api/admin/orders` | Checkout & quản trị đơn |
| `PaymentController` | `/api/payment/momo/*` | Create payment, return/notify hooks |
| `ChatbotController` | `/api/chatbot/*` | Webhook để thông báo FastAPI seed lại dữ liệu |

Chi tiết payload xem trong thư mục `Models/**/Dto` hoặc trực tiếp qua Swagger UI.

## 🧪 Testing nhanh bằng HTTP file
Sử dụng `weblego_backend_aspdotnet.http` hoặc công cụ như Thunder Client/Postman:

```http
POST https://localhost:7191/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "P@ssw0rd"
}
```

## 🛠️ Tips vận hành
- Khi đổi connection string hoặc secret, restart API để Singleton `JwtSettings` cập nhật.
- Nếu triển khai production, bật `options.RequireHttpsMetadata = true` và không commit secret thật.
- Thư mục ảnh sản phẩm mặc định: `../weblego_frontend_vitereact/public/product_images`. Giữ cấu trúc này để frontend đọc được tĩnh.
- Đảm bảo FastAPI microservice chạy trước khi gọi các webhook chatbot thủ công.

---
Nếu cần bổ sung hướng dẫn Docker Compose, CI/CD hay seed script tự động, cứ ping mình nhé!

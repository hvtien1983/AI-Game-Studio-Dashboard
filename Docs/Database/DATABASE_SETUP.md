# CÀI ĐẶT DATABASE — AI GAME STUDIO

> Cập nhật: 2026-12-02.

## 1. Yêu cầu SQL Server

- SQL Server (Development: `.\SQLEXPRESS`).
- Database Development: `AI_GameStudio_Dev`.
- SQL Server Authentication với login `AI_GameStudio_User` (role `db_owner` chỉ trên `AI_GameStudio_Dev`).
- SSMS (tùy chọn) để quản lý.

> Không dùng database của dự án khác (ví dụ BRAVO). Không DROP/reset database.

## 2. Connection string

- Key chính: `ConnectionStrings:DefaultConnection` (khớp User Secrets hiện có).
- Key thay thế (theo đặc tả): `ConnectionStrings:StudioDatabase`.
- Code đọc qua `ConnectionStringResolver` theo thứ tự ưu tiên trên.

### Định dạng (placeholder — KHÔNG commit mật khẩu thật)

```json
"ConnectionStrings": {
  "StudioDatabase": ""
}
```

Trong `appsettings.json` chỉ để placeholder rỗng. Giá trị thật nằm ở User Secrets / Environment Variables.

## 3. User Secrets (Development)

Studio.Web đã có `UserSecretsId`. Xem/gán secret:

```powershell
# Xem danh sách key (không in giá trị)
dotnet user-secrets --project src/Studio.Web/Studio.Web.csproj list

# Gán connection string (thay <...> bằng giá trị thật, KHÔNG chia sẻ)
dotnet user-secrets --project src/Studio.Web/Studio.Web.csproj set "ConnectionStrings:DefaultConnection" "<connection-string>"
```

User Secrets được lưu ngoài repo (ví dụ `%APPDATA%\Microsoft\UserSecrets\<id>\secrets.json`) và đã được `.gitignore` loại trừ gián tiếp (nằm ngoài thư mục dự án).

## 4. Environment Variables (Production)

Đặt biến môi trường (không đưa vào source/Git):

```powershell
# Windows (Production)
setx ConnectionStrings__DefaultConnection "<connection-string>"
```

Lưu ý dùng dấu `__` thay cho `:` khi map vào cấu hình.

## 5. Ví dụ cấu hình an toàn

- `appsettings.json`: placeholder rỗng.
- `appsettings.Development.json`: không chứa secret thật.
- `appsettings.Production.json`: không chứa credential.
- Connection string thật: User Secrets (Dev) / Environment Variables (Prod).

## 6. Kiểm tra kết nối

- Health endpoint: `GET /health` → `Healthy` nếu kết nối được.
- Hoặc dùng SSMS kết nối `.\SQLEXPRESS` tới `AI_GameStudio_Dev`.

## 7. Thông tin môi trường Development đã xác nhận

| Hạng mục | Giá trị |
|---|---|
| Instance | `.\SQLEXPRESS` |
| Database | `AI_GameStudio_Dev` |
| Auth | SQL Server Authentication |
| Login | `AI_GameStudio_User` (db_owner) |
| Secret key | `ConnectionStrings:DefaultConnection` |
| Kết nối | Đã kiểm chứng thành công |
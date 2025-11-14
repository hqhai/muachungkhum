# Quick Start Guide - Mua Chung Khum

Hướng dẫn nhanh để chạy ứng dụng trên máy local.

## Bước 1: Cài đặt Prerequisites

### Windows
1. **.NET 8 SDK**: https://dotnet.microsoft.com/download
2. **Node.js 18+**: https://nodejs.org/
3. **Docker Desktop**: https://www.docker.com/products/docker-desktop/

### Kiểm tra cài đặt

```bash
dotnet --version  # Should be 8.0.x
node --version    # Should be 18.x or higher
docker --version  # Should be installed
```

## Bước 2: Khởi động Database

```bash
# Từ thư mục gốc muachungkhum/
docker-compose up -d

# Kiểm tra
docker ps
```

Kết nối PostgreSQL:
- Host: localhost
- Port: 5432
- Database: muachungkhum
- User: postgres
- Password: postgres123

## Bước 3: Setup & Run Backend

```bash
cd backend/MuaChungKhum.API

# Restore dependencies
dotnet restore

# Run database migrations
dotnet ef database update --project ../MuaChungKhum.Data

# Run API
dotnet run
```

API chạy tại: **http://localhost:5000**
Swagger UI: **http://localhost:5000/swagger**

### Test API

Mở trình duyệt: http://localhost:5000

Bạn sẽ thấy:
```json
{
  "status": "Running",
  "message": "Mua Chung Khum API",
  "version": "1.0.0"
}
```

## Bước 4: Setup & Run Frontend

```bash
# Từ terminal mới
cd web

# Install dependencies
npm install

# Copy env file
copy .env.example .env.local    # Windows
# cp .env.example .env.local    # Mac/Linux

# Run dev server
npm run dev
```

Web app chạy tại: **http://localhost:3000**

## Bước 5: Test ứng dụng

1. Mở trình duyệt: http://localhost:3000
2. Click "Đăng ký ngay"
3. Điền thông tin:
   - Tên: Test User
   - Email: test@example.com
   - Password: 123456
4. Đăng ký → Đăng nhập
5. Tạo nhóm mới
6. Tạo phiên mua chung

## Troubleshooting

### Lỗi: "Cannot connect to database"

```bash
# Kiểm tra Docker đang chạy
docker ps

# Restart Docker containers
docker-compose down
docker-compose up -d
```

### Lỗi: "Port 5000 is already in use"

```bash
# Đổi port trong appsettings.json
"Kestrel": {
  "Endpoints": {
    "Http": {
      "Url": "http://localhost:5001"  # Đổi sang port khác
    }
  }
}

# Cập nhật frontend .env.local
VITE_API_URL=http://localhost:5001/api
```

### Lỗi: "npm install failed"

```bash
# Clear cache
npm cache clean --force

# Delete node_modules
rm -rf node_modules
npm install
```

### Lỗi: Entity Framework không tìm thấy

```bash
# Install EF Core tools globally
dotnet tool install --global dotnet-ef

# Hoặc update
dotnet tool update --global dotnet-ef
```

## Development Tips

### Backend Hot Reload

```bash
cd backend/MuaChungKhum.API
dotnet watch run
```

### Frontend Hot Reload

Frontend đã có hot reload mặc định với Vite.

### View Database

Mở PgAdmin: http://localhost:5050
- Email: admin@muachungkhum.com
- Password: admin123

Add server:
- Host: postgres
- Port: 5432
- Database: muachungkhum
- User: postgres
- Password: postgres123

### API Testing với Swagger

Mở: http://localhost:5000/swagger

1. Test register endpoint
2. Test login endpoint
3. Copy JWT token
4. Click "Authorize" button ở trên
5. Paste: `Bearer {your-token}`
6. Test các endpoints khác

## Next Steps

1. Đọc [README.md](./README.md) để hiểu chi tiết về project
2. Xem [backend/README.md](./backend/README.md) cho backend docs
3. Xem [web/README.md](./web/README.md) cho frontend docs
4. Check roadmap trong README để biết features tiếp theo

## Need Help?

- Check issues: [GitHub Issues](https://github.com/yourusername/muachungkhum/issues)
- Read docs: [Documentation](./docs/)
- Contact: your-email@example.com

Happy coding! 🚀

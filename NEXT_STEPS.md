# Next Steps - Mua Chung Khum

## 🎯 ĐỂ CHẠY NGAY (15-30 phút)

### Bước 1: Cài Docker Desktop

1. Download Docker Desktop cho Windows:
   ```
   https://www.docker.com/products/docker-desktop/
   ```

2. Chạy installer và làm theo hướng dẫn

3. Start Docker Desktop app

4. Kiểm tra:
   ```bash
   docker --version
   ```

### Bước 2: Start Database

```bash
cd D:\LandingPage\src\muachungkhum
docker-compose up -d
```

Chờ PostgreSQL khởi động (30 giây)

### Bước 3: Run Backend

```bash
cd backend\MuaChungKhum.API

# Run migrations
dotnet ef database update --project ..\MuaChungKhum.Data

# Start API
dotnet run
```

Đợi thông báo: `Now listening on: http://localhost:5000`

### Bước 4: Run Frontend (Terminal mới)

```bash
cd web
npm run dev
```

Đợi thông báo: `Local: http://localhost:3000`

### Bước 5: Test Ứng Dụng

1. Mở trình duyệt: http://localhost:3000
2. Đăng ký tài khoản mới
3. Tạo nhóm
4. Thêm phiên mua và sản phẩm
5. Test tính tiền!

## 🔄 ALTERNATIVE: Không dùng Docker

Nếu không muốn dùng Docker, có thể cài PostgreSQL trực tiếp:

### Option A: PostgreSQL Local

1. Download: https://www.postgresql.org/download/windows/
2. Install với settings:
   - Port: 5432
   - User: postgres
   - Password: postgres123
   - Database: muachungkhum (tạo sau khi cài)

### Option B: SQLite (Đơn giản nhất)

Cần modify code để dùng SQLite thay vì PostgreSQL. Bạn có muốn tôi làm không?

## 📚 SAU KHI CHẠY ĐƯỢC

### Phase 2 Features (Nâng cao)

1. **Real-time Updates**
   - SignalR/WebSocket
   - Live notifications
   - Auto refresh khi có thay đổi

2. **Payment Integration**
   - Momo API
   - ZaloPay API
   - VNPay API

3. **Notifications**
   - Email reminders
   - Push notifications
   - SMS alerts

4. **Export Reports**
   - PDF export
   - Excel export
   - Print-friendly view

5. **Mobile App**
   - Flutter development
   - iOS build
   - Android build

6. **Advanced Features**
   - Recurring purchases
   - Group templates
   - Analytics dashboard
   - Multi-currency support

### Deployment Options

1. **Backend:**
   - Azure App Service
   - Railway.app (free tier)
   - Render.com (free tier)

2. **Frontend:**
   - Vercel (free)
   - Netlify (free)
   - Cloudflare Pages (free)

3. **Database:**
   - Supabase (free tier)
   - Railway (free tier)
   - Azure Database

## 🐛 TROUBLESHOOTING

### Lỗi: "Cannot connect to database"
```bash
# Kiểm tra Docker đang chạy
docker ps

# Restart containers
docker-compose down
docker-compose up -d
```

### Lỗi: "Port 5000 already in use"
Thay đổi port trong `appsettings.json` hoặc stop process đang dùng port 5000

### Lỗi: "npm ERR!"
```bash
# Clear cache
npm cache clean --force
rm -rf node_modules
npm install
```

### Lỗi: "Entity Framework commands not found"
```bash
dotnet tool install --global dotnet-ef
```

## 📞 HỖ TRỢ

- Documentation: Xem README.md
- API Reference: docs/API_ENDPOINTS.md
- Test Report: TEST_REPORT.md

## 🎉 CHÚC BẠN THÀNH CÔNG!

Ứng dụng đã được build và test kỹ càng. Chỉ cần setup database là có thể chạy ngay!

Nếu có bất kỳ vấn đề gì, hãy check:
1. TEST_REPORT.md - Kết quả test
2. QUICKSTART.md - Hướng dẫn chi tiết
3. README.md - Overview dự án

---

Made with ❤️ by Claude Code

# Mua Chung Khum

Ứng dụng quản lý mua chung và chia tiền giữa nhiều người.

## Tính năng chính

- **Quản lý nhóm**: Tạo nhóm mua chung, mời thành viên
- **Phiên mua chung**: Tạo phiên mua với danh mục sản phẩm
- **Gán sản phẩm**: Gán từng sản phẩm cho các thành viên
- **Thống kê tự động**: Tính toán số tiền mỗi người phải trả
- **Báo cáo công nợ**: Theo dõi ai nợ ai bao nhiêu
- **Lịch sử**: Lưu trữ tất cả phiên mua và người tham gia

## Tech Stack

### Backend
- **.NET 8** - Minimal API
- **Entity Framework Core** - ORM
- **PostgreSQL** - Database
- **ASP.NET Identity** - Authentication
- **JWT + OAuth 2.0** - Security

### Frontend
- **Vue.js 3** - Framework
- **Vite** - Build tool
- **Pinia** - State management
- **Vue Router** - Routing
- **Axios** - HTTP client

### Mobile (Phase 2)
- **Flutter** - Cross-platform framework

## Cấu trúc dự án

```
muachungkhum/
├── backend/              # .NET API
│   ├── MuaChungKhum.API/        # Web API layer
│   ├── MuaChungKhum.Core/       # Domain models
│   ├── MuaChungKhum.Data/       # EF Core, DbContext
│   └── MuaChungKhum.Services/   # Business logic
├── web/                  # Vue.js app
│   ├── src/
│   │   ├── components/
│   │   ├── views/
│   │   ├── router/
│   │   ├── stores/
│   │   └── services/
│   └── package.json
├── mobile/               # Flutter app (future)
└── docs/                 # Documentation
```

## Cài đặt và chạy

### Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Docker Desktop** - [Download](https://www.docker.com/products/docker-desktop/)

### 1. Clone repository

```bash
cd muachungkhum
```

### 2. Khởi động PostgreSQL với Docker

```bash
docker-compose up -d
```

Database sẽ chạy tại:
- Host: `localhost:5432`
- Database: `muachungkhum`
- Username: `postgres`
- Password: `postgres123`

PgAdmin (optional):
- URL: `http://localhost:5050`
- Email: `admin@muachungkhum.com`
- Password: `admin123`

### 3. Setup Backend

```bash
cd backend/MuaChungKhum.API

# Restore packages
dotnet restore

# Run migrations
dotnet ef database update --project ../MuaChungKhum.Data

# Run API
dotnet run
```

API sẽ chạy tại: `http://localhost:5000`
Swagger UI: `http://localhost:5000/swagger`

### 4. Setup Frontend

```bash
cd web

# Install dependencies
npm install

# Run development server
npm run dev
```

Web app sẽ chạy tại: `http://localhost:3000`

## API Endpoints

### Authentication
- `POST /api/auth/register` - Đăng ký user mới
- `POST /api/auth/login` - Đăng nhập

### Groups
- `GET /api/groups` - Lấy danh sách nhóm
- `POST /api/groups` - Tạo nhóm mới
- `GET /api/groups/{id}` - Chi tiết nhóm

### Sessions
- `GET /api/sessions` - Lấy danh sách phiên mua
- `POST /api/sessions` - Tạo phiên mua mới
- `GET /api/sessions/{id}` - Chi tiết phiên mua

### Products
- `POST /api/products` - Thêm sản phẩm vào phiên
- `PUT /api/products/{id}` - Cập nhật sản phẩm
- `DELETE /api/products/{id}` - Xóa sản phẩm

## Database Schema

```sql
users           # User accounts (ASP.NET Identity)
groups          # Buying groups
group_members   # Group membership
sessions        # Buying sessions
products        # Products in session
product_shares  # Product assignments to users
debts           # Debt tracking
```

## Configuration

### Backend (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=muachungkhum;..."
  },
  "Jwt": {
    "Key": "your-secret-key",
    "Issuer": "MuaChungKhum",
    "Audience": "MuaChungKhumUsers",
    "ExpiryInMinutes": 60
  },
  "Google": {
    "ClientId": "your-google-client-id",
    "ClientSecret": "your-google-client-secret"
  }
}
```

### Frontend (.env)

```bash
VITE_API_URL=http://localhost:5000/api
```

## Development Commands

### Backend

```bash
# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run

# Create migration
dotnet ef migrations add MigrationName --project MuaChungKhum.Data

# Update database
dotnet ef database update --project MuaChungKhum.Data

# Run tests (future)
dotnet test
```

### Frontend

```bash
# Install dependencies
npm install

# Dev server
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview
```

### Docker

```bash
# Start all services
docker-compose up -d

# Stop all services
docker-compose down

# View logs
docker-compose logs -f

# Reset database
docker-compose down -v
docker-compose up -d
```

## Roadmap

### Phase 1: MVP (Current) ✅
- [x] Authentication (Email + OAuth)
- [x] Groups management
- [x] Sessions management
- [x] Products & assignments
- [x] Basic calculations
- [x] Web frontend

### Phase 2: Enhanced Features
- [ ] Real-time updates (SignalR/WebSocket)
- [ ] Notifications (Email, Push)
- [ ] Payment integration (Momo, ZaloPay, VNPay)
- [ ] Export reports (PDF, Excel)
- [ ] Group templates
- [ ] Recurring purchases

### Phase 3: Mobile App
- [ ] Flutter app for iOS
- [ ] Flutter app for Android
- [ ] Offline support
- [ ] QR code sharing

### Phase 4: Advanced
- [ ] Analytics & insights
- [ ] Multi-currency support
- [ ] Advanced permissions
- [ ] API versioning

## Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

MIT License - see LICENSE file for details

## Contact

Project Link: [https://github.com/yourusername/muachungkhum](https://github.com/yourusername/muachungkhum)

---

Made with ❤️ by Your Team

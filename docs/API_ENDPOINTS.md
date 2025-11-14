# API Endpoints Reference

Base URL: `http://localhost:5000/api`

## Authentication

### Register User
```http
POST /auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123",
  "displayName": "User Name"
}
```

### Login
```http
POST /auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}

Response:
{
  "token": "JWT_TOKEN",
  "user": {
    "id": "guid",
    "email": "user@example.com",
    "displayName": "User Name"
  }
}
```

## Groups

### Get All Groups
```http
GET /groups
Authorization: Bearer {token}
```

### Get Group by ID
```http
GET /groups/{groupId}
Authorization: Bearer {token}

Response includes:
- Group info
- Creator
- Members (with user details)
- Sessions
```

### Create Group
```http
POST /groups
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "My Group"
}
```

### Add Member to Group
```http
POST /groups/{groupId}/members
Authorization: Bearer {token}
Content-Type: application/json

{
  "email": "member@example.com"
}
```

### Remove Member from Group
```http
DELETE /groups/{groupId}/members/{memberId}
Authorization: Bearer {token}
```

## Sessions

### Get All Sessions
```http
GET /sessions
Authorization: Bearer {token}
```

### Get Session by ID
```http
GET /sessions/{sessionId}
Authorization: Bearer {token}

Response includes:
- Session info
- Group with members
- Buyer info
- Products with shares
- Debts
```

### Create Session
```http
POST /sessions
Authorization: Bearer {token}
Content-Type: application/json

{
  "groupId": "guid",
  "name": "Mua đồ ăn trưa"
}
```

### Calculate Debts
```http
POST /sessions/{sessionId}/calculate-debts
Authorization: Bearer {token}

Response:
{
  "sessionId": "guid",
  "totalAmount": 150000,
  "userTotals": {
    "userId1": 50000,
    "userId2": 100000
  },
  "debts": [...]
}
```

## Products

### Create Product
```http
POST /products
Authorization: Bearer {token}
Content-Type: application/json

{
  "sessionId": "guid",
  "name": "Cơm gà",
  "price": 30000,
  "quantity": 2
}
```

### Update Product
```http
PUT /products/{productId}
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Cơm gà",
  "price": 35000,
  "quantity": 2
}
```

### Delete Product
```http
DELETE /products/{productId}
Authorization: Bearer {token}
```

### Add Product Share (Assign to User)
```http
POST /products/{productId}/shares
Authorization: Bearer {token}
Content-Type: application/json

{
  "userId": "guid",
  "shareAmount": 30000
}
```

### Remove Product Share
```http
DELETE /products/{productId}/shares/{shareId}
Authorization: Bearer {token}
```

## Debts

### Get User Debts
```http
GET /users/{userId}/debts
Authorization: Bearer {token}

Response:
{
  "totalOwes": 150000,
  "totalOwed": 200000,
  "owesDebts": [...],
  "owedDebts": [...]
}
```

### Mark Debt as Paid
```http
PUT /debts/{debtId}/mark-paid
Authorization: Bearer {token}

Response:
{
  "id": "guid",
  "isPaid": true,
  "paidAt": "2025-11-13T..."
}
```

## Response Codes

- `200 OK` - Success
- `201 Created` - Resource created
- `204 No Content` - Success with no content
- `400 Bad Request` - Invalid input
- `401 Unauthorized` - Missing or invalid token
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Example Workflow

### 1. Register & Login
```bash
# Register
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"123456","displayName":"Test User"}'

# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"123456"}'
```

### 2. Create Group & Add Members
```bash
# Create group
curl -X POST http://localhost:5000/api/groups \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"Nhóm mua chung"}'

# Add member
curl -X POST http://localhost:5000/api/groups/{groupId}/members \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"email":"member@example.com"}'
```

### 3. Create Session & Add Products
```bash
# Create session
curl -X POST http://localhost:5000/api/sessions \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"groupId":"GROUP_ID","name":"Mua đồ ăn"}'

# Add product
curl -X POST http://localhost:5000/api/products \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"sessionId":"SESSION_ID","name":"Cơm gà","price":30000,"quantity":2}'
```

### 4. Assign Products & Calculate Debts
```bash
# Assign product to user
curl -X POST http://localhost:5000/api/products/{productId}/shares \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"userId":"USER_ID","shareAmount":30000}'

# Calculate debts
curl -X POST http://localhost:5000/api/sessions/{sessionId}/calculate-debts \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## Testing with Swagger

Navigate to: `http://localhost:5000/swagger`

1. Click "Authorize" button
2. Enter: `Bearer YOUR_TOKEN`
3. Try out endpoints interactively

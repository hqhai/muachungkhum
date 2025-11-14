using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MuaChungKhum.Core.Entities;
using MuaChungKhum.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mua Chung Khum API", Version = "v1" });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Database - Using SQLite for quick demo (no Docker needed)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=muachungkhum.db"));

// Identity
builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not found");
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Google:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["Google:ClientSecret"] ?? "";
});

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint
app.MapGet("/", () => new {
    Status = "Running",
    Message = "Mua Chung Khum API",
    Version = "1.0.0",
    Timestamp = DateTime.UtcNow
});

// Auth endpoints
app.MapPost("/api/auth/register", async (
    RegisterRequest request,
    UserManager<User> userManager) =>
{
    var user = new User
    {
        UserName = request.Email,
        Email = request.Email,
        DisplayName = request.DisplayName
    };

    var result = await userManager.CreateAsync(user, request.Password);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new { Errors = result.Errors.Select(e => e.Description) });
    }

    return Results.Ok(new { Message = "User registered successfully", UserId = user.Id });
});

app.MapPost("/api/auth/login", async (
    LoginRequest request,
    UserManager<User> userManager,
    IConfiguration configuration) =>
{
    var user = await userManager.FindByEmailAsync(request.Email);

    if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
    {
        return Results.Unauthorized();
    }

    var token = GenerateJwtToken(user, configuration);

    return Results.Ok(new
    {
        Token = token,
        User = new
        {
            user.Id,
            user.Email,
            user.DisplayName,
            user.Avatar
        }
    });
});

// Groups endpoints
app.MapGet("/api/groups", async (AppDbContext db) =>
{
    var groups = await db.Groups
        .Include(g => g.Creator)
        .Include(g => g.Members)
        .ToListAsync();

    return Results.Ok(groups);
})
.RequireAuthorization();

app.MapPost("/api/groups", async (CreateGroupRequest request, AppDbContext db, HttpContext context) =>
{
    var userId = Guid.Parse(context.User.FindFirst("sub")?.Value ?? "");

    var group = new Group
    {
        Id = Guid.NewGuid(),
        Name = request.Name,
        CreatorId = userId
    };

    db.Groups.Add(group);

    // Add creator as admin member
    db.GroupMembers.Add(new GroupMember
    {
        Id = Guid.NewGuid(),
        GroupId = group.Id,
        UserId = userId,
        Role = "Admin"
    });

    await db.SaveChangesAsync();

    return Results.Created($"/api/groups/{group.Id}", group);
})
.RequireAuthorization();

// Sessions endpoints
app.MapGet("/api/sessions", async (AppDbContext db) =>
{
    var sessions = await db.Sessions
        .Include(s => s.Group)
        .Include(s => s.Buyer)
        .Include(s => s.Products)
        .ToListAsync();

    return Results.Ok(sessions);
})
.RequireAuthorization();

app.MapPost("/api/sessions", async (CreateSessionRequest request, AppDbContext db, HttpContext context) =>
{
    var userId = Guid.Parse(context.User.FindFirst("sub")?.Value ?? "");

    var session = new Session
    {
        Id = Guid.NewGuid(),
        GroupId = request.GroupId,
        Name = request.Name,
        BuyerId = userId
    };

    db.Sessions.Add(session);
    await db.SaveChangesAsync();

    return Results.Created($"/api/sessions/{session.Id}", session);
})
.RequireAuthorization();

// Products endpoints
app.MapPost("/api/products", async (CreateProductRequest request, AppDbContext db) =>
{
    var product = new Product
    {
        Id = Guid.NewGuid(),
        SessionId = request.SessionId,
        Name = request.Name,
        Price = request.Price,
        Quantity = request.Quantity
    };

    db.Products.Add(product);
    await db.SaveChangesAsync();

    return Results.Created($"/api/products/{product.Id}", product);
})
.RequireAuthorization();

app.MapPut("/api/products/{id}", async (Guid id, UpdateProductRequest request, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product == null) return Results.NotFound();

    product.Name = request.Name;
    product.Price = request.Price;
    product.Quantity = request.Quantity;

    await db.SaveChangesAsync();
    return Results.Ok(product);
})
.RequireAuthorization();

app.MapDelete("/api/products/{id}", async (Guid id, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(id);
    if (product == null) return Results.NotFound();

    db.Products.Remove(product);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.RequireAuthorization();

// Group detail endpoint
app.MapGet("/api/groups/{id}", async (Guid id, AppDbContext db) =>
{
    var group = await db.Groups
        .Include(g => g.Creator)
        .Include(g => g.Members)
            .ThenInclude(m => m.User)
        .Include(g => g.Sessions)
        .FirstOrDefaultAsync(g => g.Id == id);

    if (group == null) return Results.NotFound();

    return Results.Ok(group);
})
.RequireAuthorization();

// Group members endpoints
app.MapPost("/api/groups/{groupId}/members", async (
    Guid groupId,
    AddMemberRequest request,
    AppDbContext db,
    UserManager<User> userManager) =>
{
    var group = await db.Groups.FindAsync(groupId);
    if (group == null) return Results.NotFound("Group not found");

    var user = await userManager.FindByEmailAsync(request.Email);
    if (user == null) return Results.NotFound("User not found");

    // Check if already member
    var existingMember = await db.GroupMembers
        .FirstOrDefaultAsync(m => m.GroupId == groupId && m.UserId == user.Id);

    if (existingMember != null)
        return Results.BadRequest("User is already a member");

    var member = new GroupMember
    {
        Id = Guid.NewGuid(),
        GroupId = groupId,
        UserId = user.Id,
        Role = "Member"
    };

    db.GroupMembers.Add(member);
    await db.SaveChangesAsync();

    return Results.Created($"/api/groups/{groupId}/members/{member.Id}", member);
})
.RequireAuthorization();

app.MapDelete("/api/groups/{groupId}/members/{memberId}", async (
    Guid groupId,
    Guid memberId,
    AppDbContext db) =>
{
    var member = await db.GroupMembers
        .FirstOrDefaultAsync(m => m.Id == memberId && m.GroupId == groupId);

    if (member == null) return Results.NotFound();

    db.GroupMembers.Remove(member);
    await db.SaveChangesAsync();

    return Results.NoContent();
})
.RequireAuthorization();

// Session detail endpoint
app.MapGet("/api/sessions/{id}", async (Guid id, AppDbContext db) =>
{
    var session = await db.Sessions
        .Include(s => s.Group)
            .ThenInclude(g => g.Members)
                .ThenInclude(m => m.User)
        .Include(s => s.Buyer)
        .Include(s => s.Products)
            .ThenInclude(p => p.Shares)
                .ThenInclude(s => s.User)
        .Include(s => s.Debts)
        .FirstOrDefaultAsync(s => s.Id == id);

    if (session == null) return Results.NotFound();

    return Results.Ok(session);
})
.RequireAuthorization();

// ProductShare endpoints
app.MapPost("/api/products/{productId}/shares", async (
    Guid productId,
    CreateProductShareRequest request,
    AppDbContext db) =>
{
    var product = await db.Products.FindAsync(productId);
    if (product == null) return Results.NotFound("Product not found");

    var share = new ProductShare
    {
        Id = Guid.NewGuid(),
        ProductId = productId,
        UserId = request.UserId,
        ShareAmount = request.ShareAmount
    };

    db.ProductShares.Add(share);
    await db.SaveChangesAsync();

    return Results.Created($"/api/products/{productId}/shares/{share.Id}", share);
})
.RequireAuthorization();

app.MapDelete("/api/products/{productId}/shares/{shareId}", async (
    Guid productId,
    Guid shareId,
    AppDbContext db) =>
{
    var share = await db.ProductShares
        .FirstOrDefaultAsync(s => s.Id == shareId && s.ProductId == productId);

    if (share == null) return Results.NotFound();

    db.ProductShares.Remove(share);
    await db.SaveChangesAsync();

    return Results.NoContent();
})
.RequireAuthorization();

// Calculate debts for a session
app.MapPost("/api/sessions/{sessionId}/calculate-debts", async (
    Guid sessionId,
    AppDbContext db) =>
{
    var session = await db.Sessions
        .Include(s => s.Products)
            .ThenInclude(p => p.Shares)
        .Include(s => s.Group)
            .ThenInclude(g => g.Members)
        .FirstOrDefaultAsync(s => s.Id == sessionId);

    if (session == null) return Results.NotFound();

    // Clear existing debts
    var existingDebts = await db.Debts
        .Where(d => d.SessionId == sessionId)
        .ToListAsync();
    db.Debts.RemoveRange(existingDebts);

    // Calculate total amounts per user
    var userTotals = new Dictionary<Guid, decimal>();

    foreach (var product in session.Products)
    {
        foreach (var share in product.Shares)
        {
            if (!userTotals.ContainsKey(share.UserId))
                userTotals[share.UserId] = 0;

            userTotals[share.UserId] += share.ShareAmount;
        }
    }

    // Create debts (everyone owes the buyer)
    var buyerId = session.BuyerId;
    foreach (var (userId, amount) in userTotals)
    {
        if (userId == buyerId) continue; // Buyer doesn't owe themselves

        var debt = new Debt
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            DebtorId = userId,
            CreditorId = buyerId,
            Amount = amount,
            IsPaid = false
        };

        db.Debts.Add(debt);
    }

    await db.SaveChangesAsync();

    // Return summary
    var debts = await db.Debts
        .Include(d => d.Debtor)
        .Include(d => d.Creditor)
        .Where(d => d.SessionId == sessionId)
        .ToListAsync();

    return Results.Ok(new
    {
        SessionId = sessionId,
        TotalAmount = userTotals.Values.Sum(),
        UserTotals = userTotals,
        Debts = debts
    });
})
.RequireAuthorization();

// Mark debt as paid
app.MapPut("/api/debts/{debtId}/mark-paid", async (
    Guid debtId,
    AppDbContext db) =>
{
    var debt = await db.Debts.FindAsync(debtId);
    if (debt == null) return Results.NotFound();

    debt.IsPaid = true;
    debt.PaidAt = DateTime.UtcNow;

    await db.SaveChangesAsync();
    return Results.Ok(debt);
})
.RequireAuthorization();

// Get debts for a user
app.MapGet("/api/users/{userId}/debts", async (
    Guid userId,
    AppDbContext db) =>
{
    var debts = await db.Debts
        .Include(d => d.Session)
        .Include(d => d.Debtor)
        .Include(d => d.Creditor)
        .Where(d => d.DebtorId == userId || d.CreditorId == userId)
        .OrderByDescending(d => d.CreatedAt)
        .ToListAsync();

    var owes = debts.Where(d => d.DebtorId == userId).ToList();
    var owed = debts.Where(d => d.CreditorId == userId).ToList();

    return Results.Ok(new
    {
        TotalOwes = owes.Where(d => !d.IsPaid).Sum(d => d.Amount),
        TotalOwed = owed.Where(d => !d.IsPaid).Sum(d => d.Amount),
        OwesDebts = owes,
        OwedDebts = owed
    });
})
.RequireAuthorization();

app.Run();

// Helper method to generate JWT token
static string GenerateJwtToken(User user, IConfiguration configuration)
{
    var key = Encoding.ASCII.GetBytes(configuration["Jwt:Key"] ?? "");
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new System.Security.Claims.ClaimsIdentity(new[]
        {
            new System.Security.Claims.Claim("sub", user.Id.ToString()),
            new System.Security.Claims.Claim("email", user.Email ?? ""),
            new System.Security.Claims.Claim("name", user.DisplayName ?? "")
        }),
        Expires = DateTime.UtcNow.AddMinutes(double.Parse(configuration["Jwt:ExpiryInMinutes"] ?? "60")),
        Issuer = configuration["Jwt:Issuer"],
        Audience = configuration["Jwt:Audience"],
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature)
    };

    var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
}

// DTOs
public record RegisterRequest(string Email, string Password, string DisplayName);
public record LoginRequest(string Email, string Password);
public record CreateGroupRequest(string Name);
public record CreateSessionRequest(Guid GroupId, string Name);
public record CreateProductRequest(Guid SessionId, string Name, decimal Price, int Quantity);
public record UpdateProductRequest(string Name, decimal Price, int Quantity);
public record AddMemberRequest(string Email);
public record CreateProductShareRequest(Guid UserId, decimal ShareAmount);

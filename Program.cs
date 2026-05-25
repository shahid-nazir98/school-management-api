using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Dapper;
using SchoolApp.API.Data;
using SchoolApp.API.Services;

var builder = WebApplication.CreateBuilder(args);

// 🔐 JWT Authentication
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = false,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

// 🧱 Services
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<AttendanceService>();
builder.Services.AddScoped<FeeService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

builder.Services.AddAuthorization();

// 📦 Controllers (IMPORTANT - you missed this ❗)
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowAll");
// 🗄️ Create DB + Table (IMPORTANT)
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<DapperContext>();

        using var connection = context.CreateConnection();
        connection.Open();

        // 👤 Users Table
        connection.Execute(@"CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT,
            Email TEXT,
            PasswordHash TEXT
        );");

        // 🎓 Students Table (ADD THIS)
        connection.Execute(@"CREATE TABLE IF NOT EXISTS Students (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT,
            Class TEXT,
            Section TEXT,
            ParentPhone TEXT
        );");
        //Attendance Table
        connection.Execute(@"CREATE TABLE IF NOT EXISTS Attendance (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId INTEGER,
    Date TEXT,
    Status TEXT,
    MarkedBy INTEGER
);");
//Fees Table 
connection.Execute(@"CREATE TABLE IF NOT EXISTS Fees (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    StudentId INTEGER,
    Amount REAL,
    Status TEXT,
    Date TEXT
);");

        Console.WriteLine("✅ Database + Users + Students tables created");
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ DB Error: " + ex.Message);
    }
}

// 🔐 Middleware
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SimpleERP.API.Data;
using SimpleERP.API.Endpoints;
using SimpleERP.API.Middlewares;
using SimpleERP.API.Repositories;
using SimpleERP.API.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SimpleERP API",
        Version = "v1.0.0",
        Description = "Hệ thống quản lý doanh nghiệp SimpleERP — API Documentation"
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập JWT token (không cần gõ 'Bearer ' phía trước).\nVí dụ: eyJhbGciOiJIUzI1NiIs..."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
var jwtKey = builder.Configuration["Jwt:Key"] ?? "AttendProSecretKey2026ForJWTAuthentication!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "AttendPro",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "AttendProApp",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/chat"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireClaim(ClaimTypes.Role, "admin"));
    options.AddPolicy("ManagerOrAdmin", policy =>
        policy.RequireClaim(ClaimTypes.Role, "admin", "manager"));
});
builder.Services.AddHttpClient();
builder.Services.AddScoped<ChatService>();
builder.Services.AddSignalR();

var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>(); 
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAngular");
var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(wwwrootPath),
    RequestPath = ""
});
app.UseAuthentication();  
app.UseAuthorization();   
app.MapAuthEndpoints();       
app.MapAttendanceEndpoints(); 
app.MapEmployeeEndpoints();   
app.MapDepartmentEndpoints();
app.MapPositionEndpoints();         
app.MapReportEndpoints();           
app.MapAssetCategoryEndpoints();    
app.MapAssetEndpoints();            
app.MapRequestEndpoints();          
app.MapChatEndpoints();
app.MapInternalChatEndpoints();
app.MapHub<SimpleERP.API.Hubs.ChatHub>("/hubs/chat");

app.Run();
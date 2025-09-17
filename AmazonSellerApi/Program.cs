using Microsoft.EntityFrameworkCore;
using AmazonSellerApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AmazonSellerApi.Interfaces;
using AmazonSellerApi.Services;
using AmazonSellerApi.Repositories;
using AmazonSellerApi.DTOs;
using AmazonSellerApi.Models;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Prevent JSON serialization errors when EF Core navigation properties create cycles
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.MaxDepth = 4;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "Amazon Seller API", 
        Version = "v1" 
    });
    
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\"",
    });
    
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Register services
builder.Services.AddScoped<ISKURepository, SKURepository>();
builder.Services.AddScoped<ISKUService, SKUService>();
builder.Services.AddScoped<IComponentService, ComponentService>();
builder.Services.AddScoped<ISKUBatchRepository, SKUBatchRepository>();
builder.Services.AddScoped<ISKUBatchService, SKUBatchService>();
builder.Services.AddScoped<IAuthService, AuthService>();
// Register remaining repositories
builder.Services.AddScoped<IComponentRepository, ComponentRepository>();

// For services that may need HttpContext (e.g., getting current user), register accessor
builder.Services.AddHttpContextAccessor();

// Add DbContext
builder.Services.AddDbContext<AmazonSellerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured")))
        };
    });

var mapperConfig = new MapperConfiguration(cfg =>
{
    cfg.CreateMap<Category, CategoryDTO>();
    cfg.CreateMap<Component, ComponentDTO>();
    cfg.CreateMap<Seller, SellerDTO>();
    cfg.CreateMap<UserDetail, UserDetailDTO>();
    cfg.CreateMap<Task, TaskDTO>();
    cfg.CreateMap<Batch, BatchDTO>();
    cfg.CreateMap<Workflow, WorkflowDTO>();
    cfg.CreateMap<Priority, PriorityDTO>();
    cfg.CreateMap<SKUDetail, SKUDetailDTO>();
    cfg.CreateMap<ComponentImage, ComponentImageDTO>();
    cfg.CreateMap<ComponentBundle, ComponentBundleDTO>();
}, new LoggerFactory());

var mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

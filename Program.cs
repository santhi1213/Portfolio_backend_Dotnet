// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using Microsoft.AspNetCore.Http.Features;
// using System.Text;
// using AuthApi.Services;

// var builder = WebApplication.CreateBuilder(args);

// // Add controllers
// builder.Services.AddControllers();

// // ✅ Configure form options for large file uploads
// builder.Services.Configure<FormOptions>(options =>
// {
//     options.MultipartBodyLengthLimit = 104857600; // 100MB
//     options.ValueLengthLimit = 104857600;
//     options.MultipartHeadersLengthLimit = 104857600;
// });

// // ✅ Configure Kestrel for large requests
// builder.WebHost.ConfigureKestrel(serverOptions =>
// {
//     serverOptions.Limits.MaxRequestBodySize = 104857600; // 100MB
// });

// // ✅ Register services (FIXED - removed duplicates)
// builder.Services.AddScoped<AuthService>();
// builder.Services.AddScoped<UserService>();
// builder.Services.AddScoped<ProjectService>();
// builder.Services.AddScoped<AboutService>();
// builder.Services.AddScoped<SkillService>();
// builder.Services.AddScoped<ContactService>();

// // ✅ MongoDB configuration (FIXED - removed duplicate)
// builder.Services.Configure<MongoDBSettings>(
//     builder.Configuration.GetSection("MongoDB"));

// // ✅ Add Swagger (for testing)
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

// // ✅ CORS
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowReactApp", policy =>
//     {
//         policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
//               .AllowAnyHeader()
//               .AllowAnyMethod()
//               .AllowCredentials();
//     });
// });

// // ✅ JWT Authentication
// var key = builder.Configuration["Jwt:Key"];
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options =>
//     {
//         options.TokenValidationParameters = new TokenValidationParameters
//         {
//             ValidateIssuer = false,
//             ValidateAudience = false,
//             ValidateLifetime = true,
//             ValidateIssuerSigningKey = true,
//             IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
//         };
//     });

// var app = builder.Build();

// // ✅ Middleware order
// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();
//     app.UseSwaggerUI();
// }

// // app.UseHttpsRedirection();
// app.UseCors("AllowReactApp");
// app.UseAuthentication();
// app.UseAuthorization();
// app.MapControllers();
// app.Run();


using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Http.Features;
using System.Text;
using AuthApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// ✅ Configure form options for large file uploads
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600; // 100MB
    options.ValueLengthLimit = 104857600;
    options.MultipartHeadersLengthLimit = 104857600;
});

// ✅ Configure Kestrel for large requests
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 104857600; // 100MB
});

// ✅ Register services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<AboutService>();
builder.Services.AddScoped<SkillService>();
builder.Services.AddScoped<ContactService>();

// ✅ MongoDB configuration
builder.Services.Configure<MongoDBSettings>(
    builder.Configuration.GetSection("MongoDB"));

// ✅ Add Swagger (for testing)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ CORS (UPDATED - Better handling for file uploads)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithExposedHeaders("Content-Disposition", "Content-Type");
    });
});

// ✅ JWT Authentication
var key = builder.Configuration["Jwt:Key"];
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });

var app = builder.Build();

// ✅ Middleware order
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
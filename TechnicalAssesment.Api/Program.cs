using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TechnicalAssesment.Api.Data;
using TechnicalAssesment.Api.Exceptions;
using TechnicalAssesment.Api.Filter;
using TechnicalAssesment.Api.Interfaces;
using TechnicalAssesment.Api.Services;
using TechnicalAssesment.Api.Settings;
using TechnicalAssesment.Api.Validators;

var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT settings are missing");

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Technical Assessment API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.OperationFilter<SwaggerAuthorizationFilter>();
});

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseInMemoryDatabase("AssessmentDb"));

builder.Services.Configure<ValidationSettings>(
    builder.Configuration.GetSection("ValidationSettings"));

builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,
            RequireExpirationTime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var dbContext = context.HttpContext.RequestServices
                .GetRequiredService<AppDbContext>();

                var userIdClaim = context.Principal?.FindFirst("sub")?.Value;

                if (!Guid.TryParse(userIdClaim, out var userId))
                {
                    context.Fail("Invalid user identifier");
                    return;
                }

                var token = (context.SecurityToken as JsonWebToken)
                ?.EncodedToken;

                if (string.IsNullOrEmpty(token))
                {
                    context.Fail("Invalid token");
                    return;
                }

                var exists = await dbContext.UserTokens.AnyAsync(t =>
                    t.UserId == userId &&
                    t.Token == token &&
                    t.ExpiresAt > DateTime.UtcNow &&
                    dbContext.Users.Any(u => u.Id == userId),
                    context.HttpContext.RequestAborted);

                if (!exists)
                {
                    context.Fail("Invalid or expired session");
                }

            }
        };
    });

builder.Services.Configure<JsonPlaceholderSettings>(
    builder.Configuration.GetSection("JsonPlaceholderSettings"));

builder.Services.AddHttpClient<IPostService, PostService>(
    (serviceProvider, client) =>
    {
        var settings = serviceProvider
            .GetRequiredService<IOptions<JsonPlaceholderSettings>>()
            .Value;

        client.BaseAddress = new Uri(settings.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
    });

builder.Services.Configure<JsonPlaceholderSettings>(
    builder.Configuration.GetSection("JsonPlaceholderSettings"));

builder.Services.AddHttpClient<IPostService, PostService>(
    (serviceProvider, client) =>
    {
        var settings = serviceProvider
            .GetRequiredService<IOptions<JsonPlaceholderSettings>>()
            .Value;

        client.BaseAddress = new Uri(settings.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();

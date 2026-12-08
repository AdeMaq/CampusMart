
using Microsoft.AspNetCore.Cors.Infrastructure;
using Domain.Interfaces;
using Application.Services;
using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
namespace Server

{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

           

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<MartContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Services and repositories
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<IListingService, ListingService>();
            builder.Services.AddScoped<IFavoriteService, FavoriteService>();
            builder.Services.AddScoped<IFollowService, FollowService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IRatingService, RatingService>();
            builder.Services.AddScoped<IUserService, UserService>();

            builder.Services.AddScoped<CartRepository>();
            builder.Services.AddScoped<CartItemRepository>();
            builder.Services.AddScoped<ListingRepository>(); 
            builder.Services.AddScoped<UserRepository>();
            builder.Services.AddScoped<FavoriteRepository>();
            builder.Services.AddScoped<FollowRepository>();
            builder.Services.AddScoped<RatingRepository>();
            builder.Services.AddScoped<NotificationRepository>();
       

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            });


            // Validate JWT config early
            var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is missing.");
            var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is missing.");
            var jwtAudience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is missing.");

            builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "CampusMartAPI",
            ValidAudience = "CampusMartClient",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("CampusMart2025_Very_Secret_Key_understood_Or_Not")),
            ClockSkew = TimeSpan.Zero,
            // ExpiresInMinutes= 120

            // 🔥 THIS FIXES User.Identity.Name
            NameClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name",




        };
        Console.WriteLine("JWT Key from config: " + builder.Configuration["Jwt:Key"]);

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine("JWT Authentication failed: " + context.Exception.Message);
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine("JWT Token is valid.");
                return Task.CompletedTask;
            }
        };

    });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowClientApp", policy =>
                {
                    policy.WithOrigins("https://localhost:7243")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

           

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            app.UseRouting(); // ✅ Add this line if missing
            app.UseCors("AllowClientApp");
            app.UseAuthentication();
            app.UseAuthorization();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.MapControllers();
            app.Run();
        }
    }
}

using ListWatch.Data;
using ListWatch.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; // Add this using statement for Swagger security definitions
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ListWatch
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // --- Service Configuration ---

            builder.Services.AddControllers();
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IWatchListService, WatchListService>();
            builder.Services.AddScoped<IDashboardService, DashboardService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IPasswordService, PasswordService>();
            builder.Services.AddScoped<ITmdbService, TmdbService>();

            builder.Services.AddHttpClient("TMDb")
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    return new SocketsHttpHandler
                    {
                        ConnectCallback = async (context, cancellationToken) =>
                        {
                            var hostAddresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, cancellationToken);
                            var ipv4Address = hostAddresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);

                            if (ipv4Address == null)
                            {
                                // Fallback if no IPv4 address is found
                                throw new HttpRequestException($"Could not resolve an IPv4 address for host {context.DnsEndPoint.Host}");
                            }

                            var socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
                            await socket.ConnectAsync(ipv4Address, context.DnsEndPoint.Port, cancellationToken);
                            return new NetworkStream(socket, true);
                        }
                    };
                });
            // --- Authentication and Authorization Setup ---

            var jwtKey = builder.Configuration["Jwt:Key"]!;
            var jwtIssuer = builder.Configuration["Jwt:Issuer"];
            var jwtAudience = builder.Configuration["Jwt:Audience"];

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();

            // --- Other Configurations ---

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin", policy =>
                {
                    policy.WithOrigins("http://localhost:4200") // Replace with your client app's URL
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            builder.Services.AddEndpointsApiExplorer();

            // --- NEW: Enhanced Swagger Configuration ---
            builder.Services.AddSwaggerGen(options =>
            {
                // Add a security definition for JWT Bearer tokens
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer {token}'"
                });

                // Add a security requirement to enforce JWT token usage on endpoints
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

            var app = builder.Build();

            // --- HTTP Request Pipeline ---

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                // --- NEW: Swagger UI Endpoint Configuration ---
                app.UseSwaggerUI(c =>
                {
                    // This tells the UI where to find the generated swagger.json file
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ListWatch API V1");

                    // This makes the Swagger UI available at the root of the application (e.g., https://localhost:xxxx/)
                    // which is very convenient for development.
                    c.RoutePrefix = string.Empty;
                });
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowSpecificOrigin");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
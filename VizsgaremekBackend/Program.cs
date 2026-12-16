using Amazon.Runtime;
using Amazon.S3;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using VizsgaremekBackend.Data;
using VizsgaremekBackend.Exceptions;
using VizsgaremekBackend.Models;
using VizsgaremekBackend.Services;

namespace VizsgaremekBackend;

public class Program
{
    
    public static async Task Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        
        builder.Services.Configure<SeaweedFsOptions>(builder.Configuration.GetSection("S3"));

        builder.Services.AddSingleton<IAmazonS3>(sp =>
        {
            var opt = builder.Configuration.GetSection("S3").Get<SeaweedFsOptions>();

            AmazonS3Config config = new()
            {
                ServiceURL = opt!.ServiceUrl,
                ForcePathStyle = true,
                AuthenticationRegion = "us-east-1",
            };

            if (opt.SocketPath is not null)
                config.HttpClientFactory = new UnixSocketHttpClientFactory(opt.SocketPath);
            
            BasicAWSCredentials credentials = new(opt.AccessKey, opt.SecretKey);
            
            return new AmazonS3Client(credentials, config);
        });

        builder.Services.AddDbContext<VizsgaremekContext>(options =>
        {
            string? connectionString =
                Environment.GetEnvironmentVariable("VizsgaremekConnectionString");

            options
                .UseNpgsql(connectionString)
                .LogTo(Console.WriteLine, LogLevel.Information)
                .UseLowerCaseNamingConvention();
        });

        builder.Services.AddDataProtection()
            .PersistKeysToDbContext<VizsgaremekContext>();
        
        // Auth
        builder.Services.AddIdentityApiEndpoints<User>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;

                // User settings
                options.User.RequireUniqueEmail = true; 
                
                
                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<VizsgaremekContext>();
        
        
        builder.Services.AddAutoMapper(_ => {}, typeof(Program).Assembly);

        // Add services to the container.

        builder.Services.Scan(scan => scan
            .FromAssemblyOf<Program>()
            .AddClasses(c => c
                .InNamespaces(typeof(ServiceNamespaceMarker).Namespace!))
            .As(t => t.GetInterfaces().Length != 0
                ? t.GetInterfaces()     // implements interface
                : [t])                  // no interface
            .WithScopedLifetime()
        );

        builder.Services
            .AddHealthChecks();
        
        builder.Services.AddControllers()
            .AddControllersAsServices();

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        
        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("Bearer", document),
                    []
                }
            });
        });

        // Allow frontend to query backend
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy
                    .WithOrigins("http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithExposedHeaders("location");
            });
        });

        var app = builder.Build();

        app.UseExceptionHandler();

        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto |  ForwardedHeaders.XForwardedHost | ForwardedHeaders.XForwardedPrefix
        });
        
        app.UseCors("AllowFrontend");
        
        /*
         * initialize EF model on startup
         *
         * first model creation takes ~1500ms
         * consequent uses get model from cache
         * 
         * without this model creation happens during first api call
         */
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<VizsgaremekContext>();

            _ = context.Model;
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.UseSwagger();
            app.UseSwaggerUI();

            //redirect / to /swagger
            app.MapGet("/", () => Results.Redirect("/swagger"));
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health").AllowAnonymous();

        app.MapGroup("/auth")
            .MapIdentityApi<User>();
        
        app.MapPost("/auth/logout", async (SignInManager<User> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Ok();
        }).RequireAuthorization(); // Requires the user to be logged in to log out


        app.MapControllers();

        app.Run();
    }
}
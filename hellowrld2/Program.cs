using System.Net;
using hellowrld2.DBContext;
using hellowrld2.Infrastructure;
using hellowrld2.Models;
using hellowrld2.Services;
using hellowrld2.Services._2block_sort;
using hellowrld2.Services._3block_validation;
using hellowrld2.Services.block4_authorization;
using hellowrld2.Services.CreateDB_Task_8;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace hellowrld2;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


        builder.Services.AddEndpointsApiExplorer();
        // 
        builder.Services.AddSwaggerGen(options =>
        {
            // для свагера добовляем всякие настройки.
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
            {
                Name = "Authorization", // имя заголовока
                In = ParameterLocation.Header, // ищи в хедаре
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement()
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
                    new string[] { }
                }
            });
        });

        // builder.Services.AddControllers();

        builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var result = context.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .ToDictionary(
                            p => p.Key,
                            p => string.Join("; ", p.Value.Errors.Select(e => e.ErrorMessage))
                        );
                    return new BadRequestObjectResult(result);
                };
            });

        builder.Services.AddHttpLogging();

        // это если у нас аутентификация при помощи сессий
        // builder.Services.AddAuthentication("Cookie")
        //     .AddCookie();

        // подрубаем сервисы связанные с шттпКлиент.
        builder.Services.AddHttpClient();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(),
                };
            });

        builder.Services.AddAuthorization();
        // бд для 1 блока задач.
        // builder.Services.AddDbContext<Context>(options =>
        //     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


        // бд для 2 блока задач.
        //  builder.Services.AddDbContext<_2SortContext>(options =>
        //     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


        // бд для 3 блока задач. Валидация.
        builder.Services.AddDbContext<Context_3_validation>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


        // бд для 4 блока задач. Валидация.
        // builder.Services.AddDbContext<_4AuthorizationContext>(options =>
        //     options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // 1ый контекст
        // builder.Services.AddScoped<IStudentService, StudentService>();
        // builder.Services.AddScoped<IProjectService, ProjectService>();

        // 2ой контекст
        // builder.Services.AddScoped<IEventService, EventService>();

        //3ий контекст. А точнее депенденси инджекшион
        builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IUserService, UserService>();


        // 4ый контекст. Депенденси
        // builder.Services.AddSingleton<IPasswordHashing, PasswordHashing>();
        // builder.Services.AddScoped<IJWTService, JWTService>();
        // builder.Services.AddScoped<IAuthService, AuthService>();
        // builder.Services.AddScoped<IAuthService, AuthService>();
        // builder.Services.AddScoped<IAuthTask4Service, AuthTask4Service>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpLogging();

        app.UseHttpsRedirection();


        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();


        app.Run();
    }
}
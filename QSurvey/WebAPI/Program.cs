using ApplicationCore.Services;
using ApplicationCore.Services.Interfaces;
using DataModel.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddDataProtection()
    .PersistKeysToDbContext<AppIdentityDbContext>();

builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

builder.Services.AddScoped(typeof(IRepository<Survey>), typeof(Repository<Survey>));
builder.Services.AddScoped(typeof(IRepository<SurveyResponse>), typeof(Repository<SurveyResponse>));
builder.Services.AddScoped(typeof(IRepository<Question>), typeof(Repository<Question>));
builder.Services.AddScoped(typeof(IRepository<AnswerOption>), typeof(Repository<AnswerOption>));
builder.Services.AddScoped(typeof(IRepository<CheckedAnswer>), typeof(Repository<CheckedAnswer>));
builder.Services.AddScoped(typeof(IRepository<TextAnswer>), typeof(Repository<TextAnswer>));
builder.Services.AddScoped(typeof(ITokenService), typeof(TokenService));
builder.Services.AddScoped(typeof(ISurveyService), typeof(SurveyService));
builder.Services.AddScoped(typeof(IQuestionService), typeof(QuestionService));
builder.Services.AddScoped(typeof(IUserService), typeof(UserService));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppDbConnection")));

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AppIdentityDbConnection")));

builder.Services.AddIdentityCore<AppUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>()
    .AddApiEndpoints();

builder.Services.AddAuthentication(IdentityConstants.BearerScheme)
    .AddBearerToken(IdentityConstants.BearerScheme, options =>
    {
        options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
        options.RefreshTokenExpiration = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token in the text input below.\n\nExample: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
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
            new string[] {}
        }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var appDb = services.GetRequiredService<AppDbContext>();
        appDb.Database.Migrate();

        app.Logger.LogInformation("App database migrated successfully.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while migrating app database.");
    }

    try
    {
        var appDb = services.GetRequiredService<AppDbContext>();
        await AppDbContextSeed.SeedAsync(appDb);

        app.Logger.LogInformation("App database seeded successfully.");
    } 
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while seeding app database.");
    }

    try
    {
        var appIdentityDb = services.GetRequiredService<AppIdentityDbContext>();
        if (appIdentityDb.Database.IsNpgsql())
        {
            await appIdentityDb.Database.MigrateAsync();

            app.Logger.LogInformation("Identity database migrated successfully.");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while migrating identity database.");
    }

    try
    {
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var identityContext = services.GetRequiredService<AppIdentityDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        var UsersIds = await AppIdentityDbContextSeed.SeedAsync(identityContext, userManager, roleManager);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while seeding identity database.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseCors("AllowReactApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapIdentityApi<AppUser>();

app.Run();

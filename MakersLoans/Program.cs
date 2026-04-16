using MakersLoans.Extensions;
using Application;
using Application.Exceptions;
using Application.Interfaces;
using FluentValidation.Results;
using Identity;
using Identity.Context;
using Identity.Models;
using Identity.Policies;
using Identity.Seeds;
using Identity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// Add services to the container.
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionRequirementHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddApplicationLayer();
builder.Services.AddIdentityInfraestructure(builder.Configuration);
//builder.Services.AddPersistenceInfraestructure(builder.Configuration);
builder.Services.AddApiVersioningExtensions();

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var ModelStateErrors = context.ModelState
            .Where(x => x.Value.Errors.Count > 0)
            .Select(x => x.Value.Errors.Select(e =>
            {
                var err = new ValidationFailure();
                err.ErrorMessage = e.ErrorMessage;
                return err;
            }));

        var result = new List<ValidationFailure>();
        foreach (var errors in ModelStateErrors)
        {
            foreach (var error in errors)
            {
                result.Add(error);
            }
        }

        throw new ValidationException(result);
    };
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var groupName = "MakersLoans";

    options.SwaggerDoc(groupName, new OpenApiInfo
    {
        Title = $"{groupName} Web API",
        Description = "Foo API",
        Contact = new OpenApiContact
        {
            Name = "Albert Mendoza",
            Email = "Albertmendoza0462@gmail.com",
            Url = new Uri("https://albertmendoza.netlify.app"),
        }
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Jwt Authorization",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Scheme = "Bearer"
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
            new string[] {}
        }
    });
});

builder.Services.AddLogging();

var app = builder.Build();

app.UseErrorHandlingMiddleware();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        //var applicationDbContext = services.GetRequiredService<ApplicationDbContext>();
        var identityContext = services.GetRequiredService<IdentityContext>();

        //await applicationDbContext.Database.MigrateAsync();

        await DefaultRoles.SeedAsync(userManager, roleManager);
        await DefaultPermissions.SeedAsync(identityContext);
        await DefaultAdminUser.SeedAsync(userManager, roleManager);
        await DefaultBasicUser.SeedAsync(userManager, roleManager);
    }
    catch (Exception ex)
    {

        throw;
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/MakersLoans/swagger.json", "Api REST");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

using Application.Constants.Messages;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Permissions;
using Domain.Settings;
using Identity.Context;
using Identity.Models;
using Identity.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Identity
{
    public static class ServiceExtensions
    {
        public static void AddIdentityInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<IdentityContext>(options => options.UseSqlServer(
                configuration.GetConnectionString("IdentityConnection"),
                b => b.MigrationsAssembly(typeof(IdentityContext).Assembly.FullName)));

            services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<IdentityContext>().AddDefaultTokenProviders();
            services.AddScoped<IAccountService, AccountService>();
            services.AddTransient<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IDateTimeService, DateTimeService>();
            services.AddScoped<TokenService>();
            services.Configure<IdentityOptions>(options =>
            {
                options.SignIn.RequireConfirmedEmail = true;
                options.User.RequireUniqueEmail = true;
            });
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.SaveToken = true;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidAudience = configuration["JwtSettings:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]))
                };
                o.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var accountService = context.HttpContext.RequestServices.GetRequiredService<IAccountService>();

                        var token = context.HttpContext.Request.Headers.Authorization.ToString().Replace("Bearer ", "");

                        var isValid = await accountService.TokenIsActive(token);
                        if (!isValid)
                        {
                            context.Fail(new Exception(ResponseMessages.ClosedSession));
                        }
                        else
                        {
                            context.Success();
                        }
                    },
                    OnChallenge = context =>  // TODO Revisar para que es este metodo en realidad
                    {
                        context.HandleResponse();

                        if (context.AuthenticateFailure != null)
                        {
                            throw new AuthenticationException(context.AuthenticateFailure.Message);
                        }
                        else
                        {
                            throw new AuthenticationException();
                        }
                    },
                    //OnAuthenticationFailed = c =>
                    //{
                    //    c.NoResult();
                    //    c.Response.StatusCode = 500;
                    //    c.Response.ContentType = "text/plain";
                    //    return c.Response.WriteAsync(c.Exception.ToString());
                    //},
                    OnForbidden = context =>
                    {
                        throw new AuthorizationException();
                    }
                };
                o.Validate();
            });
            services.AddAuthorization();
        }
    }
}

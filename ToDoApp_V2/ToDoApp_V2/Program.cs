
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using ToDoApp_V2.API;
using ToDoApp_V2.API.Middleware;
using ToDoApp_V2.API.Validator;
using ToDoApp_V2.Business.Interfaces;
using ToDoApp_V2.Business.Mapping;
using ToDoApp_V2.Business.Services;
using ToDoApp_V2.DataAccess.Interfaces;
using ToDoApp_V2.DataAccess.Repositories;

namespace ToDoApp_V2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<PracticeDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Add all service classes and interfaces
            builder.Services.AddScoped<IToDoRepository, ToDoRepository>();
            builder.Services.AddScoped<IToDoServices, ToDoService>();
            builder.Services.AddScoped<IAuthServices, AuthServices>();
            builder.Services.AddScoped<ILogService, LogService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<GenericOperations>();
            builder.Services.AddScoped<IUserRepository,UserRepository>();

            // Add In-Memory Cache
            builder.Services.AddMemoryCache();
            // Add Response Cache
            builder.Services.AddResponseCaching();

            



            // Add Automapper
            builder.Services.AddAutoMapper(typeof(MappingProfile));





            // Configure the Response cache
            builder.Services.AddControllers(config =>
            {
                config.CacheProfiles.Add("10SecDuration", new CacheProfile { Duration = 10 });
                config.CacheProfiles.Add("20SecDuration", new CacheProfile { Duration = 20 });

                // Globally set the authorization
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                config.Filters.Add(new AuthorizeFilter(policy));
            });

            // Add Fluent Validation
            builder.Services.AddValidatorsFromAssemblyContaining<ToDoValidator>();



            // JWT token get secret key
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];

            builder.Services
            .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
            .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        RequireExpirationTime = true,
                        ValidateIssuer = false,

                        ValidateAudience = false,

                        ValidateIssuerSigningKey = true,

                        ValidateLifetime = true,

                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

                        // Ensure "role" or ClaimTypes.Role is recognized
                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.Name,


                        ClockSkew = TimeSpan.Zero

                    };



                    // Handle the 401 error format
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = context =>
                        {
                            // Suppress default behavior
                            context.HandleResponse();

                            context.Response.StatusCode = 401;
                            context.Response.ContentType = "application/json";

                            var response = new
                            {
                                status = 401,
                                message = "You are not authenticated."
                            };

                            return context.Response.WriteAsJsonAsync(response);
                        }
                    };
                });

            // Define Policy
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("GenderPolicy", policy =>
                    policy.RequireClaim("Gender","Male")
                );
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", policy =>
                {
                    policy.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod();
                });
            });



            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Centralized Exception handling middleware
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseResponseCaching();

            app.UseRouting(); // for routing

            app.UseCors("MyPolicy");

            app.UseAuthentication();  // authentication

            app.UseAuthorization();  // authorization

            app.MapControllers(); // Attribute routing

            app.MapControllerRoute
                (
                name: "default",
                pattern: "api/ToDo/Default"  // conventional routing

                //pattern : "{controller=ToDo}/{action = Default}/{id?}"
                );

            app.Run();
        }
    }
}

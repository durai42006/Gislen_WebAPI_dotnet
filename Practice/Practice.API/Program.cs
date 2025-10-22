
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Practice.Business.Interfaces;
using Practice.Business.Services;
using Practice.Business.ToDoMapperProfile;
using Practice.DataAccess.Interfaces;
using Practice.DataAccess.Repositories;

namespace Practice.API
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
            });


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();


            // Minimal API
            app.MapGet("/getallToDos", (IToDoServices todoService) =>
            {
                return todoService.GetAllToDo();
            });


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseResponseCaching();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}


using ClinicSystem.Contexts;
using ClinicSystem.Profiles;
using ClinicSystem.Repository.Classes;
using ClinicSystem.Repository.Interfaces;
using ClinicSystem.Services.Classes;
using ClinicSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            //Add SwaggerService
            builder.Services.AddSwaggerGen();
            //Add GenaricRepository
            builder.Services.AddScoped(typeof(IGenaricRepository<,>), typeof(GenaricRepository<,>));
            //Add Clinic Srevic
            builder.Services.AddScoped<IClinicService, ClinicService>();
            //Add Doctor Repository And Service
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            //Add Connection String
            builder.Services.AddDbContext<ClinicDbContext>(config =>
            {
                config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            //Add AutoMapper
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            //for Front End
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:62913",
                            "http://localhost:4200"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });
            var app = builder.Build();
            //front
            app.UseCors("AllowAngular");
            await app.MigateAndSeedAsync();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            //front
            app.UseCors("AllowAngular");
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

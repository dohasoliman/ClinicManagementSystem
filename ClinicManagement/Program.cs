
using ClinicManagement.Contexts;
using ClinicManagement.Exceptions;
using ClinicManagement.Profiles;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Settings;
using ClinicManagement.Validators.Patients;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

namespace ClinicManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //logging (configure levels and sinks)
            builder.Services.AddSerilog((service,logger) =>
            {
                logger.ReadFrom.Configuration(builder.Configuration).ReadFrom.Services(service);
            });

            // Add services to the container.

            builder.Services.AddControllers();

            //Repositories
            builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IPatientRepository, PatientRepository>();

            //services
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            //mapping
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            //dbContext
            builder.Services.AddDbContext<ClinicDbContext>(config =>
            {
                config.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddSwaggerGen();

            // one error format for all endpointa
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();

            //validators
            builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();

            builder.Services.Configure<HolidayApiSettings>(builder.Configuration.GetSection("HolidayApi"));

            //httpClient
            builder.Services.AddHttpClient<IHolidayService, HolidayService>((sp,client) =>
            {
                var settings = sp.GetRequiredService<IOptions<HolidayApiSettings>>().Value;

                client.BaseAddress = new Uri(settings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(5);
            });

            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

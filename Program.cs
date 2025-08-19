using APICodefirstonetomany.Data;
using APICodefirstonetomany.Interface;
using APICodefirstonetomany.Models;
using APICodefirstonetomany.Service;
using Microsoft.EntityFrameworkCore;



    var builder = WebApplication.CreateBuilder(args);

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Server=LAPTOP-L5T5MCUC;Database=APICodeFirstOneToManyDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True")
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
      .AddNewtonsoftJson(options =>
      {
          options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
          options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
      });
builder.Services.AddScoped<ITeacher,TeacherService>();
builder.Services.AddScoped<IStudent,StudentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

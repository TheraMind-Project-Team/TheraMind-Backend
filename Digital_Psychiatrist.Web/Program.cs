using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using Persistence.Repositories;
using Service;
using ServiceAbstraction;

var builder = WebApplication.CreateBuilder(args);

#region Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#endregion

#region DbContext
builder.Services.AddDbContext<MentaCareContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion

#region Dependency Injection (Onion Layers)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IServiceManager, ServiceManager>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IChatMessageService, ChatMessageService>();
builder.Services.AddScoped<IAIReportService, AIReportService>();
#endregion

#region AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
#endregion

#region Http Clients (External APIs)
builder.Services.AddHttpClient<IPetPriceService, PetPriceService>();


builder.Services.AddHttpClient<IRidgeModel, RidgeModel>(client =>
{

    client.BaseAddress = new Uri("http://127.0.0.1:5001/");
});
#endregion

#region CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("MentaCarePolicy", policy =>
        policy.WithOrigins("http://localhost:3000") //  React port
              .AllowAnyMethod()
              .AllowAnyHeader());
});
#endregion

var app = builder.Build();

#region Middleware Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("MentaCarePolicy");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();
#endregion

app.Run();
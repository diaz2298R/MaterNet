using MasterNet.Application;
using MasterNet.Application.Interfaces;
using MasterNet.Infrastructur.Reports;
using MasterNet.Persistence;
using MasterNet.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.addAplication();
builder.Services.AddPersistence(builder.Configuration);

builder.Services.AddScoped(typeof(IReportService<>),typeof(ReportService<>));


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddControllers();  

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
    app.UseSwagger();
    app.UseSwaggerUI();
}

await app.SeedDataAuthentication();

app.MapControllers();
app.Run();


using Microsoft.Extensions.Options;
using PaymentGateway.Api.Models.Configuration;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Services.Clients;
using PaymentGateway.Api.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<PaymentsRepository>()
    .AddScoped<IPaymentsService, PaymentService>();

builder.Services.AddHttpClient<IPaymentClient, PaymentClient>()
    .ConfigureHttpClient((sp, client) =>
    {
        var cfg = sp.GetRequiredService<IOptions<ClientConfiguration>>().Value;
        if (!string.IsNullOrWhiteSpace(cfg.ClientUrl))
        {
            client.BaseAddress = new Uri(cfg.ClientUrl);
        }
    });

builder.Services.Configure<ClientConfiguration>(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ValidationExceptionMiddleware>();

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

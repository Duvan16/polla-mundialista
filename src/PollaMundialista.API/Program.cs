using PollaMundialista.API.Extensions;
using PollaMundialista.API.Middleware;
using PollaMundialista.Application;
using PollaMundialista.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerWithJwt();
builder.Services.AddCorsForAngular();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(CorsExtensions.AngularPolicyName);
app.UseAuthorization();
app.MapControllers();

app.Run();

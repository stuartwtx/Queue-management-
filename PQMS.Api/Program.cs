using Microsoft.EntityFrameworkCore;
using PQMS.Api.Data;
using PQMS.Api.Hubs;
using PQMS.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<QueueDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("QueueDatabase")));

builder.Services.AddSignalR();
builder.Services.AddScoped<IQueueService, QueueService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("DisplayClients", policy =>
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed(_ => true));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<QueueDbContext>();
    db.Database.EnsureCreated();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("DisplayClients");

app.MapControllers();
app.MapHub<QueueHub>("/hubs/queue");

app.Run();

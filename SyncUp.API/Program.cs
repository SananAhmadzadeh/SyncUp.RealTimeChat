using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SyncUp.API.Hubs;
using SyncUp.Business.Services.Abstract;
using SyncUp.Business.Services.Concrete;
using SyncUp.DataAccess.EfCore;
using SyncUp.Entities.Concrete;

var builder = WebApplication.CreateBuilder(args);

// 1. Connection String və DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SyncUpDbContext>(options => options.UseSqlServer(connectionString));

// 2. Identity Konfiqurasiyası
builder.Services.AddIdentityCore<AppUser>()
    .AddEntityFrameworkStores<SyncUpDbContext>();

// 3. Biznes Servis və SignalR
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddSignalR();

// 4. CORS Ayarı
builder.Services.AddCors(options =>
{
    options.AddPolicy("SignalRPolicy", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500", "https://localhost:7144", "http://localhost:5158")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// 5. Seed Data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SyncUpDbContext>();
    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new AppUser { Id = "6c8b9a32-1234-4567-abcd-ef1234567890", UserName = "ali", FullName = "Əli Məmmədov", Email = "ali@test.com" },
            new AppUser { Id = "9f8e7d6c-5678-1234-bcde-f0123456789a", UserName = "veli", FullName = "Vəli Əliyev", Email = "veli@test.com" }
        );
        db.SaveChanges();
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("SignalRPolicy");

// 6. SignalR Hub
app.MapHub<ChatHub>("/chathub").RequireCors("SignalRPolicy");

// 7. Köhnə Mesajları Gətirən API Endpoint
app.MapGet("/api/messages", async ([FromServices] IMessageService service) =>
{
    var messages = await service.GetLastMessagesAsync();
    return messages.Select(m => new {
        User = m.Sender?.FullName ?? "Anonim",
        Text = m.Text,
        Timestamp = m.Timestamp.AddHours(4).ToString("HH:mm")
    }).ToList();
}).RequireCors("SignalRPolicy");

app.Run();

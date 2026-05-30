using Microsoft.EntityFrameworkCore;
using SyncUp.Business.Services.Abstract;
using SyncUp.DataAccess.EfCore;
using SyncUp.Entities.Concrete;

namespace SyncUp.Business.Services.Concrete;

public class MessageService : IMessageService
{
    private readonly SyncUpDbContext _context;

    public MessageService(SyncUpDbContext context)
    {
        _context = context;
    }

    public async Task<Message> SaveMessageAsync(string senderId, string text)
    {
        var message = new Message
        {
            SenderId = senderId,
            Text = text,
            Timestamp = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        // Göndərənin adını UI-da göstərmək üçün User datasını da birlikdə yükləyirik
        await _context.Entry(message).Reference(m => m.Sender).LoadAsync();

        return message;
    }

    public async Task<List<Message>> GetLastMessagesAsync(int count = 50)
    {
        return await _context.Messages
            .Include(m => m.Sender) // İstifadəçi məlumatlarını da gətir
            .OrderBy(m => m.Timestamp)
            .Take(count)
            .ToListAsync();
    }
}

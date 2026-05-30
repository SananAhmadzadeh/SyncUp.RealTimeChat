using SyncUp.Entities.Concrete;

namespace SyncUp.Business.Services.Abstract;

public interface IMessageService
{
    Task<Message> SaveMessageAsync(string senderId, string text);
    Task<List<Message>> GetLastMessagesAsync(int count = 50);
}

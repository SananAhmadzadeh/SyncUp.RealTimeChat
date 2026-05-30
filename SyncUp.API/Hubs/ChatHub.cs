using Microsoft.AspNetCore.SignalR;
using SyncUp.Business.Services.Abstract;

namespace SyncUp.API.Hubs;

public class ChatHub : Hub
{
    private readonly IMessageService _messageService;

    public ChatHub(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public async Task SendMessage(string senderId, string text)
    {
        try
        {
            // 1. Biznes məntiqi ilə bazaya yazırıq
            var savedMsg = await _messageService.SaveMessageAsync(senderId, text);

            if (savedMsg == null)
            {
                throw new Exception("Mesaj bazaya qeyd edilə bilmədi.");
            }

            // 2. Zaman formatı (Baza strukturuna uyğun tənzimləyin)
            // Əgər bazada UTC saxlanılırsa AddHours(4) saxlayın, local vaxtdırsa silin
            var messageTime = savedMsg.Timestamp; 
            // var messageTime = savedMsg.Timestamp.AddHours(4); 
            var formattedTime = messageTime.ToString("HH:mm");

            // 3. İstifadəçi adını təyin edirik
            string displayName = savedMsg.Sender?.FullName ?? "Anonim İstifadəçi";

            // 4. Qoşulmuş bütün brauzerlərə anlıq mesajı çatdırırıq
            await Clients.All.SendAsync("ReceiveMessage", displayName, savedMsg.Text, formattedTime);
        }
        catch (Exception ex)
        {
            // Konsolda backend xətasını görmək üçün
            Console.WriteLine($"[SignalR Hub Error]: {ex.Message}");
            
            // Sırf test xətrinə, baza çöksə belə UI-da mesajın getdiyini görmək istəyirsinizsə:
            // await Clients.All.SendAsync("ReceiveMessage", "Test İstifadəçisi", text, DateTime.Now.ToString("HH:mm"));
            
            throw; 
        }
    }
}

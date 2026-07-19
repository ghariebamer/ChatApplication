using ChatApplication.Models;
using Microsoft.AspNetCore.SignalR;
namespace ChatApplication.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatDbContext dbContext;

       public  ChatHub(ChatDbContext dbContext):base()
        {
            this.dbContext = dbContext;
        }

        public void SendMessage(string user, string message)
        {
            // save the message to the database or perform any other necessary operations
            // For example, you could use Entity Framework to save the message to a database
            dbContext.ChatMessages.Add(new ChatMessage { UserName = user, Message = message,CreatedBy=user });
            dbContext.SaveChanges();
            //Broadcast the message to all connected clients
            Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}

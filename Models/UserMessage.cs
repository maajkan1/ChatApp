using System.Threading.Channels;

namespace ChatApp.Models;

public class UserMessage : Message
{
   public string? MessageText { get; set; }
   public string? ChannelName { get; set; }

   public UserMessage()
    {
        
    }

    public UserMessage(string messageText, User name, string channelName)
    {
        Username = name.Username;
        MessageText = messageText;
        Timestamp = DateTime.Now;
        ChannelName = channelName;
    }
}
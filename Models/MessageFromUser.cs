namespace ChatApp.Models;

public class MessageFromUser : Message
{
    public static List<UserMessage> Messages = [];
    public static List<UserEvents> UserEvents = [];
    
    public MessageFromUser()
    {
        Messages = new List<UserMessage>();
        UserEvents = new List<UserEvents>();
    }
    
    public static List<string> GetMessageHistoryByChannel(int numberOfMessages, string channelName)
    {
        var messages  = Messages.Where(x => x.ChannelName == channelName)
            .Select(x => $"{x.Timestamp:HH:mm} {x.Username}: {x.MessageText}")
            .Take(numberOfMessages)
            .ToList();
        return messages;
    }
}
    

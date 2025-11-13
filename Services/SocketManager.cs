using ChatApp.Models;

namespace ChatApp;
using SocketIOClient;
public class SocketManager
{
    private static SocketIO _client;
    private static readonly string Path = "/sys25d";
    public static string? CurrentChannel { get; set; }

    public static async Task Connect(User user)
    {
        _client = new SocketIO("wss://api.leetcode.se", new SocketIOOptions
        {
            Path = Path
        });
        
        _client.On(user.Username, async response =>
        {
            if (CurrentChannel != user.Username)
            {
                var receivedMessage = response.GetValue<UserMessage>();
                receivedMessage.ChannelName = user.Username;
                MessageFromUser.Messages.Add(receivedMessage);
                Console.WriteLine("You have a new direct message");
                Console.WriteLine($"Type /join {user.Username} to see it.");
            }
            else
            {
                var receivedMessageInChat = response.GetValue<UserMessage>();
                receivedMessageInChat.ChannelName = user.Username;
                MessageFromUser.Messages.Add(receivedMessageInChat);
                await DisplayMessages(CurrentChannel);
            } 
        });
        
        _client.OnConnected += (sender, args) =>
        {
            Console.WriteLine("Connected to server");
            Console.WriteLine("Loading...");
            Thread.Sleep(1000);
        };
        
        _client.OnDisconnected += (sender, args) =>
        {
            Console.WriteLine($"You disconnected from server...");
        };
        
        await  _client.ConnectAsync();
        await Task.Delay(200);
    }
    public static async Task Send(string currentChannel, UserMessage message)
    {
        await _client.EmitAsync(currentChannel, message);
        message.ChannelName = currentChannel;
        MessageFromUser.Messages.Add(message);
    }

    public static async Task ChannelConnect(string channelName, User user)
    {
        _client.On($"{channelName}.systemevents", async response =>
        {
            var userJoined = response.GetValue<UserEvents>();
            Console.WriteLine($"{userJoined.Timestamp:HH:mm} {userJoined.Username}: {userJoined.Status}");
            Thread.Sleep(5000);
            await DisplayMessages(channelName);
        });
        
        _client.On(channelName, async response =>
        {
            var receivedMessage = response.GetValue<UserMessage>();
            receivedMessage.ChannelName = channelName;
            MessageFromUser.Messages.Add(receivedMessage);
            await DisplayMessages(channelName);
        });
        
        await _client.EmitAsync($"{channelName}.systemevents", new UserEvents
        {
            Status = "Joined",
            Timestamp = DateTime.Now,
            Username = $"{user.Username}"
        });
    }
    
    public static async Task ChannelDisconnect(string channelName, User user)
    {
        if (CurrentChannel == null)
        {
            Console.WriteLine("The socket client is not connected.");
            return;
        }
        
        await _client.EmitAsync($"{channelName}.systemevents", new UserEvents
        {
            Status = $"Disconnected",
            Timestamp = DateTime.Now,
            Username = $"{user.Username}"
        });
        
        _client.Off($"{channelName}.systemevents");
        _client.Off(channelName);
        Console.WriteLine($"You disconnected from {channelName}...");
        CurrentChannel = null;
    }
    
    public static async Task DisplayMessages(string channelName)
    {
        int width = 100;
        string border = new string('═', width);

        Console.Clear();
        Console.WriteLine($"╔{border}╗");
        Console.WriteLine($"║{($" Channel: {channelName}").PadRight(width)}║");
        Console.WriteLine($"║{(" Commands: /join <channel> ║ /leave <channel> ║ /history ║ /dm <user> <text> ║ /exit ")
            .PadRight(width)}║");
        Console.WriteLine($"╠{border}╣");
        
        var filteredMessages = MessageFromUser.Messages
            .Where(m => m.ChannelName ==  channelName)
            .TakeLast(10);
        
        foreach (var messages in filteredMessages)
        {
            string formatted = $"{messages.Timestamp:HH:mm} {messages.Username}: {messages.MessageText}";
            if (formatted.Length <= width)
            {
                Console.WriteLine($"║{formatted.PadRight(width)}║");
            }
        }
        Console.WriteLine($"╚{border}╝");
        Console.Write(" > ");
    }

    public static async Task ShutDown(User user)
    { 
        if (_client.Connected)
        {
            await ChannelDisconnect(CurrentChannel, user);
            Thread.Sleep(2000);
            await _client.DisconnectAsync();
            Thread.Sleep(2000);
            _client.Dispose();
        }
        Console.WriteLine("Client shutting down...");
        Thread.Sleep(2000);
    }
}
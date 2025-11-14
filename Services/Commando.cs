using System.Net.Sockets;

namespace ChatApp;
using Models;

public class Commando
{
    public static async Task UserCommands(string input, User user)
    {

        if (input.StartsWith("/leave ") && !input.StartsWith($"/leave {user.Username}"))
        {
            JsonHandler.SaveHistory();
            var leaveChannel = input.Substring(7).Trim();
            await SocketManager.ChannelDisconnect(leaveChannel, user);
            SocketManager.CurrentChannel = null;
            return;
        }
        
        if (input.StartsWith("/join ") && !input.StartsWith($"/join {user.Username}"))
        {
            if (SocketManager.CurrentChannel != null && input.StartsWith($"/join {user.Username}"))
            {
                Console.WriteLine($"Leave {SocketManager.CurrentChannel} before you join {user.Username} channel.");
                return;
            }
            
            var joinChannel = input.Substring(6).Trim();
            await SocketManager.ChannelConnect(joinChannel, user);
            SocketManager.CurrentChannel = joinChannel;
            await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
        }

        if (input.StartsWith("/history"))
        {
            Console.Clear();
            Console.WriteLine("What channel would you like to see the history on?");
            var channel = ConsoleUtils.ReadString();

            Console.WriteLine("And how many messages?");
            var numberOfMessages = ConsoleUtils.ReadInt();

            var result = MessageFromUser.GetMessageHistoryByChannel(numberOfMessages, channel);
            

            Console.WriteLine($"=====HISTORY IN ROOM: {channel}========");
            if (result.Count == 0)
            {
                Console.WriteLine($"{channel} was empty, are you sure you wrote the right channel?");
            }
    
            foreach (var message in result)
                Console.WriteLine(message);
        }
        if (input.StartsWith("/exit"))
        {
            JsonHandler.SaveHistory();
            await SocketManager.ShutDown(user);
            User.IsRunning = false;
        }
    }

    public static async Task DirectMessages(string input, User user)
    {
        if (input.StartsWith($"/join {user.Username}"))
        {
            if (SocketManager.CurrentChannel != null && input.StartsWith($"/join {user.Username}"))
            {
                Console.WriteLine($"Leave {SocketManager.CurrentChannel} before you join {user.Username} channel.");
                return;
            }
            
            SocketManager.CurrentChannel = $"{user.Username}";
            await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
            return;
        }
        
        if (input.StartsWith("/dm "))
        {
            if (SocketManager.CurrentChannel != null)
            {
                Console.WriteLine("You need to leave a channel before DMing someone.");
                return;
            }
            var whisperUser = input.Substring(4).Trim();
            string[] split = whisperUser.Split(' ', 2);
            var userS = split[0];
            var messageS  = split[1];
            
            await SocketManager.ChannelConnect(userS, user);
            SocketManager.CurrentChannel = userS;
            var message = new UserMessage(messageS, user, SocketManager.CurrentChannel);
            await SocketManager.Send(userS, message);
            await SocketManager.DisplayMessages(userS);
        }
        
        if (input.StartsWith($"/leave ${user.Username}"))
        {
            JsonHandler.SaveHistory();
            SocketManager.CurrentChannel = null;
            await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
        }
    }
}

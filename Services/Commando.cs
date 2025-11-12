using System.Net.Sockets;

namespace ChatApp;
using Models;

public class Commando
{
    public static async Task UserCommands(string input, User user)
    {

        if (input.StartsWith("/leave "))
        {
            JsonHandler.SaveHistory();
            var leaveChannel = input.Substring(7).Trim();
            await SocketManager.ChannelDisconnect(leaveChannel, user);
            SocketManager.CurrentChannel = null;
            Console.Clear();
            return;
        }

        if (input.StartsWith("/join "))
        {
            var joinChannel = input.Substring(6).Trim();
            await SocketManager.ChannelConnect(joinChannel, user);
            SocketManager.CurrentChannel = joinChannel;
            Console.Clear();
            await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
        }

        if (input.StartsWith("/help"))
        {
            Console.Write($"Press any key to continue");
            Console.SetCursorPosition(25, Console.CursorTop);
            Console.ReadKey();
            Console.Clear();
            if (SocketManager.CurrentChannel != null)
            {
                await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
            }
        }

        if (input.StartsWith("/history"))
        {
            Console.Clear();
            Console.WriteLine("What channel would you like to see the history on?");
            var channel = ConsoleUtils.ReadString();

            Console.WriteLine("And how many messages?");
            var numberOfMessages = ConsoleUtils.ReadInt();

            var result = MessageFromUser.GetMessageHistoryByChannel(numberOfMessages, channel);
            Console.Clear();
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
        
        if (input.StartsWith("/dm "))
        {
            var whisperUser = input.Substring(4).Trim();
            string[] split = whisperUser.Split(' ', 2);
            var userS = split[0];
            var messageS  = split[1];
            
            await SocketManager.ChannelConnect(userS, user);
            var message = new UserMessage(messageS, user, SocketManager.CurrentChannel);
            await SocketManager.Send(userS, message);
        }
    }
}

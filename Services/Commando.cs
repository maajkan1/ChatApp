using System.Net.Sockets;

namespace ChatApp;
using Models;

public class Commando
{
    public static async Task UserCommands(string input, User user)
    {
        
        if (input.StartsWith("/leave "))
        {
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
    }
}
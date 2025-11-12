namespace ChatApp;
using Models;

public class Commando
{
    public static void UserCommands(string input, User user)
    {
        if (input.StartsWith("/leave "))
        {
            var leaveChannel = input.Substring(7).Trim();
            SocketManager.ChannelDisconnect(leaveChannel, user);
            SocketManager.CurrentChannel = null;
            return;
        }
            
        if (input.StartsWith("/join "))
        {
            var joinChannel = input.Substring(6).Trim();
            SocketManager.ChannelConnect(joinChannel, user);
            SocketManager.CurrentChannel = joinChannel;
        }
            
        if (input.StartsWith("/help"))
        {
            Console.Write($"Press any key to continue");
            Console.SetCursorPosition(25, Console.CursorTop);
            Console.ReadKey();
        }
    }
}
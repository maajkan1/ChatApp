using System.Net.Sockets;
using ChatApp.Models;

namespace ChatApp;
using SocketIOClient;
using System;

class Program
{
    // ws är protokollet för Web Socket (som http)
    // wss är samma som https, alltså TLS/SSL(krypterar trafiken mellan klient och server) aktiverad.

    /*
     * Händelser/Events skickas mellan klienten och servern.
     * Varje event har ett eventName och data-innehåll
     */

    static async Task Main(string[] args)
    {
        Console.CursorTop++;
        JsonHandler.LoadHistory();
        Console.Write("Enter your name: ");
        // var nameInput = Console.ReadLine();
        var newUser = new User(ConsoleUtils.ReadString());
        
        Console.Write("Enter channel you wanna join: ");
        SocketManager.CurrentChannel = ConsoleUtils.ReadString();
        
        await SocketManager.Connect(newUser);
        await SocketManager.ChannelConnect(SocketManager.CurrentChannel, newUser);
        await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
        
        while (User.IsRunning)
        {
            if (SocketManager.CurrentChannel == null)
            {
                Console.WriteLine("Type /join channelName to chat");
            }
            var input = ConsoleUtils.ReadString();
            if (input.StartsWith('/'))
            {
               await Commando.UserCommands(input, newUser);
                continue;
            }  
            if (!input.StartsWith('/') && SocketManager.CurrentChannel == null)
            {
                Console.Clear();
                Console.WriteLine("Type /help for more commands.");
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
                continue;
            }
            
            if (SocketManager.CurrentChannel != null)
            {
                var message = new UserMessage(input, newUser, SocketManager.CurrentChannel);
                await SocketManager.Send(SocketManager.CurrentChannel, message);
            }

            await SocketManager.DisplayMessages(SocketManager.CurrentChannel);
        }
    }
}
    
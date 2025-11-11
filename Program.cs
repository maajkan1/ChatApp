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
        Console.Write("Enter your name: ");
        // var nameInput = Console.ReadLine();
        var newUser = new User(Console.ReadLine());
        
        Console.Write("Enter channel you wanna join: ");
        var channelInput = Console.ReadLine();
        
        await SocketManager.Connect();
        await SocketManager.ChannelConnect(channelInput, newUser);
        SocketManager.DisplayMessages(channelInput);
        while (true)
        {
            var input = Console.ReadLine();
            var message = new UserMessage(input, newUser);
            await SocketManager.Send(channelInput, message);
            await SocketManager.DisplayMessages(channelInput);
        }
    }
}
    
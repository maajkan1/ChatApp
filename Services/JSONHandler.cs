using System.Text.Json;
using ChatApp.Models;

namespace ChatApp;

public static class JsonHandler
{
    private static readonly string FileName = "messageHistory.json";
    
    public static void SaveHistory()
    {
        try
        {
            string historyToJson = JsonSerializer.Serialize(MessageFromUser.Messages, new JsonSerializerOptions());
            //File is created if no file exists.
            File.WriteAllText(FileName, historyToJson);
            Console.WriteLine($"History saved to: {FileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving: {ex.Message}");
        }
    }
    
    public static void LoadHistory()
    {
        if (!File.Exists(FileName))
        {
            Console.WriteLine("No file was found.");
            return;
        }

        try
        {
            string jsonToHistory = File.ReadAllText(FileName);
            
            var loadedMessages = JsonSerializer.Deserialize<List<UserMessage>>(jsonToHistory);

            if (loadedMessages != null)
            {
                MessageFromUser.Messages.Clear();
                MessageFromUser.Messages.AddRange(loadedMessages);
                Console.WriteLine($"Loaded. There is: {MessageFromUser.Messages.Count} messages.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error with loading {ex.Message}");
            MessageFromUser.Messages.Clear();
        }
    }
}
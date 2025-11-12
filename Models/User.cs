namespace ChatApp.Models;

public class User
{
    public string? Username { get; set; }
    public static bool IsRunning = true;

    public User(string name)
    {
        Username = name;
    }
}
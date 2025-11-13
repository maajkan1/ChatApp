namespace ChatApp.Interface;

public interface IMessage
{
    DateTime Timestamp { get; set; }
    string Username { get; set; }
}
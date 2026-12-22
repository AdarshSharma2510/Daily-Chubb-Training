interface Notification
{
    void send(string message);
}

class EmailNotification : Notification
{
    public void send(string message)
    {
        Console.WriteLine($"Email Sent : {message}");
    }
}

class SmsNotification : Notification
{
    public void send(string message)
    {
        Console.WriteLine($"Sms Sent : {message}");
    }
}

class WhatsappNotification : Notification
{
    public void send(string message)
    {
        Console.WriteLine($"Whatsapp Sent : {message}");
    }
}
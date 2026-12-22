class Program
{
    public static void Main(string[] args)
    {
        Notification noti;

        noti = new EmailNotification();
        noti.send("Hello Email");

        noti = new SmsNotification();
        noti.send("Hello SMS");

        noti = new WhatsappNotification();
        noti.send("Hello Whatsapp");
    }
}
class TemperatureSensor
{
    public int temperature;
    public event Action<int> TemperatureExceeded;
    public void UpdateTemperature(int newTemp)
    {
        temperature = newTemp;
        Console.WriteLine($"temperature updated to : {temperature}");
        if (temperature > 40)
        {
            TemperatureExceeded?.Invoke(temperature);
        }
    }
}

public class Program
{
    public static void SendAlert(int temperature)
    {
        Console.WriteLine("Alert sent");
    }
    public static void Log(int temperature)
    {
        Console.WriteLine("Logged");
    }

    public static void Maint()
    {
        TemperatureSensor sensor = new TemperatureSensor();

        sensor.TemperatureExceeded += SendAlert;
        sensor.TemperatureExceeded += Log;

        sensor.UpdateTemperature(30);
        sensor.UpdateTemperature(38);
        sensor.UpdateTemperature(42);
        sensor.UpdateTemperature(45);

        Console.WriteLine("\nUnsubscribing SendAlert...\n");
        sensor.TemperatureExceeded -= SendAlert;

        sensor.UpdateTemperature(50);
    }
}
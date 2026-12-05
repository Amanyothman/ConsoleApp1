using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false);
builder.Configuration.AddUserSecrets<Program>(optional: true);


var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>()!;

Console.WriteLine($"Environment: {appSettings.EnvironmentName}");
Console.WriteLine($"Greeting: {appSettings.Greeting}");
Console.WriteLine($"Password: {appSettings.Password}");
Console.WriteLine($"Max Number: {appSettings.MaxNumber}");

var p = new Person();
p.Id = 100;
p.Age = 30;
p.Name = "Alice";

Console.WriteLine($"Person: Id={p.Id}, Name={p.Name}, Age={p.Age}");
public sealed class AppSettings
{
    public string Password { get; set; } = string.Empty;
    public string EnvironmentName { get; set; } = string.Empty;
    public string Greeting { get; set; } = string.Empty;
    public int MaxNumber { get; set; }
}


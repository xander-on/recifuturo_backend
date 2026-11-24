using System.Text.Json;

namespace Api.Modules.Shared.Application.Helpers;

public static class ConsoleHelper
{
    public static void Print(object print)
    {
        var json = JsonSerializer.Serialize(
            print,
            new JsonSerializerOptions { WriteIndented = true }
        );

        Console.WriteLine(json);
    }
    
}

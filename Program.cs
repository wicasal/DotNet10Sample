using System;
using System.Net.Http;
using System.Threading.Tasks;

// Example program demonstrating new C# features that may be part of .NET 10.
// Note: As of this example, .NET 10 is hypothetical, so we include async Main and pattern matching improvements.
public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Bienvenido a .NET 10! Esta aplicación demuestra características modernas de C#.");

        // Uso de HttpClient con la instrucción using para liberar recursos automáticamente.
        using HttpClient client = new HttpClient();

        try
        {
            // Realiza una solicitud HTTP asíncrona para obtener contenido de ejemplo.
            string content = await client.GetStringAsync("https://www.example.com");
            Console.WriteLine($"Contenido recuperado: {content.Substring(0, Math.Min(50, content.Length))}...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Se produjo un error al recuperar contenido: {ex.Message}");
        }

        // Ejemplo de pattern matching mejorado.
        object value = args.Length;
        string description = value switch
        {
            int n when n == 0 => "No se proporcionaron argumentos.",
            int n => $"Se proporcionaron {n} argumentos.",
            _ => "Valor desconocido"
        };
        Console.WriteLine(description);

        Console.WriteLine("¡Aplicación finalizada correctamente!");
    }
}

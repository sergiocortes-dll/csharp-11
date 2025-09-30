using csharp_11.Interfaces;

namespace csharp_11.Models;

public class Pato : IVolar, ICorrer
{
    public void Volar()
    {
        Console.WriteLine("El pato está volando.");
    }

    public void Correr()
    {
        Console.WriteLine("El pato está corriendo");
    }
}
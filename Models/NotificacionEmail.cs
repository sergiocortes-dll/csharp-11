using csharp_11.Interfaces;

namespace csharp_11.Models;

public class NotificacionEmail : INotificacion
{
    public void enviarMensaje(string mensaje)
    {
        Console.WriteLine($"Enviando \"{mensaje}\" por email.");
    }
}
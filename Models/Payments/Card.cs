using csharp_11.Interfaces.Payments;

namespace csharp_11.Models.Payments;

public class Card : IPayment
{
    public void enviarDinero(string to, decimal amount)
    {
        double percent = 0.1;
        double result = (double)amount - ((double)amount * percent);
        Console.WriteLine($"Se envio el dinero a \"{to}\" por un total de ${result:F2} despues de impuestos.");
    }
}
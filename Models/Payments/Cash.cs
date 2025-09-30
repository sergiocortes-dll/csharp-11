using csharp_11.Interfaces.Payments;

namespace csharp_11.Models.Payments;

public class Cash : IPayment
{
    public void enviarDinero(string to, decimal amount)
    {
        Console.WriteLine($"Le pagaste ${amount:F} a \"{to}\"");
    }
}
namespace csharp_11.Interfaces.Payments;

public interface IPayment
{
    public void enviarDinero(string to, decimal amount);
}
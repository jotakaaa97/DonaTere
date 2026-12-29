namespace PedidosDonaTere.Client.Services;


public class ApiException : Exception
{
    public ApiException(string mensaje) : base(mensaje) { }
}

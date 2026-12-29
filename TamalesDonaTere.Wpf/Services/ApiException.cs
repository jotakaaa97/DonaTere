namespace TamalesDonaTere.Wpf.Services;


public class ApiException : Exception
{
    public ApiException(string mensaje) : base(mensaje) { }
}

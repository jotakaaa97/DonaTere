namespace PedidosDonaTere.Client;

public static class ApiConfig
{
    // Para un celular físico: escribir aquí la IP de la computadora, ej. "192.168.1.50"
    private const string IpComputadora = "";

    public static string BaseUrl
    {
        get
        {
            if (IpComputadora != "") return $"http://{IpComputadora}:5080/";
#if ANDROID
            return "http://10.0.2.2:5080/";   // emulador de Android
#else
            return "http://localhost:5080/";
#endif
        }
    }
}

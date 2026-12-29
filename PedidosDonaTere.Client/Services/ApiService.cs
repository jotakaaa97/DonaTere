using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.Services;


public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

 
    public Task<List<CategoriaDTO>> GetCategorias() =>
        GetAsync<List<CategoriaDTO>>("api/categorias");

    public Task<List<ProductoDTO>> GetProductos(int? categoriaId = null, bool? disponible = null)
    {
        var filtros = new List<string>();
        if (categoriaId.HasValue) filtros.Add($"categoriaId={categoriaId.Value}");
        if (disponible.HasValue) filtros.Add($"disponible={disponible.Value.ToString().ToLower()}");
        return GetAsync<List<ProductoDTO>>("api/productos" + Query(filtros));
    }

    public Task<List<ClienteDTO>> GetClientes(string? nombre = null)
    {
        var filtros = new List<string>();
        if (!string.IsNullOrWhiteSpace(nombre)) filtros.Add($"nombre={Uri.EscapeDataString(nombre.Trim())}");
        return GetAsync<List<ClienteDTO>>("api/clientes" + Query(filtros));
    }

    public Task<List<PedidoDTO>> GetPedidos(DateTime? fechaEntrega = null, string? estado = null, bool? pagado = null)
    {
        var filtros = new List<string>();
        if (fechaEntrega.HasValue) filtros.Add($"fechaEntrega={fechaEntrega.Value:yyyy-MM-dd}");
        if (!string.IsNullOrWhiteSpace(estado)) filtros.Add($"estado={Uri.EscapeDataString(estado)}");
        if (pagado.HasValue) filtros.Add($"pagado={pagado.Value.ToString().ToLower()}");
        return GetAsync<List<PedidoDTO>>("api/pedidos" + Query(filtros));
    }

  
    public Task<PedidosPendientesDTO> GetPendientes(DateTime fecha) =>
        GetAsync<PedidosPendientesDTO>($"api/reportes/pendientes?fecha={fecha:yyyy-MM-dd}");

    public Task<List<ProductoCantidadDTO>> GetProductosMasPedidos(int top = 10) =>
        GetAsync<List<ProductoCantidadDTO>>($"api/reportes/productos-mas-pedidos?top={top}");

    public Task<VentasMesDTO> GetVentasMes(int anio, int mes) =>
        GetAsync<VentasMesDTO>($"api/reportes/ventas-mes?anio={anio}&mes={mes}");

    private static string Query(List<string> filtros) =>
        filtros.Count == 0 ? string.Empty : "?" + string.Join("&", filtros);

    private async Task<T> GetAsync<T>(string url)
    {
        var respuesta = await _http.GetAsync(url);
        await Validar(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }


    private static async Task Validar(HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode) return;

        var mensaje = respuesta.StatusCode == HttpStatusCode.NotFound
            ? "No se encontró el registro solicitado."
            : $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";

        try
        {
            var cuerpo = await respuesta.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(cuerpo))
            {
                using var documento = JsonDocument.Parse(cuerpo);
                var raiz = documento.RootElement;

                if (raiz.ValueKind == JsonValueKind.Array)
                {
                    var errores = raiz.EnumerateArray()
                        .Where(e => e.ValueKind == JsonValueKind.String)
                        .Select(e => e.GetString())
                        .ToList();

                    if (errores.Count > 0)
                        mensaje = string.Join(" ", errores);
                }
                else if (raiz.ValueKind == JsonValueKind.Object &&
                         raiz.TryGetProperty("title", out var titulo) &&
                         titulo.ValueKind == JsonValueKind.String)
                {
                    mensaje = titulo.GetString() ?? mensaje;
                }
            }
        }
        catch
        {
            
        }

        throw new ApiException(mensaje);
    }
}

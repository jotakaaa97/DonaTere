using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.Services;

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

    public Task<CategoriaDTO> CrearCategoria(CreateCategoriaDTO dto) =>
        PostAsync<CategoriaDTO>("api/categorias", dto);

    public Task<CategoriaDTO> EditarCategoria(int id, EditCategoriaDTO dto) =>
        PutAsync<CategoriaDTO>($"api/categorias/{id}", dto);

    public Task EliminarCategoria(int id) =>
        DeleteAsync($"api/categorias/{id}");

  
    public Task<List<ProductoDTO>> GetProductos(int? categoriaId = null, bool? disponible = null)
    {
        var filtros = new List<string>();
        if (categoriaId.HasValue) filtros.Add($"categoriaId={categoriaId.Value}");
        if (disponible.HasValue) filtros.Add($"disponible={disponible.Value.ToString().ToLower()}");
        return GetAsync<List<ProductoDTO>>("api/productos" + Query(filtros));
    }

    public Task<ProductoDTO> CrearProducto(CreateProductoDTO dto) =>
        PostAsync<ProductoDTO>("api/productos", dto);

    public Task<ProductoDTO> EditarProducto(int id, EditProductoDTO dto) =>
        PutAsync<ProductoDTO>($"api/productos/{id}", dto);

    public Task<ProductoDTO> SetDisponibilidad(int id, bool disponible) =>
        PutAsync<ProductoDTO>($"api/productos/{id}/disponibilidad",
            new CambiarDisponibilidadDTO { Id = id, Disponible = disponible });

    public Task EliminarProducto(int id) =>
        DeleteAsync($"api/productos/{id}");

    
    public Task<List<ClienteDTO>> GetClientes(string? nombre = null)
    {
        var filtros = new List<string>();
        if (!string.IsNullOrWhiteSpace(nombre)) filtros.Add($"nombre={Uri.EscapeDataString(nombre.Trim())}");
        return GetAsync<List<ClienteDTO>>("api/clientes" + Query(filtros));
    }

    public Task<ClienteDTO> CrearCliente(CreateClienteDTO dto) =>
        PostAsync<ClienteDTO>("api/clientes", dto);

    public Task<ClienteDTO> EditarCliente(int id, EditClienteDTO dto) =>
        PutAsync<ClienteDTO>($"api/clientes/{id}", dto);

    public Task EliminarCliente(int id) =>
        DeleteAsync($"api/clientes/{id}");

 
    public Task<List<PedidoDTO>> GetPedidos(DateTime? fechaEntrega = null, string? estado = null, bool? pagado = null)
    {
        var filtros = new List<string>();
        if (fechaEntrega.HasValue) filtros.Add($"fechaEntrega={fechaEntrega.Value:yyyy-MM-dd}");
        if (!string.IsNullOrWhiteSpace(estado)) filtros.Add($"estado={Uri.EscapeDataString(estado)}");
        if (pagado.HasValue) filtros.Add($"pagado={pagado.Value.ToString().ToLower()}");
        return GetAsync<List<PedidoDTO>>("api/pedidos" + Query(filtros));
    }

    public Task<PedidoDTO> CrearPedido(CreatePedidoDTO dto) =>
        PostAsync<PedidoDTO>("api/pedidos", dto);

    public Task<PedidoDTO> SetPago(int id, bool pagado) =>
        PutAsync<PedidoDTO>($"api/pedidos/{id}/pago", new CambiarPagoDTO { Id = id, Pagado = pagado });

    public Task<PedidoDTO> SetEstado(int id, string estado) =>
        PutAsync<PedidoDTO>($"api/pedidos/{id}/estado", new CambiarEstadoDTO { Id = id, Estado = estado });

    // ---------- Reportes ----------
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

    private async Task<T> PostAsync<T>(string url, object cuerpo)
    {
        var respuesta = await _http.PostAsJsonAsync(url, cuerpo);
        await Validar(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task<T> PutAsync<T>(string url, object cuerpo)
    {
        var respuesta = await _http.PutAsJsonAsync(url, cuerpo);
        await Validar(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task DeleteAsync(string url)
    {
        var respuesta = await _http.DeleteAsync(url);
        await Validar(respuesta);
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

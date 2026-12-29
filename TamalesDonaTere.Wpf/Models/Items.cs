using System.ComponentModel;
using System.Globalization;
using TamalesDonaTere.Wpf.Infrastructure;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.Models;

public static class Formato
{
    public static readonly CultureInfo Mx = CultureInfo.GetCultureInfo("es-MX");
    public static string Dinero(decimal valor) => valor.ToString("C2", Mx);
}

public record DetalleItem(int Cantidad, string Producto, string SubtotalTexto);

public class PedidoItem
{
    private readonly PedidoDTO _d;
    public PedidoItem(PedidoDTO dto) => _d = dto;

    public int Id => _d.Id;
    public string ClienteNombre => _d.ClienteNombre;
    public string ClienteTelefono => _d.ClienteTelefono;
    public DateTime FechaEntrega => _d.FechaEntrega;
    public string FechaTexto => _d.FechaEntrega.ToString("ddd d MMM yyyy", Formato.Mx);
    public string TotalTexto => Formato.Dinero(_d.Total);
    public bool Pagado => _d.Pagado;
    public string PagoTexto => _d.Pagado ? "Pagado" : "Debe";
    public string Estado => _d.Estado;
    public List<DetalleItem> Detalles => _d.Detalles
        .Select(x => new DetalleItem(x.Cantidad, x.ProductoNombre, Formato.Dinero(x.Subtotal))).ToList();
    public string ResumenProductos => string.Join(", ", _d.Detalles.Select(x => $"{x.Cantidad} {x.ProductoNombre}"));
}

public class ProductoItem
{
    public ProductoItem(ProductoDTO dto) => Dto = dto;

    public ProductoDTO Dto { get; }
    public string Nombre => Dto.Nombre;
    public bool Disponible => Dto.Disponible;
    public string PrecioTexto => Formato.Dinero(Dto.Precio);
    public string TextoDisponibilidad => Dto.Disponible ? "Hay hoy" : "Se acabó";
}

public class GrupoProductos : List<ProductoItem>
{
    public GrupoProductos(string nombre, IEnumerable<ProductoItem> productos) : base(productos) => Nombre = nombre;
    public string Nombre { get; }

    public static IEnumerable<GrupoProductos> Agrupar(IEnumerable<ProductoDTO> productos) => productos
        .GroupBy(p => p.CategoriaNombre)
        .Select(g => new GrupoProductos(g.Key, g.Select(p => new ProductoItem(p))));
}

public class LineaItem : INotifyPropertyChanged
{
    private int _cantidad = 1;

    public event PropertyChangedEventHandler? PropertyChanged;

    public int ProductoId { get; init; }
    public string Producto { get; init; } = string.Empty;
    public decimal Precio { get; init; }
    public string PrecioTexto => Formato.Dinero(Precio);
    public string SubtotalTexto => Formato.Dinero(Precio * Cantidad);

    public int Cantidad
    {
        get => _cantidad;
        set
        {
            _cantidad = value;
          
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
        }
    }
}

public record VentasItem(int NumeroPedidos, string VendidoTexto, string CobradoTexto, string PorCobrarTexto);

public record MesItem(int Numero, string Nombre);

using System.Globalization;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.Models;

public class PedidoItem
{
    public PedidoItem(PedidoDTO dto) => Dto = dto;

    public PedidoDTO Dto { get; }
    public string Cliente => Dto.ClienteNombre;
    public string Numero => $"Pedido #{Dto.Id} · {Dto.Estado}";
    public string Total => Dto.Total.ToString("C2", CultureInfo.GetCultureInfo("es-MX"));
    public string Detalle => string.Join("\n", Dto.Detalles.Select(d => $"{d.Cantidad} x {d.ProductoNombre}"));
    public bool Pagado => Dto.Pagado;
    public string EstadoPago => Dto.Pagado ? "Pagado" : "Sin pagar";
}

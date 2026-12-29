using System.Globalization;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.Models;

public class ProductoItem
{
    public ProductoItem(ProductoDTO dto) => Dto = dto;

    public ProductoDTO Dto { get; }
    public string Nombre => Dto.Nombre;
    public string Precio => Dto.Precio.ToString("C2", CultureInfo.GetCultureInfo("es-MX"));
    public string Estado => Dto.Disponible ? "DISPONIBLE" : "NO DISPONIBLE";
}

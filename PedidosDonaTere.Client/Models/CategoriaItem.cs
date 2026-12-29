using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.Models;

public class CategoriaItem
{
    public CategoriaItem(CategoriaDTO dto, int cantidad) { Dto = dto; Cantidad = $"{cantidad} productos"; }

    public CategoriaDTO Dto { get; }
    public string Nombre => Dto.Nombre;
    public string Cantidad { get; }
}

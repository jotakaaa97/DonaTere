using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.ViewModels;

public class NuevoPedidoViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private ClienteDTO? _cliente;
    private DateTime _fecha = DateTime.Today.AddDays(1);
    private bool _pagado;

    public NuevoPedidoViewModel(ApiService api)
    {
        _api = api;
        AgregarProductoCommand = new RelayCommand(Agregar);
        MasCommand = new RelayCommand(p => { if (p is LineaItem l) { l.Cantidad++; Totales(); } });
        MenosCommand = new RelayCommand(p => { if (p is LineaItem { Cantidad: > 1 } l) { l.Cantidad--; Totales(); } });
        QuitarCommand = new RelayCommand(p => { if (p is LineaItem l) { Lineas.Remove(l); Totales(); } });
        LimpiarCommand = new RelayCommand(_ => Limpiar());
        GuardarCommand = new RelayCommand(GuardarAsync);
    }

    public ObservableCollection<ClienteDTO> Clientes { get; } = new();
    public ObservableCollection<GrupoProductos> Grupos { get; } = new();
    public ObservableCollection<LineaItem> Lineas { get; } = new();

    public ClienteDTO? ClienteSeleccionado { get => _cliente; set => Set(ref _cliente, value); }
    public DateTime FechaEntrega { get => _fecha; set => Set(ref _fecha, value); }
    public DateTime FechaMinima => DateTime.Today.AddDays(1);
    public bool Pagado { get => _pagado; set => Set(ref _pagado, value); }

    public string TotalTexto => Formato.Dinero(Lineas.Sum(l => l.Precio * l.Cantidad));
    public bool SinLineas => Lineas.Count == 0;
    public bool HayLineas => Lineas.Count > 0;

    public ICommand AgregarProductoCommand { get; }
    public ICommand MasCommand { get; }
    public ICommand MenosCommand { get; }
    public ICommand QuitarCommand { get; }
    public ICommand LimpiarCommand { get; }
    public ICommand GuardarCommand { get; }

    public override Task CargarAsync() => Ejecutar(async () =>
    {
        var id = ClienteSeleccionado?.Id;
        Llenar(Clientes, await _api.GetClientes());
        ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == id);
        Llenar(Grupos, GrupoProductos.Agrupar(await _api.GetProductos(disponible: true)));
    });

    private void Agregar(object? parametro)
    {
        if (parametro is not ProductoItem p) return;
        var linea = Lineas.FirstOrDefault(l => l.ProductoId == p.Dto.Id);
        if (linea != null) linea.Cantidad++;
        else Lineas.Add(new LineaItem { ProductoId = p.Dto.Id, Producto = p.Nombre, Precio = p.Dto.Precio });
        Mensaje = string.Empty;
        Totales();
    }

    private void Totales()
    {
        Avisar(nameof(TotalTexto));
        Avisar(nameof(SinLineas));
        Avisar(nameof(HayLineas));
    }

    private void Limpiar()
    {
        Lineas.Clear();
        ClienteSeleccionado = null;
        FechaEntrega = FechaMinima;
        Pagado = false;
        Mensaje = string.Empty;
        Totales();
    }

    private Task GuardarAsync() => Ejecutar(async () =>
    {
        if (ClienteSeleccionado == null) { Mensaje = "Elige el cliente del pedido."; return; }
        if (Lineas.Count == 0) { Mensaje = "Agrega al menos un producto."; return; }

        var pedido = await _api.CrearPedido(new CreatePedidoDTO
        {
            ClienteId = ClienteSeleccionado.Id,
            FechaEntrega = FechaEntrega.Date,
            Pagado = Pagado,
            Detalles = Lineas.Select(l => new CreateDetalleDTO { ProductoId = l.ProductoId, Cantidad = l.Cantidad }).ToList()
        });
        Limpiar();
        Mensaje = $"Pedido #{pedido.Id} guardado. Total: {Formato.Dinero(pedido.Total)}";
    });
}

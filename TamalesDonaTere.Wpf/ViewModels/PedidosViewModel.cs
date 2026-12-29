using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.ViewModels;

public class PedidosViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private PedidoItem? _seleccionado;
    private string _filtroEstado = "Todos";
    private bool _soloDeben, _usarFecha;
    private DateTime _fechaFiltro = DateTime.Today.AddDays(1);

    public PedidosViewModel(ApiService api)
    {
        _api = api;
        BuscarCommand = new RelayCommand(CargarAsync);
        CambiarPagoCommand = new RelayCommand(() => Cambiar(p => _api.SetPago(p.Id, !p.Pagado)));
        EntregarCommand = new RelayCommand(() => Cambiar(p => _api.SetEstado(p.Id, EstadoPedido.Entregado)));
        CancelarPedidoCommand = new RelayCommand(async () =>
        {
            if (Seleccionado is { } p && await Confirmar($"¿Cancelar el pedido de {p.ClienteNombre}?"))
                await Cambiar(x => _api.SetEstado(x.Id, EstadoPedido.Cancelado));
        });
    }

    public ObservableCollection<PedidoItem> Pedidos { get; } = new();
    public string[] Estados { get; } = { "Todos", EstadoPedido.Pendiente, EstadoPedido.Entregado, EstadoPedido.Cancelado };

    public string FiltroEstado { get => _filtroEstado; set => Set(ref _filtroEstado, value); }
    public bool SoloDeben { get => _soloDeben; set => Set(ref _soloDeben, value); }
    public bool UsarFecha { get => _usarFecha; set => Set(ref _usarFecha, value); }
    public DateTime FechaFiltro { get => _fechaFiltro; set => Set(ref _fechaFiltro, value); }

    public PedidoItem? Seleccionado
    {
        get => _seleccionado;
        set { if (Set(ref _seleccionado, value)) Avisar(string.Empty); } // refresca todo el panel de detalle
    }

    public bool SinPedidos => Pedidos.Count == 0;
    public bool SinSeleccion => Seleccionado == null;
    public bool HayPedidoSeleccionado => Seleccionado != null;
    private bool Pendiente => Seleccionado?.Estado == EstadoPedido.Pendiente;
    public bool PuedeCambiarPago => Seleccionado != null && Seleccionado.Estado != EstadoPedido.Cancelado;
    public bool PuedeEntregar => Pendiente;
    public bool PuedeCancelar => Pendiente && Seleccionado!.FechaEntrega.Date > DateTime.Today;
    public bool HayAvisoCancelacion => Pendiente && !PuedeCancelar;
    public string AvisoCancelacion => "Ya no se puede cancelar: es el día de la entrega o ya pasó.";
    public string TextoBotonPago => Seleccionado?.Pagado == true ? "Marcar como NO pagado" : "Marcar como pagado";

    public ICommand BuscarCommand { get; }
    public ICommand CambiarPagoCommand { get; }
    public ICommand EntregarCommand { get; }
    public ICommand CancelarPedidoCommand { get; }

    public override Task CargarAsync() => Ejecutar(async () =>
    {
        Mensaje = string.Empty;
        await Recargar();
    });

    private async Task Recargar()
    {
        var id = Seleccionado?.Id;
        var lista = await _api.GetPedidos(UsarFecha ? FechaFiltro : null,
            FiltroEstado == "Todos" ? null : FiltroEstado, SoloDeben ? false : null);
        Llenar(Pedidos, lista.Select(p => new PedidoItem(p)));
        Seleccionado = Pedidos.FirstOrDefault(p => p.Id == id);
        Avisar(nameof(SinPedidos));
    }

    private Task Cambiar(Func<PedidoItem, Task> cambio) => Ejecutar(async () =>
    {
        if (Seleccionado is not { } p) return;
        await cambio(p);
        await Recargar();
        Mensaje = "Pedido actualizado.";
    });
}

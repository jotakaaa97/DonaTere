using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.ViewModels;

public class ReportesViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private DateTime _fechaCocinar = DateTime.Today.AddDays(1);
    private MesItem _mes;
    private string _anio = DateTime.Today.Year.ToString();
    private VentasItem? _ventas;
    private int _maxPiezas = 1;
    private string _titulo = string.Empty;

    public ReportesViewModel(ApiService api)
    {
        _api = api;
        Meses = Enumerable.Range(1, 12)
            .Select(n => new MesItem(n, Formato.Mx.DateTimeFormat.GetMonthName(n))).ToList();
        _mes = Meses[DateTime.Today.Month - 1];
        ConsultarCocinarCommand = new RelayCommand(() => Ejecutar(Cocinar));
        ActualizarMasPedidosCommand = new RelayCommand(() => Ejecutar(Mas));
        ConsultarVentasCommand = new RelayCommand(() => Ejecutar(Vendido));
    }

    public ObservableCollection<ProductoCantidadDTO> ResumenCocinar { get; } = new();
    public ObservableCollection<PedidoItem> PedidosDelDia { get; } = new();
    public ObservableCollection<ProductoCantidadDTO> MasPedidos { get; } = new();
    public List<MesItem> Meses { get; }

    public DateTime FechaCocinar { get => _fechaCocinar; set => Set(ref _fechaCocinar, value); }
    public MesItem MesSeleccionado { get => _mes; set => Set(ref _mes, value); }
    public string AnioTexto { get => _anio; set => Set(ref _anio, value); }
    public VentasItem? Ventas { get => _ventas; set => Set(ref _ventas, value); }
    public int MaxPiezas { get => _maxPiezas; set => Set(ref _maxPiezas, value); }
    public string TituloCocinar { get => _titulo; set => Set(ref _titulo, value); }
    public bool NadaQueCocinar => PedidosDelDia.Count == 0;

    public ICommand ConsultarCocinarCommand { get; }
    public ICommand ActualizarMasPedidosCommand { get; }
    public ICommand ConsultarVentasCommand { get; }

    public override Task CargarAsync() => Ejecutar(async () =>
    {
        await Cocinar();
        await Mas();
        await Vendido();
    });

    private async Task Cocinar()
    {
        var r = await _api.GetPendientes(FechaCocinar);
        Llenar(ResumenCocinar, r.ResumenProductos);
        Llenar(PedidosDelDia, r.Pedidos.Select(p => new PedidoItem(p)));
        TituloCocinar = "Entregas del " + FechaCocinar.ToString("dddd d 'de' MMMM", Formato.Mx);
        Avisar(nameof(NadaQueCocinar));
    }

    private async Task Mas()
    {
        var lista = await _api.GetProductosMasPedidos(10);
        MaxPiezas = lista.Count == 0 ? 1 : lista.Max(x => x.TotalPiezas);
        Llenar(MasPedidos, lista);
    }

    private async Task Vendido()
    {
        if (!int.TryParse(AnioTexto, out var anio)) { Mensaje = "Escribe un año válido."; return; }
        var v = await _api.GetVentasMes(anio, MesSeleccionado.Numero);
        Ventas = new VentasItem(v.NumeroPedidos, Formato.Dinero(v.TotalVentas),
            Formato.Dinero(v.TotalPagado), Formato.Dinero(v.TotalPorCobrar));
    }
}

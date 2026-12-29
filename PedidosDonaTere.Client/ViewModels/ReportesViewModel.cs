using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PedidosDonaTere.Client.Infrastructure;
using PedidosDonaTere.Client.Models;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.ViewModels;

public class ReportesViewModel : ViewModelBase
{
    private readonly MainViewModel main;
    private readonly ApiService api;
    private int mesesAtras;
    private string titulo = "", ganancias = "";

    public ReportesViewModel(MainViewModel main, ApiService api)
    {
        this.main = main;
        this.api = api;
        EsteMesCommand = new RelayCommand(_ => { mesesAtras = 0; _ = Cargar(); });
        MesPasadoCommand = new RelayCommand(_ => { mesesAtras = 1; _ = Cargar(); });
    }

    public ObservableCollection<MasVendido> Productos { get; } = new();
    public string Titulo { get => titulo; set => SetField(ref titulo, value); }
    public string Ganancias { get => ganancias; set => SetField(ref ganancias, value); }
    public ICommand EsteMesCommand { get; }
    public ICommand MesPasadoCommand { get; }

    public Task Cargar() => main.Intentar(async () =>
    {
        var mes = DateTime.Today.AddMonths(-mesesAtras);
        var ventas = await api.GetVentasMes(mes.Year, mes.Month);
        var mas = await api.GetProductosMasPedidos(5);
        var cultura = CultureInfo.GetCultureInfo("es-MX");

        Titulo = "Ventas de " + mes.ToString("MMMM yyyy", cultura);
        Ganancias = ventas.TotalVentas.ToString("C2", cultura);

        double maximo = mas.Count == 0 ? 1 : mas.Max(p => p.TotalPiezas);
        Productos.Clear();
        var i = 1;
        foreach (var p in mas)
            Productos.Add(new MasVendido(i++, p.Producto, p.TotalPiezas, p.TotalPiezas / maximo));
    });
}

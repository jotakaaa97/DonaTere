using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PedidosDonaTere.Client.Infrastructure;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.ViewModels;

public class MainViewModel : ViewModelBase
{
    private string seccion = "Pedidos";
    private string mensaje = "";

    public MainViewModel(ApiService api)
    {
        Pedidos = new PedidosViewModel(this, api);
        Productos = new ProductosViewModel(this, api);
        Reporte = new ReportesViewModel(this, api);
        IrCommand = new RelayCommand(p => Ir(p?.ToString() ?? "Pedidos"));
        _ = CargarSeccion();
    }

    public PedidosViewModel Pedidos { get; }
    public ProductosViewModel Productos { get; }
    public ReportesViewModel Reporte { get; }
    public ICommand IrCommand { get; }

    public bool PedidosVisible => seccion == "Pedidos";
    public bool ProductosVisible => seccion == "Productos";
    public bool ReporteVisible => seccion == "Reporte";
    public string Mensaje { get => mensaje; set => SetField(ref mensaje, value); }

    public void Ir(string destino)
    {
        seccion = destino;
        Mensaje = "";
        OnPropertyChanged(nameof(PedidosVisible));
        OnPropertyChanged(nameof(ProductosVisible));
        OnPropertyChanged(nameof(ReporteVisible));
        _ = CargarSeccion();
    }

    public Task CargarSeccion() => seccion switch
    {
        "Productos" => Productos.Cargar(),
        "Reporte" => Reporte.Cargar(),
        _ => Pedidos.Cargar()
    };

    // Ejecuta una llamada a la API y muestra el error en pantalla si falla
    public async Task<bool> Intentar(Func<Task> accion)
    {
        try
        {
            Mensaje = "";
            await accion();
            return true;
        }
        catch (ApiException ex) { Mensaje = ex.Message; }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            Mensaje = "No se pudo conectar con la API.";
        }
        return false;
    }
}

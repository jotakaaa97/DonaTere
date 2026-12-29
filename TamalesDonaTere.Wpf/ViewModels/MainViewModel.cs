using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.ViewModels;

public record Seccion(string Icono, string Titulo, ViewModelBase ViewModel);

public class MainViewModel : ViewModelBase
{
    private Seccion _seccionActual;

    public MainViewModel(PedidosViewModel pedidos, NuevoPedidoViewModel nuevo, ProductosViewModel productos,
        ClientesViewModel clientes, ReportesViewModel reportes)
    {
        Secciones = new()
        {
            new("📋", "Pedidos", pedidos),
            new("➕", "Nuevo pedido", nuevo),
            new("🫔", "Productos", productos),
            new("👥", "Clientes", clientes),
            new("📊", "Reportes", reportes)
        };
        _seccionActual = Secciones[0];
    }

    public List<Seccion> Secciones { get; }


    public Seccion SeccionActual
    {
        get => _seccionActual;
        set { if (value != null && Set(ref _seccionActual, value)) _ = value.ViewModel.CargarAsync(); }
    }

    public void ConfigurarConfirmacion(Func<string, Task<bool>> confirmar)
    {
        foreach (var s in Secciones) s.ViewModel.Confirmar = confirmar;
    }

    public Task InicializarAsync() => CargarAsync();
    public override Task CargarAsync() => SeccionActual.ViewModel.CargarAsync();
}

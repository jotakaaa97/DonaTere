using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PedidosDonaTere.Client.Infrastructure;
using PedidosDonaTere.Client.Models;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.ViewModels;

public class PedidosViewModel : ViewModelBase
{
    private readonly MainViewModel main;
    private readonly ApiService api;
    private DateTime fecha = DateTime.Today;   // al abrir muestra los pedidos de hoy

    public PedidosViewModel(MainViewModel main, ApiService api)
    {
        this.main = main;
        this.api = api;
    }

    public ObservableCollection<PedidoItem> Pedidos { get; } = new();
    public DateTime Fecha { get => fecha; set { if (SetField(ref fecha, value)) _ = Cargar(); } }

    public Task Cargar() => main.Intentar(async () =>
    {
        var datos = await api.GetPedidos(Fecha);
        Pedidos.Clear();
        foreach (var d in datos) Pedidos.Add(new PedidoItem(d));
    });
}

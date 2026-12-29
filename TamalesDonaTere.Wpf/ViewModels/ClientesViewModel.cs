using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.ViewModels;

public class ClientesViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private int? _editandoId;
    private string _busqueda = string.Empty, _nombre = string.Empty, _telefono = string.Empty;

    public ClientesViewModel(ApiService api)
    {
        _api = api;
        BuscarCommand = new RelayCommand(CargarAsync);
        CancelarCommand = new RelayCommand(_ => Limpiar());
        GuardarCommand = new RelayCommand(GuardarAsync);
        EditarCommand = new RelayCommand(p =>
        {
            if (p is not ClienteDTO c) return;
            _editandoId = c.Id;
            Nombre = c.Nombre;
            Telefono = c.Telefono;
            Avisar(nameof(TituloFormulario));
        });
        EliminarCommand = new RelayCommand(p => Ejecutar(async () =>
        {
            if (p is not ClienteDTO c || !await Confirmar($"¿Quitar a '{c.Nombre}'? Sus pedidos se conservan.")) return;
            await _api.EliminarCliente(c.Id);
            Limpiar();
            await Recargar();
        }));
    }

    public ObservableCollection<ClienteDTO> Clientes { get; } = new();
    public bool SinClientes => Clientes.Count == 0;
    public string TituloFormulario => _editandoId == null ? "Nuevo cliente" : "Editar cliente";
    public string Busqueda { get => _busqueda; set => Set(ref _busqueda, value); }
    public string Nombre { get => _nombre; set => Set(ref _nombre, value); }
    public string Telefono { get => _telefono; set => Set(ref _telefono, value); }

    public ICommand BuscarCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }

    public override Task CargarAsync() => Ejecutar(Recargar);

    private async Task Recargar()
    {
        Llenar(Clientes, await _api.GetClientes(Busqueda));
        Avisar(nameof(SinClientes));
    }

    private void Limpiar()
    {
        _editandoId = null;
        Nombre = Telefono = string.Empty;
        Avisar(nameof(TituloFormulario));
    }

    private Task GuardarAsync() => Ejecutar(async () =>
    {
        if (_editandoId is int id)
            await _api.EditarCliente(id, new EditClienteDTO { Id = id, Nombre = Nombre, Telefono = Telefono });
        else
            await _api.CrearCliente(new CreateClienteDTO { Nombre = Nombre, Telefono = Telefono });
        Limpiar();
        await Recargar();
        Mensaje = "Cliente guardado.";
    });
}

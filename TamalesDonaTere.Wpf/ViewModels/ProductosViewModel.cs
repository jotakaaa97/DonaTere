using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using TamalesDonaTere.Wpf.Infrastructure;
using TamalesDonaTere.Wpf.Models;
using TamalesDonaTere.Wpf.Services;
using PedidosDonaTere.Core;
using PedidosDonaTere.Core.DTOs;

namespace TamalesDonaTere.Wpf.ViewModels;

public class ProductosViewModel : ViewModelBase
{
    private readonly ApiService _api;
    private ProductoDTO? _editando;
    private string _nombre = string.Empty, _precio = string.Empty, _nuevaCategoria = string.Empty;
    private CategoriaDTO? _categoria;
    private bool _disponible = true;

    public ProductosViewModel(ApiService api)
    {
        _api = api;
        EditarCommand = new RelayCommand(Editar);
        CancelarCommand = new RelayCommand(_ => Limpiar());
        GuardarCommand = new RelayCommand(GuardarAsync);
        CrearCategoriaCommand = new RelayCommand(CrearCategoriaAsync);
        AlternarDisponibilidadCommand = new RelayCommand(p => Ejecutar(async () =>
        {
            if (p is not ProductoItem i) return;
            await _api.SetDisponibilidad(i.Dto.Id, !i.Disponible);
            await Recargar();
        }));
        EliminarCommand = new RelayCommand(p => Ejecutar(async () =>
        {
            if (p is not ProductoItem i || !await Confirmar($"¿Quitar '{i.Nombre}'? Los pedidos anteriores se conservan.")) return;
            await _api.EliminarProducto(i.Dto.Id);
            Limpiar();
            await Recargar();
        }));
    }

    public ObservableCollection<GrupoProductos> Grupos { get; } = new();
    public ObservableCollection<CategoriaDTO> Categorias { get; } = new();
    public bool SinProductos => Grupos.Count == 0;
    public string TituloFormulario => _editando == null ? "Nuevo producto" : "Editar producto";

    public string Nombre { get => _nombre; set => Set(ref _nombre, value); }
    public string PrecioTexto { get => _precio; set => Set(ref _precio, value); }
    public string NuevaCategoria { get => _nuevaCategoria; set => Set(ref _nuevaCategoria, value); }
    public CategoriaDTO? CategoriaSeleccionada { get => _categoria; set => Set(ref _categoria, value); }
    public bool Disponible { get => _disponible; set => Set(ref _disponible, value); }

    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand CancelarCommand { get; }
    public ICommand CrearCategoriaCommand { get; }
    public ICommand AlternarDisponibilidadCommand { get; }

    public override Task CargarAsync() => Ejecutar(Recargar);

    private async Task Recargar()
    {
        var id = CategoriaSeleccionada?.Id;
        Llenar(Categorias, await _api.GetCategorias());
        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == id);
        Llenar(Grupos, GrupoProductos.Agrupar(await _api.GetProductos()));
        Avisar(nameof(SinProductos));
    }

    private void Editar(object? parametro)
    {
        if (parametro is not ProductoItem i) return;
        _editando = i.Dto;
        Nombre = i.Nombre;
        PrecioTexto = i.Dto.Precio.ToString("0.##", CultureInfo.InvariantCulture);
        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == i.Dto.CategoriaId);
        Disponible = i.Disponible;
        Avisar(nameof(TituloFormulario));
    }

    private void Limpiar()
    {
        _editando = null;
        Nombre = PrecioTexto = string.Empty;
        CategoriaSeleccionada = null;
        Disponible = true;
        Avisar(nameof(TituloFormulario));
    }

    private Task CrearCategoriaAsync() => Ejecutar(async () =>
    {
        var creada = await _api.CrearCategoria(new CreateCategoriaDTO { Nombre = NuevaCategoria });
        NuevaCategoria = string.Empty;
        await Recargar();
        CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == creada.Id);
        Mensaje = $"Tipo '{creada.Nombre}' agregado.";
    });

    private Task GuardarAsync() => Ejecutar(async () =>
    {
        if (!decimal.TryParse(PrecioTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var precio))
        {
            Mensaje = "El precio debe ser un número, por ejemplo 25 o 25.50.";
            return;
        }
        var categoriaId = CategoriaSeleccionada?.Id ?? 0;

        if (_editando == null)
        {
            await _api.CrearProducto(new CreateProductoDTO
            { Nombre = Nombre, Precio = precio, CategoriaId = categoriaId, Disponible = Disponible });
        }
        else
        {
            await _api.EditarProducto(_editando.Id, new EditProductoDTO
            { Id = _editando.Id, Nombre = Nombre, Precio = precio, CategoriaId = categoriaId });
            if (Disponible != _editando.Disponible)
                await _api.SetDisponibilidad(_editando.Id, Disponible);
        }
        Limpiar();
        await Recargar();
        Mensaje = "Producto guardado.";
    });
}

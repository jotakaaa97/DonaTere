using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using PedidosDonaTere.Client.Infrastructure;
using PedidosDonaTere.Client.Models;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.ViewModels;

public class ProductosViewModel : ViewModelBase
{
    private readonly MainViewModel main;
    private readonly ApiService api;
    private List<ProductoDTO> todos = new();
    private CategoriaItem? seleccionada;

    public ProductosViewModel(MainViewModel main, ApiService api)
    {
        this.main = main;
        this.api = api;
        SeleccionarCommand = new RelayCommand(p => { seleccionada = p as CategoriaItem; Mostrar(); });
    }

    public ObservableCollection<CategoriaItem> Categorias { get; } = new();
    public ObservableCollection<ProductoItem> Productos { get; } = new();
    public string TituloProductos => seleccionada?.Nombre ?? "Sin categorías";
    public ICommand SeleccionarCommand { get; }

    public Task Cargar() => main.Intentar(async () =>
    {
        var categorias = await api.GetCategorias();
        todos = await api.GetProductos();
        var id = seleccionada?.Dto.Id;
        Categorias.Clear();
        foreach (var c in categorias)
            Categorias.Add(new CategoriaItem(c, todos.Count(p => p.CategoriaId == c.Id)));
        seleccionada = Categorias.FirstOrDefault(c => c.Dto.Id == id) ?? Categorias.FirstOrDefault();
        Mostrar();
    });

    private void Mostrar()
    {
        Productos.Clear();
        foreach (var p in todos.Where(p => p.CategoriaId == seleccionada?.Dto.Id))
            Productos.Add(new ProductoItem(p));
        OnPropertyChanged(nameof(TituloProductos));
    }
}

Tengo una solución en .NET MAUI, WPF y una API en C# para "Doña Tere", que vende tamales y pastelitos por encargo. Crea el diseño y los ViewModels del cliente MAUI.

Contexto:
- La app del celular es SOLO DE CONSULTA: no agrega, edita ni elimina nada. Solo usa peticiones GET.
- La API y los DTOs ya existen en el proyecto; úsalos sin cambiarlos.

Pantallas (con barra inferior):
1. Pedidos: selector de fecha (por defecto hoy) y tarjetas con cliente, número, estado, total, productos y si está pagado.
2. Productos: botones para filtrar por categoría y tarjetas con nombre, precio y disponibilidad.
3. Reportes: ventas de este mes o el pasado y los 5 productos más pedidos con barras.

Diseño:
- Colores: café 
#431407 (menú), naranja 
#C2410C (principal), crema 
#FFF7ED (fondo), verde para pagado y rojo para sin pagar.
- Tarjetas con bordes redondeados y texto legible en celular.

Arquitectura:
- MVVM con carpetas Views, ViewModels, Models, Services e Infrastructure.
- Las vistas van en XAML sin code-behind; la página principal solo inicializa y asigna el ViewModel.
- Un MainViewModel para la navegación y uno por pantalla: Pedidos, Productos y Reportes.
- Mensajes claros si la API no responde.

Entrega el código completo por archivo y explícame brevemente qué hace cada ViewModel.

Reading the project notes before writing the client code.

Voy a preparar el cliente MAUI de consulta para Doña Tere, revisando primero lo que ya tenemos del proyecto.

damelo en el chat

Va, te lo pongo todo aquí en el chat.

Usé los DTOs y las rutas de tu repo ProyectoPedidosDonaTere. Ahí no hay cliente MAUI, así que este va desde cero, en un proyecto llamado PedidosDonaTere.Client. No pude compilarlo, así que si sale algún error, pégamelo.

Preparación

Crea un proyecto .NET MAUI App (.NET 10) y borra AppShell.*, el MainPage.* original y Resources/Styles. En el .csproj agrega la referencia a Core, sin modificar Core:

xml
<ItemGroup>
  <ProjectReference Include="..\PedidosDonaTere.Core\PedidosDonaTere.Core.csproj" />
</ItemGroup>

En Platforms/Android/AndroidManifest.xml, agrega esto a la etiqueta <application> para permitir HTTP:

xml
android:usesCleartextTraffic="true"
Infrastructure

Infrastructure/ApiConfig.cs

csharp
namespace PedidosDonaTere.Client.Infrastructure;

public static class ApiConfig
{
    // Emulador Android: 10.0.2.2. Celular físico: la IP de tu PC (misma red WiFi).
    public static string BaseUrl =>
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5080/"
            : "http://localhost:5080/";
}

Infrastructure/ApiException.cs

csharp
namespace PedidosDonaTere.Client.Infrastructure;

public class ApiException(string mensaje) : Exception(mensaje);

Infrastructure/ObservableObject.cs

csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PedidosDonaTere.Client.Infrastructure;

public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void Notificar([CallerMemberName] string? nombre = null) =>
        PropertyChanged?.Invoke(this, new(nombre));

    protected bool Set<T>(ref T campo, T valor, [CallerMemberName] string? nombre = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
        campo = valor;
        Notificar(nombre);
        return true;
    }
}

Infrastructure/VistaSelector.cs

csharp
using PedidosDonaTere.Client.ViewModels;

namespace PedidosDonaTere.Client.Infrastructure;

public class VistaSelector : DataTemplateSelector
{
    public DataTemplate? Pedidos { get; set; }
    public DataTemplate? Productos { get; set; }
    public DataTemplate? Reportes { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container) =>
        item switch
        {
            PedidosViewModel => Pedidos!,
            ProductosViewModel => Productos!,
            _ => Reportes!
        };
}
Services

Services/ConsultaService.cs (solo GET)

csharp
using System.Net.Http.Json;
using System.Text.Json;
using PedidosDonaTere.Client.Infrastructure;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.Services;

public class ConsultaService(HttpClient http)
{
    public Task<List<PedidoDTO>> Pedidos(DateTime fecha) =>
        Get<List<PedidoDTO>>($"api/pedidos?fechaEntrega={fecha:yyyy-MM-dd}");

    public Task<List<CategoriaDTO>> Categorias() =>
        Get<List<CategoriaDTO>>("api/categorias");

    public Task<List<ProductoDTO>> Productos(int? categoriaId) =>
        Get<List<ProductoDTO>>(categoriaId is null
            ? "api/productos"
            : $"api/productos?categoriaId={categoriaId}");

    public Task<VentasMesDTO> Ventas(int anio, int mes) =>
        Get<VentasMesDTO>($"api/reportes/ventas-mes?anio={anio}&mes={mes}");

    public Task<List<ProductoCantidadDTO>> MasPedidos() =>
        Get<List<ProductoCantidadDTO>>("api/reportes/productos-mas-pedidos?top=5");

    private async Task<T> Get<T>(string ruta)
    {
        try
        {
            return await http.GetFromJsonAsync<T>(ruta)
                ?? throw new ApiException("La API no devolvió datos.");
        }
        catch (HttpRequestException ex) when (ex.StatusCode is null)
        {
            throw new ApiException("No se pudo conectar. Revisa que la API esté encendida y que el celular use la misma red.");
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException($"La API respondió con un error ({(int)ex.StatusCode!}).");
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("La API tardó demasiado en responder. Toca Actualizar.");
        }
        catch (JsonException)
        {
            throw new ApiException("La API envió una respuesta que no se pudo leer.");
        }
    }
}
Models

Models/Modelos.cs

csharp
using System.Globalization;
using System.Windows.Input;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.Models;

public static class Formato
{
    public static string Dinero(decimal v) => v.ToString("C", CultureInfo.GetCultureInfo("es-MX"));
    public static readonly Color Verde = Color.FromArgb("#15803D");
    public static readonly Color Rojo = Color.FromArgb("#B91C1C");
}

public record Opcion(string Texto, bool Activa, ICommand Elegir);

public record PedidoItem(PedidoDTO Dto)
{
    public string Cliente => Dto.ClienteNombre;
    public string Numero => $"Pedido #{Dto.Id}, tel. {Dto.ClienteTelefono}";
    public string Estado => Dto.Estado;
    public string Total => Formato.Dinero(Dto.Total);
    public string Productos => string.Join("\n",
        Dto.Detalles.Select(d => $"{d.Cantidad} × {d.ProductoNombre}"));
    public string Pago => Dto.Pagado ? "Pagado" : "Sin pagar";
    public Color ColorPago => Dto.Pagado ? Formato.Verde : Formato.Rojo;
}

public record ProductoItem(ProductoDTO Dto)
{
    public string Nombre => Dto.Nombre;
    public string Categoria => Dto.CategoriaNombre;
    public string Precio => Formato.Dinero(Dto.Precio);
    public string Disponibilidad => Dto.Disponible ? "Disponible" : "No disponible";
    public Color Color => Dto.Disponible ? Formato.Verde : Formato.Rojo;
}

public record Barra(string Nombre, string Piezas, double Progreso);
ViewModels

ViewModels/ViewModelBase.cs

csharp
using PedidosDonaTere.Client.Infrastructure;

namespace PedidosDonaTere.Client.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    private int _version;
    private bool _cargando;
    private string _mensaje = "";

    public bool Cargando { get => _cargando; private set => Set(ref _cargando, value); }
    public string Mensaje
    {
        get => _mensaje;
        protected set { if (Set(ref _mensaje, value)) Notificar(nameof(HayMensaje)); }
    }
    public bool HayMensaje => Mensaje.Length > 0;

    public abstract Task RecargarAsync();

    // _version descarta respuestas viejas si el usuario cambia de filtro rápido
    protected async Task CargarAsync<T>(Func<Task<T>> pedir, Action<T> aplicar, Action limpiar)
    {
        var version = ++_version;
        Cargando = true;
        Mensaje = "";
        limpiar();
        try
        {
            var datos = await pedir();
            if (version == _version) aplicar(datos);
        }
        catch (ApiException ex)
        {
            if (version == _version) Mensaje = ex.Message;
        }
        finally
        {
            if (version == _version) Cargando = false;
        }
    }
}

ViewModels/MainViewModel.cs

csharp
using System.Windows.Input;
using PedidosDonaTere.Client.Models;

namespace PedidosDonaTere.Client.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly (string Titulo, ViewModelBase Vm)[] _secciones;
    private ViewModelBase _actual = null!;

    public MainViewModel(PedidosViewModel pedidos, ProductosViewModel productos,
        ReportesViewModel reportes)
    {
        _secciones = [("Pedidos", pedidos), ("Productos", productos), ("Reportes", reportes)];
        Actualizar = new Command(async () => await RecargarAsync());
        Ir(0);
    }

    public ViewModelBase Actual => _actual;
    public object[] Pantalla => [_actual];
    public string Titulo { get; private set; } = "";
    public IReadOnlyList<Opcion> Pestanas { get; private set; } = [];
    public ICommand Actualizar { get; }

    public override Task RecargarAsync() => _actual.RecargarAsync();

    private async void Ir(int indice)
    {
        (Titulo, _actual) = _secciones[indice];
        Pestanas = _secciones.Select((s, i) =>
            new Opcion(s.Titulo, i == indice, new Command(() => Ir(i)))).ToList();

        Notificar(nameof(Actual));
        Notificar(nameof(Pantalla));
        Notificar(nameof(Titulo));
        Notificar(nameof(Pestanas));
        await RecargarAsync();
    }
}

ViewModels/PedidosViewModel.cs

csharp
using PedidosDonaTere.Client.Models;
using PedidosDonaTere.Client.Services;

namespace PedidosDonaTere.Client.ViewModels;

public class PedidosViewModel(ConsultaService api) : ViewModelBase
{
    private DateTime? _fecha = DateTime.Today;
    private IReadOnlyList<PedidoItem> _pedidos = [];

    public DateTime? Fecha
    {
        get => _fecha;
        set { if (value != null && Set(ref _fecha, value)) _ = RecargarAsync(); }
    }

    public IReadOnlyList<PedidoItem> Pedidos
    {
        get => _pedidos;
        private set => Set(ref _pedidos, value);
    }

    public override Task RecargarAsync() => CargarAsync(
        () => api.Pedidos(_fecha!.Value),
        datos =>
        {
            Pedidos = datos.Select(p => new PedidoItem(p)).ToList();
            if (datos.Count == 0) Mensaje = "No hay pedidos para esta fecha.";
        },
        () => Pedidos = []);
}

ViewModels/ProductosViewModel.cs

csharp
using PedidosDonaTere.Client.Models;
using PedidosDonaTere.Client.Services;

namespace PedidosDonaTere.Client.ViewModels;

public class ProductosViewModel(ConsultaService api) : ViewModelBase
{
    private int? _categoriaId;
    private IReadOnlyList<ProductoItem> _productos = [];
    private IReadOnlyList<Opcion> _categorias = [];

    public IReadOnlyList<ProductoItem> Productos
    {
        get => _productos;
        private set => Set(ref _productos, value);
    }

    public IReadOnlyList<Opcion> Categorias
    {
        get => _categorias;
        private set => Set(ref _categorias, value);
    }

    public override Task RecargarAsync() => CargarAsync(
        async () => (Cats: await api.Categorias(), Prods: await api.Productos(_categoriaId)),
        r =>
        {
            Categorias = r.Cats
                .Select(c => Crear(c.Nombre, c.Id))
                .Prepend(Crear("Todos", null))
                .ToList();
            Productos = r.Prods.Select(p => new ProductoItem(p)).ToList();
            if (r.Prods.Count == 0) Mensaje = "No hay productos en esta categoría.";
        },
        () => Productos = []);

    private Opcion Crear(string texto, int? id) =>
        new(texto, id == _categoriaId, new Command(async () =>
        {
            _categoriaId = id;
            await RecargarAsync();
        }));
}

ViewModels/ReportesViewModel.cs

csharp
using System.Globalization;
using PedidosDonaTere.Client.Models;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Core.DTOs;

namespace PedidosDonaTere.Client.ViewModels;

public class ReportesViewModel(ConsultaService api) : ViewModelBase
{
    private bool _mesPasado;

    public IReadOnlyList<Opcion> Meses { get; private set; } = [];
    public IReadOnlyList<Barra> MasPedidos { get; private set; } = [];
    public bool HayDatos { get; private set; }
    public string Periodo { get; private set; } = "";
    public string Total { get; private set; } = "";
    public string Pedidos { get; private set; } = "";
    public string Cobrado { get; private set; } = "";
    public string PorCobrar { get; private set; } = "";

    public override Task RecargarAsync()
    {
        var mes = DateTime.Today.AddMonths(_mesPasado ? -1 : 0);
        Meses = [Crear("Este mes", false), Crear("Mes pasado", true)];

        return CargarAsync(
            async () =>
            {
                var ventas = api.Ventas(mes.Year, mes.Month);
                var top = api.MasPedidos();
                await Task.WhenAll(ventas, top);
                return (Ventas: await ventas, Top: await top);
            },
            r => Mostrar(mes, r.Ventas, r.Top),
            () =>
            {
                HayDatos = false;
                Notificar("");
            });
    }

    private void Mostrar(DateTime mes, VentasMesDTO v, List<ProductoCantidadDTO> top)
    {
        Periodo = mes.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("es-MX"));
        Total = Formato.Dinero(v.TotalVentas);
        Pedidos = $"Pedidos del mes: {v.NumeroPedidos}";
        Cobrado = $"Cobrado: {Formato.Dinero(v.TotalPagado)}";
        PorCobrar = $"Por cobrar: {Formato.Dinero(v.TotalPorCobrar)}";

        double max = top.Count == 0 ? 1 : top.Max(p => p.TotalPiezas);
        MasPedidos = top.Select(p =>
            new Barra(p.Producto, $"{p.TotalPiezas} pzas.", p.TotalPiezas / max)).ToList();
        HayDatos = true;
        Notificar(""); // refresca todas las propiedades
    }

    private Opcion Crear(string texto, bool pasado) =>
        new(texto, pasado == _mesPasado, new Command(async () =>
        {
            _mesPasado = pasado;
            await RecargarAsync();
        }));
}
Views (XAML sin code-behind)

Views/Comunes.xaml

xml
<?xml version="1.0" encoding="utf-8" ?>
<?xaml-comp compile="true" ?>
<ResourceDictionary xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                    xmlns:m="clr-namespace:PedidosDonaTere.Client.Models">
    <DataTemplate x:Key="Chip" x:DataType="m:Opcion">
        <Button Text="{Binding Texto}" Command="{Binding Elegir}"
                BackgroundColor="White" TextColor="#431407"
                BorderColor="#C2410C" BorderWidth="1" CornerRadius="20"
                FontSize="15" Padding="14,0" HeightRequest="44">
            <Button.Triggers>
                <DataTrigger TargetType="Button" Binding="{Binding Activa}" Value="True">
                    <Setter Property="BackgroundColor" Value="#C2410C" />
                    <Setter Property="TextColor" Value="White" />
                </DataTrigger>
            </Button.Triggers>
        </Button>
    </DataTemplate>
</ResourceDictionary>

Views/PedidosView.xaml

xml
<?xml version="1.0" encoding="utf-8" ?>
<?xaml-comp compile="true" ?>
<ResourceDictionary xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                    xmlns:vm="clr-namespace:PedidosDonaTere.Client.ViewModels"
                    xmlns:m="clr-namespace:PedidosDonaTere.Client.Models">
    <DataTemplate x:Key="PedidosView" x:DataType="vm:PedidosViewModel">
        <Grid RowDefinitions="Auto,*" RowSpacing="12" Padding="16,0">
            <Border Style="{StaticResource Tarjeta}" Padding="14,4">
                <Grid ColumnDefinitions="*,Auto">
                    <Label Text="Fecha de entrega" VerticalOptions="Center" />
                    <DatePicker Grid.Column="1" Date="{Binding Fecha}" Format="dd/MM/yyyy"
                                TextColor="#431407" FontSize="17" />
                </Grid>
            </Border>
            <CollectionView Grid.Row="1" ItemsSource="{Binding Pedidos}">
                <CollectionView.ItemTemplate>
                    <DataTemplate x:DataType="m:PedidoItem">
                        <ContentView Padding="0,0,0,12">
                            <Border Style="{StaticResource Tarjeta}">
                                <VerticalStackLayout Spacing="6">
                                    <Label Text="{Binding Cliente}" FontSize="20" FontAttributes="Bold" />
                                    <Label Text="{Binding Numero}" FontSize="14" />
                                    <Label Text="{Binding Estado}" TextColor="#C2410C" FontAttributes="Bold" />
                                    <Label Text="{Binding Productos}" LineHeight="1.3" />
                                    <Grid ColumnDefinitions="*,Auto">
                                        <Label Text="{Binding Total}" FontSize="22" FontAttributes="Bold"
                                               VerticalOptions="Center" />
                                        <Border Grid.Column="1" BackgroundColor="{Binding ColorPago}"
                                                StrokeThickness="0" StrokeShape="RoundRectangle 12" Padding="12,6">
                                            <Label Text="{Binding Pago}" TextColor="White" FontAttributes="Bold" />
                                        </Border>
                                    </Grid>
                                </VerticalStackLayout>
                            </Border>
                        </ContentView>
                    </DataTemplate>
                </CollectionView.ItemTemplate>
            </CollectionView>
        </Grid>
    </DataTemplate>
</ResourceDictionary>

Views/ProductosView.xaml

xml
<?xml version="1.0" encoding="utf-8" ?>
<?xaml-comp compile="true" ?>
<ResourceDictionary xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                    xmlns:vm="clr-namespace:PedidosDonaTere.Client.ViewModels"
                    xmlns:m="clr-namespace:PedidosDonaTere.Client.Models">
    <DataTemplate x:Key="ProductosView" x:DataType="vm:ProductosViewModel">
        <Grid RowDefinitions="Auto,*" RowSpacing="12" Padding="16,0">
            <ScrollView Orientation="Horizontal">
                <HorizontalStackLayout Spacing="8"
                    BindableLayout.ItemsSource="{Binding Categorias}"
                    BindableLayout.ItemTemplate="{StaticResource Chip}" />
            </ScrollView>
            <CollectionView Grid.Row="1" ItemsSource="{Binding Productos}">
                <CollectionView.ItemTemplate>
                    <DataTemplate x:DataType="m:ProductoItem">
                        <ContentView Padding="0,0,0,12">
                            <Border Style="{StaticResource Tarjeta}">
                                <Grid ColumnDefinitions="*,Auto" RowDefinitions="Auto,Auto,Auto" RowSpacing="4">
                                    <Label Text="{Binding Nombre}" FontSize="19" FontAttributes="Bold" />
                                    <Label Grid.Column="1" Text="{Binding Precio}" FontSize="20"
                                           FontAttributes="Bold" TextColor="#C2410C" />
                                    <Label Grid.Row="1" Text="{Binding Categoria}" FontSize="14" />
                                    <Label Grid.Row="2" Text="{Binding Disponibilidad}"
                                           TextColor="{Binding Color}" FontAttributes="Bold" />
                                </Grid>
                            </Border>
                        </ContentView>
                    </DataTemplate>
                </CollectionView.ItemTemplate>
            </CollectionView>
        </Grid>
    </DataTemplate>
</ResourceDictionary>

Views/ReportesView.xaml

xml
<?xml version="1.0" encoding="utf-8" ?>
<?xaml-comp compile="true" ?>
<ResourceDictionary xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                    xmlns:vm="clr-namespace:PedidosDonaTere.Client.ViewModels"
                    xmlns:m="clr-namespace:PedidosDonaTere.Client.Models">
    <DataTemplate x:Key="ReportesView" x:DataType="vm:ReportesViewModel">
        <ScrollView>
            <VerticalStackLayout Padding="16,0,16,16" Spacing="12">
                <HorizontalStackLayout Spacing="8"
                    BindableLayout.ItemsSource="{Binding Meses}"
                    BindableLayout.ItemTemplate="{StaticResource Chip}" />
                <Border Style="{StaticResource Tarjeta}" IsVisible="{Binding HayDatos}">
                    <VerticalStackLayout Spacing="6">
                        <Label Text="{Binding Periodo, StringFormat='Ventas de {0}'}" />
                        <Label Text="{Binding Total}" FontSize="36" FontAttributes="Bold" TextColor="#C2410C" />
                        <Label Text="{Binding Pedidos}" />
                        <Label Text="{Binding Cobrado}" TextColor="#15803D" FontAttributes="Bold" />
                        <Label Text="{Binding PorCobrar}" TextColor="#B91C1C" FontAttributes="Bold" />
                    </VerticalStackLayout>
                </Border>
                <Border Style="{StaticResource Tarjeta}" IsVisible="{Binding HayDatos}">
                    <VerticalStackLayout Spacing="14">
                        <Label Text="Los 5 más pedidos (histórico)" FontSize="19" FontAttributes="Bold" />
                        <VerticalStackLayout Spacing="12" BindableLayout.ItemsSource="{Binding MasPedidos}">
                            <BindableLayout.ItemTemplate>
                                <DataTemplate x:DataType="m:Barra">
                                    <Grid ColumnDefinitions="*,Auto" RowDefinitions="Auto,Auto" RowSpacing="4">
                                        <Label Text="{Binding Nombre}" />
                                        <Label Grid.Column="1" Text="{Binding Piezas}" FontAttributes="Bold" />
                                        <ProgressBar Grid.Row="1" Grid.ColumnSpan="2" ScaleY="3"
                                                     Progress="{Binding Progreso}" ProgressColor="#C2410C" />
                                    </Grid>
                                </DataTemplate>
                            </BindableLayout.ItemTemplate>
                        </VerticalStackLayout>
                    </VerticalStackLayout>
                </Border>
            </VerticalStackLayout>
        </ScrollView>
    </DataTemplate>
</ResourceDictionary>
Página principal y arranque

MainPage.xaml

xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:PedidosDonaTere.Client.ViewModels"
             xmlns:inf="clr-namespace:PedidosDonaTere.Client.Infrastructure"
             x:Class="PedidosDonaTere.Client.MainPage"
             x:DataType="vm:MainViewModel"
             BackgroundColor="#FFF7ED">
    <ContentPage.Resources>
        <inf:VistaSelector x:Key="Selector" Pedidos="{StaticResource PedidosView}"
                           Productos="{StaticResource ProductosView}"
                           Reportes="{StaticResource ReportesView}" />
    </ContentPage.Resources>
    <Grid RowDefinitions="Auto,Auto,*,Auto" RowSpacing="10">
        <Grid ColumnDefinitions="*,Auto" BackgroundColor="#431407" Padding="16,12">
            <VerticalStackLayout>
                <Label Text="Doña Tere" TextColor="#FFF7ED" FontSize="14" />
                <Label Text="{Binding Titulo}" TextColor="White" FontSize="24" FontAttributes="Bold" />
            </VerticalStackLayout>
            <Button Grid.Column="1" Text="Actualizar" Command="{Binding Actualizar}"
                    BackgroundColor="#C2410C" TextColor="White" />
        </Grid>

        <VerticalStackLayout Grid.Row="1" Padding="16,0" Spacing="8">
            <ActivityIndicator Color="#C2410C" IsRunning="{Binding Actual.Cargando}"
                               IsVisible="{Binding Actual.Cargando}" />
            <Border Style="{StaticResource Tarjeta}" IsVisible="{Binding Actual.HayMensaje}">
                <Label Text="{Binding Actual.Mensaje}" HorizontalTextAlignment="Center" />
            </Border>
        </VerticalStackLayout>

        <Grid Grid.Row="2" BindableLayout.ItemsSource="{Binding Pantalla}"
              BindableLayout.ItemTemplateSelector="{StaticResource Selector}" />

        <FlexLayout Grid.Row="3" BackgroundColor="#431407" Padding="8,10"
                    JustifyContent="SpaceEvenly"
                    BindableLayout.ItemsSource="{Binding Pestanas}"
                    BindableLayout.ItemTemplate="{StaticResource Chip}" />
    </Grid>
</ContentPage>

MainPage.xaml.cs

csharp
using PedidosDonaTere.Client.ViewModels;

namespace PedidosDonaTere.Client;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

App.xaml

xml
<?xml version="1.0" encoding="utf-8" ?>
<Application xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="PedidosDonaTere.Client.App">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="Views/Comunes.xaml" />
                <ResourceDictionary Source="Views/PedidosView.xaml" />
                <ResourceDictionary Source="Views/ProductosView.xaml" />
                <ResourceDictionary Source="Views/ReportesView.xaml" />
            </ResourceDictionary.MergedDictionaries>

            <Style TargetType="Label">
                <Setter Property="TextColor" Value="#431407" />
                <Setter Property="FontSize" Value="16" />
            </Style>
            <Style x:Key="Tarjeta" TargetType="Border">
                <Setter Property="BackgroundColor" Value="White" />
                <Setter Property="Stroke" Value="#FED7AA" />
                <Setter Property="StrokeShape" Value="RoundRectangle 16" />
                <Setter Property="Padding" Value="16" />
            </Style>
        </ResourceDictionary>
    </Application.Resources>
</Application>

App.xaml.cs

csharp
namespace PedidosDonaTere.Client;

public partial class App : Application
{
    private readonly IServiceProvider _servicios;

    public App(IServiceProvider servicios)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        _servicios = servicios;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(_servicios.GetRequiredService<MainPage>());
}

MauiProgram.cs

csharp
using PedidosDonaTere.Client.Infrastructure;
using PedidosDonaTere.Client.Services;
using PedidosDonaTere.Client.ViewModels;

namespace PedidosDonaTere.Client;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        });
        builder.Services.AddSingleton<ConsultaService>();
        builder.Services.AddSingleton<PedidosViewModel>();
        builder.Services.AddSingleton<ProductosViewModel>();
        builder.Services.AddSingleton<ReportesViewModel>();
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        return builder.Build();
    }
}
Qué hace cada ViewModel
ViewModelBase: controla el indicador de carga y los mensajes, y descarta respuestas atrasadas.
MainViewModel: maneja la barra inferior, cambia de pantalla y recarga los datos al entrar o al tocar Actualizar.
PedidosViewModel: consulta los pedidos de la fecha elegida (hoy por defecto).
ProductosViewModel: carga las categorías y filtra los productos.
ReportesViewModel: obtiene las ventas de este mes o del pasado y calcula el largo de cada barra.

El top 5 de tu API es histórico: el selector de mes solo cambia las ventas, por eso la tarjeta lo aclara.

sin code behind

Las vistas de Pedidos, Productos y Reportes ya no tienen code-behind. El que sobra es MainPage.xaml.cs, así que se quita pasando la página principal a un XAML como las demás.

1. Borra MainPage.xaml y MainPage.xaml.cs.

2. Crea Views/MainView.xaml:

xml
<?xml version="1.0" encoding="utf-8" ?>
<?xaml-comp compile="true" ?>
<ResourceDictionary xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                    xmlns:vm="clr-namespace:PedidosDonaTere.Client.ViewModels"
                    xmlns:inf="clr-namespace:PedidosDonaTere.Client.Infrastructure">
    <DataTemplate x:Key="MainView">
        <ContentPage x:DataType="vm:MainViewModel" BackgroundColor="#FFF7ED">
            <ContentPage.Resources>
                <inf:VistaSelector x:Key="Selector" Pedidos="{StaticResource PedidosView}"
                                   Productos="{StaticResource ProductosView}"
                                   Reportes="{StaticResource ReportesView}" />
            </ContentPage.Resources>
            <Grid RowDefinitions="Auto,Auto,*,Auto" RowSpacing="10">
                <Grid ColumnDefinitions="*,Auto" BackgroundColor="#431407" Padding="16,12">
                    <VerticalStackLayout>
                        <Label Text="Doña Tere" TextColor="#FFF7ED" FontSize="14" />
                        <Label Text="{Binding Titulo}" TextColor="White" FontSize="24" FontAttributes="Bold" />
                    </VerticalStackLayout>
                    <Button Grid.Column="1" Text="Actualizar" Command="{Binding Actualizar}"
                            BackgroundColor="#C2410C" TextColor="White" />
                </Grid>

                <VerticalStackLayout Grid.Row="1" Padding="16,0" Spacing="8">
                    <ActivityIndicator Color="#C2410C" IsRunning="{Binding Actual.Cargando}"
                                       IsVisible="{Binding Actual.Cargando}" />
                    <Border Style="{StaticResource Tarjeta}" IsVisible="{Binding Actual.HayMensaje}">
                        <Label Text="{Binding Actual.Mensaje}" HorizontalTextAlignment="Center" />
                    </Border>
                </VerticalStackLayout>

                <Grid Grid.Row="2" BindableLayout.ItemsSource="{Binding Pantalla}"
                      BindableLayout.ItemTemplateSelector="{StaticResource Selector}" />

                <FlexLayout Grid.Row="3" BackgroundColor="#431407" Padding="8,10"
                            JustifyContent="SpaceEvenly"
                            BindableLayout.ItemsSource="{Binding Pestanas}"
                            BindableLayout.ItemTemplate="{StaticResource Chip}" />
            </Grid>
        </ContentPage>
    </DataTemplate>
</ResourceDictionary>

3. En App.xaml, agrega esta línea después de la de ReportesView.xaml:

xml
<ResourceDictionary Source="Views/MainView.xaml" />

4. Reemplaza App.xaml.cs:

csharp
using PedidosDonaTere.Client.ViewModels;

namespace PedidosDonaTere.Client;

public partial class App : Application
{
    private readonly IServiceProvider _servicios;

    public App(IServiceProvider servicios)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        _servicios = servicios;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var plantilla = (DataTemplate)Resources["MainView"];
        var pagina = (ContentPage)plantilla.CreateContent();
        pagina.BindingContext = _servicios.GetRequiredService<MainViewModel>();
        return new Window(pagina);
    }
}

5. En MauiProgram.cs, borra esta línea:

csharp
builder.Services.AddSingleton<MainPage>();

Así ninguna pantalla tiene code-behind. App.xaml.cs se queda porque es el arranque de la aplicación: carga los recursos y asigna el MainViewModel.

explicamecaa lo q hiciste

Quité el único code-behind que quedaba de tus pantallas, MainPage.xaml.cs, que solo ejecutaba InitializeComponent() y asignaba el ViewModel.

Para lograrlo hice esto:

La página principal ahora es Views/MainView.xaml. Es el mismo diseño, pero guardado como plantilla (DataTemplate) dentro de un diccionario de recursos, igual que las otras vistas. La línea <?xaml-comp compile="true" ?> permite compilar ese XAML sin un archivo .cs.
App.xaml carga esa plantilla junto con las demás, para que la app la pueda encontrar por su nombre, MainView.
App.xaml.cs hace lo que hacía MainPage.xaml.cs: crea la página a partir de la plantilla, le asigna el MainViewModel y la muestra en la ventana.
Quité el registro de MainPage en MauiProgram.cs, porque esa clase ya no existe.

La app se ve y funciona igual; solo cambia cómo se crea la página principal.

Tu indicación original decía que la página principal sí podía inicializar y asignar el ViewModel, así que la versión anterior también la cumplía. Si tu profe espera ver MainPage.xaml.cs así, puedes quedarte con la primera, que además es la forma más común en MAUI y más fácil de defender.

explicame todo lo qq hiciste

Hice una app MAUI para el celular que solo consulta tu API: pide datos con GET y los muestra. No toqué la API ni los DTOs.

Cómo viaja la información

Vista (XAML) → ViewModel → ConsultaService → tu API

La respuesta regresa por el mismo camino y la pantalla se actualiza sola gracias al binding.

Qué hay en cada carpeta

Infrastructure: piezas de apoyo. La dirección de la API, el error propio (ApiException), ObservableObject (avisa a la pantalla cuando cambia un dato) y VistaSelector (elige qué vista mostrar según el ViewModel).
Services: ConsultaService hace todos los GET y convierte las fallas en mensajes claros, como que no hay conexión o que la API tardó demasiado.
Models: preparan los DTOs para mostrarlos, con el dinero en pesos, el texto "Pagado" o "Sin pagar" y sus colores.
ViewModels: ViewModelBase maneja la carga y los mensajes, MainViewModel la navegación, y los de Pedidos, Productos y Reportes piden los datos de su pantalla.
Views: el diseño en XAML, sin lógica. Comunes.xaml define el botón redondeado que se reutiliza en la barra inferior, las categorías y los meses.

Qué ve Doña Tere

Pedidos: elige una fecha (por defecto hoy) y ve una tarjeta por pedido.
Productos: toca una categoría y la lista se filtra.
Reportes: cambia entre este mes y el pasado, y ve las barras de los 5 productos más pedidos (histórico).

El arranque

MauiProgram.cs registra el servicio y los ViewModels (inyección de dependencias), y App muestra la página principal con su MainViewModel. Para que Android pueda usar tu API por HTTP, se agrega el permiso en el manifiesto.

Sigue pendiente compilarlo en tu máquina, porque yo no pude. En un celular físico, cambia 10.0.2.2 en ApiConfig por la IP de tu PC.
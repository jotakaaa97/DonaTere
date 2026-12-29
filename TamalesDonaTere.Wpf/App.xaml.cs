using System.Windows;
using TamalesDonaTere.Wpf.Services;
using TamalesDonaTere.Wpf.ViewModels;

namespace TamalesDonaTere.Wpf;

// Punto de arranque: aquí se crean los objetos y se conectan con la ventana
public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var api = new ApiService(ApiConfig.BaseUrl);
        var viewModel = new MainViewModel(
            new PedidosViewModel(api),
            new NuevoPedidoViewModel(api),
            new ProductosViewModel(api),
            new ClientesViewModel(api),
            new ReportesViewModel(api));

        // El cuadro de confirmación vive en la ventana (vista), no en los ViewModels.
        viewModel.ConfigurarConfirmacion(mensaje => Task.FromResult(
            MessageBox.Show(mensaje, "Doña Tere", MessageBoxButton.YesNo, MessageBoxImage.Question)
                == MessageBoxResult.Yes));

        new MainWindow { DataContext = viewModel }.Show();
        await viewModel.InicializarAsync();
    }
}

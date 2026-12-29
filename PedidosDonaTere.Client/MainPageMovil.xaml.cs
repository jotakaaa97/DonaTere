using PedidosDonaTere.Client.ViewModels;

namespace PedidosDonaTere.Client;

public partial class MainPageMovil : ContentPage
{
    public MainPageMovil(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}

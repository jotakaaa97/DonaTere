using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using TamalesDonaTere.Wpf.Services;

namespace TamalesDonaTere.Wpf.ViewModels;

public abstract class ViewModelBase : INotifyPropertyChanged
{
    private string _mensaje = string.Empty;
    private bool _estaOcupado;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void Avisar([CallerMemberName] string? nombre = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));

    protected bool Set<T>(ref T campo, T valor, [CallerMemberName] string? nombre = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
        campo = valor;
        Avisar(nombre);
        return true;
    }

    public string Mensaje { get => _mensaje; set => Set(ref _mensaje, value); }
    public bool EstaOcupado { get => _estaOcupado; set => Set(ref _estaOcupado, value); }

    public Func<string, Task<bool>> Confirmar { get; set; } = _ => Task.FromResult(true);

    public abstract Task CargarAsync();

    protected static void Llenar<T>(ObservableCollection<T> destino, IEnumerable<T> datos)
    {
        destino.Clear();
        foreach (var d in datos) destino.Add(d);
    }

    protected async Task Ejecutar(Func<Task> accion)
    {
        EstaOcupado = true;
        try { await accion(); }
        catch (ApiException ex) { Mensaje = ex.Message; }
        catch (TaskCanceledException) { Mensaje = "La API tardó demasiado en responder."; }
        catch (HttpRequestException) { Mensaje = "No se pudo conectar con la API. Verifica que esté encendida."; }
        finally { EstaOcupado = false; }
    }
}

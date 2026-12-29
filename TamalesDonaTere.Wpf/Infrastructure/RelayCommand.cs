using System.Windows.Input;

namespace TamalesDonaTere.Wpf.Infrastructure;

// Comando para los botones. Recibe el CommandParameter (por ejemplo, el renglón tocado)
public class RelayCommand : ICommand
{
    private readonly Func<object?, Task> _accion;
    private bool _ejecutando;

    public RelayCommand(Func<object?, Task> accion) => _accion = accion;
    public RelayCommand(Func<Task> accion) : this(_ => accion()) { }
    public RelayCommand(Action<object?> accion) : this(p => { accion(p); return Task.CompletedTask; }) { }

    public bool CanExecute(object? parameter) => !_ejecutando;

    public async void Execute(object? parameter)
    {
        if (_ejecutando) return;
        _ejecutando = true;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        try { await _accion(parameter); }
        finally
        {
            _ejecutando = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CanExecuteChanged;
}

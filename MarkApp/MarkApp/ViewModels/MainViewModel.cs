using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace MarkApp.ViewModels;

public class MainViewModel : ViewModelBase
{
    [Reactive] public ViewModelBase? CurrentView { get; private set; }

    public MainViewModel()
    {
        CurrentView = new AggregationViewModel();
    }
}

using NoteTaker.Core;

namespace NoteTakerGui.ViewModels;

/// <summary>Wraps a Core block. New block types: add a subclass here and a DataTemplate in MainWindow.xaml.</summary>
public abstract class BlockViewModel : ViewModelBase
{
    private readonly Action _changed;

    protected BlockViewModel(Block model, Action changed)
    {
        Model = model;
        _changed = changed;
    }

    public Block Model { get; }

    protected void Changed() => _changed();
}

public class TextBlockViewModel : BlockViewModel
{
    private readonly TextBlock _m;

    public TextBlockViewModel(TextBlock model, Action changed) : base(model, changed) => _m = model;

    public string Text
    {
        get => _m.Text;
        set { if (_m.Text != value) { _m.Text = value; OnPropertyChanged(); Changed(); } }
    }
}

public class CheckboxBlockViewModel : BlockViewModel
{
    private readonly CheckboxBlock _m;

    public CheckboxBlockViewModel(CheckboxBlock model, Action changed) : base(model, changed) => _m = model;

    public string Text
    {
        get => _m.Text;
        set { if (_m.Text != value) { _m.Text = value; OnPropertyChanged(); Changed(); } }
    }

    public bool IsChecked
    {
        get => _m.IsChecked;
        set { if (_m.IsChecked != value) { _m.IsChecked = value; OnPropertyChanged(); Changed(); } }
    }
}

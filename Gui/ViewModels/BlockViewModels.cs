using NoteTaker.Shared;

namespace NoteTakerGui.ViewModels;

/// <summary>Read-only wrapper over a served block. New block types: add a subclass here and a DataTemplate in MainWindow.xaml.</summary>
public abstract class BlockViewModel : ViewModelBase
{
    protected BlockViewModel(Block model)
    {
        Model = model;
    }

    public Block Model { get; }
}

public class TextBlockViewModel : BlockViewModel
{
    public TextBlockViewModel(TextBlock model) : base(model) => Text = model.Text;

    public string Text { get; }
}

public class CheckboxBlockViewModel : BlockViewModel
{
    public CheckboxBlockViewModel(CheckboxBlock model) : base(model)
    {
        Text = model.Text;
        IsChecked = model.IsChecked;
    }

    public string Text { get; }
    public bool IsChecked { get; }
}

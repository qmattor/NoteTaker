using System.Collections.ObjectModel;
using System.Windows.Input;
using NoteTaker.Core;

namespace NoteTakerGui.ViewModels;

public class NoteViewModel : ViewModelBase
{
    public NoteViewModel(Note model)
    {
        Model = model;
        foreach (var b in model.Blocks)
        {
            var vm = Wrap(b);
            if (vm != null) Blocks.Add(vm);
        }

        AddTextCommand = new RelayCommand(_ => AddBlock(new TextBlock()));
        AddCheckboxCommand = new RelayCommand(_ => AddBlock(new CheckboxBlock()));
        RemoveBlockCommand = new RelayCommand(p =>
        {
            if (p is not BlockViewModel vm) return;
            Model.Blocks.Remove(vm.Model);
            Blocks.Remove(vm);
            Touch();
        });
    }

    public Note Model { get; }
    public ObservableCollection<BlockViewModel> Blocks { get; } = new();

    public ICommand AddTextCommand { get; }
    public ICommand AddCheckboxCommand { get; }
    public ICommand RemoveBlockCommand { get; }

    public string Title
    {
        get => Model.Title;
        set { if (Model.Title != value) { Model.Title = value; OnPropertyChanged(); Touch(); } }
    }

    private void AddBlock(Block block)
    {
        Model.Blocks.Add(block);
        Blocks.Add(Wrap(block)!);
        Touch();
    }

    private BlockViewModel? Wrap(Block block) => block switch
    {
        TextBlock t => new TextBlockViewModel(t, Touch),
        CheckboxBlock c => new CheckboxBlockViewModel(c, Touch),
        _ => null, // e.g. ItemLinkBlock: no UI yet
    };

    private void Touch() => Model.UpdatedAt = DateTime.UtcNow;
}

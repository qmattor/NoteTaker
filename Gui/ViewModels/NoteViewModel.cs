using System.Collections.ObjectModel;
using NoteTaker.Shared;

namespace NoteTakerGui.ViewModels;

/// <summary>A note as served by the service. Read-only.</summary>
public class NoteViewModel : ViewModelBase
{
    public NoteViewModel(Note model)
    {
        Title = model.Title;

        foreach (Block block in model.Blocks)
        {
            BlockViewModel? vm = Wrap(block);
            if (vm != null) Blocks.Add(vm);
        }
    }

    public string Title { get; }
    public ObservableCollection<BlockViewModel> Blocks { get; } = new();

    private static BlockViewModel? Wrap(Block block) => block switch
    {
        TextBlock t => new TextBlockViewModel(t),
        CheckboxBlock c => new CheckboxBlockViewModel(c),
        _ => null, // e.g. ItemLinkBlock: no UI yet
    };
}

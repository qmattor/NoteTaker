using System.Collections.ObjectModel;
using NoteTaker.Shared;

namespace NoteTakerGui.ViewModels;

/// <summary>Tree node built from one row of the service's outline. Read-only.</summary>
public class NodeViewModel : ViewModelBase
{
    private readonly Action<NodeViewModel> _onSelected;
    private bool _isExpanded;
    private bool _isSelected;

    public NodeViewModel(OutlineItem item, Action<NodeViewModel> onSelected)
    {
        Item = item;
        _onSelected = onSelected;
    }

    public OutlineItem Item { get; }
    public ObservableCollection<NodeViewModel> Children { get; } = new();

    public Guid Id => Item.Id;
    public string Title => Item.Title;
    public bool IsGoal => Item.Kind == "goal";
    public bool IsDone => Item.Status == ItemStatus.Done;
    public string DueText => Item.DueDate is { } d ? $"due {d:MMM d}" : "";

    public bool IsExpanded
    {
        get => _isExpanded;
        set => Set(ref _isExpanded, value);
    }

    public bool IsSelected
    {
        get => _isSelected;
        set { if (Set(ref _isSelected, value) && value) _onSelected(this); }
    }
}

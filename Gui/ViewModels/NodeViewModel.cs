using System.Collections.ObjectModel;
using NoteTaker.Core;

namespace NoteTakerGui.ViewModels;

/// <summary>Tree node wrapping a Goal or a TaskItem.</summary>
public class NodeViewModel : ViewModelBase
{
    private readonly Action<NodeViewModel> _onSelected;
    private bool _isExpanded;
    private bool _isSelected;

    public NodeViewModel(Node model, NodeViewModel? parent, Action<NodeViewModel> onSelected)
    {
        Model = model;
        Parent = parent;
        _onSelected = onSelected;
    }

    public Node Model { get; }
    public NodeViewModel? Parent { get; }
    public ObservableCollection<NodeViewModel> Children { get; } = new();

    public bool IsGoal => Model is Goal;

    public string Title
    {
        get => Model.Title;
        set { if (Model.Title != value) { Model.Title = value; OnPropertyChanged(); Touch(); } }
    }

    public string Summary
    {
        get => Model.Summary;
        set { if (Model.Summary != value) { Model.Summary = value; OnPropertyChanged(); Touch(); } }
    }

    public bool IsDone
    {
        get => Model.Status == ItemStatus.Done;
        set
        {
            var status = value ? ItemStatus.Done : ItemStatus.Open;
            if (Model.Status != status) { Model.Status = status; OnPropertyChanged(); Touch(); }
        }
    }

    // DatePicker works with DateTime?; Core stores a DateOnly?.
    public DateTime? DueDate
    {
        get => Model.DueDate?.ToDateTime(TimeOnly.MinValue);
        set
        {
            var d = value is null ? (DateOnly?)null : DateOnly.FromDateTime(value.Value);
            if (Model.DueDate != d)
            {
                Model.DueDate = d;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DueText));
                Touch();
            }
        }
    }

    public string DueText => Model.DueDate is { } d ? $"due {d:MMM d}" : "";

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

    private void Touch() => Model.UpdatedAt = DateTime.UtcNow;
}

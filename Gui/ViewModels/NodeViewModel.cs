using System.Collections.ObjectModel;
using NoteTaker.Core;

namespace NoteTakerGui.ViewModels;

/// <summary>Tree node wrapping a Goal or a TaskItem. Edits are saved through NoteService.</summary>
public class NodeViewModel : ViewModelBase
{
    private readonly NoteService _service;
    private readonly Action<NodeViewModel> _onSelected;
    private bool _isExpanded;
    private bool _isSelected;

    public NodeViewModel(Node model, NodeViewModel? parent, NoteService service, Action<NodeViewModel> onSelected)
    {
        Model = model;
        Parent = parent;
        _service = service;
        _onSelected = onSelected;
    }

    public Node Model { get; }
    public NodeViewModel? Parent { get; }
    public ObservableCollection<NodeViewModel> Children { get; } = new();

    public bool IsGoal => Model is Goal;

    public string Title
    {
        get => Model.Title;
        set { if (Model.Title != value) { Model.Title = value; OnPropertyChanged(); Save(); } }
    }

    public string Summary
    {
        get => Model.Summary;
        set { if (Model.Summary != value) { Model.Summary = value; OnPropertyChanged(); Save(); } }
    }

    public bool IsDone
    {
        get => Model.Status == ItemStatus.Done;
        set
        {
            ItemStatus status = value ? ItemStatus.Done : ItemStatus.Open;
            if (Model.Status != status) { Model.Status = status; OnPropertyChanged(); Save(); }
        }
    }

    // DatePicker works with DateTime?; Core stores a DateOnly?.
    public DateTime? DueDate
    {
        get => Model.DueDate?.ToDateTime(TimeOnly.MinValue);
        set
        {
            DateOnly? d = value is null ? (DateOnly?)null : DateOnly.FromDateTime(value.Value);
            if (Model.DueDate != d)
            {
                Model.DueDate = d;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DueText));
                Save();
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

    private void Save() => _service.Save(Model);
}

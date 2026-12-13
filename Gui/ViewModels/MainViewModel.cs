using System.Collections.ObjectModel;
using System.Windows.Input;
using NoteTaker.Core;

namespace NoteTakerGui.ViewModels;

/// <summary>
/// In-memory working copy (no persistence yet).
/// A note is tied to a goal/task by a Link: SourceId = note, TargetId = goal/task.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private static readonly Guid LocalUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    private readonly List<Note> _notes = new();
    private readonly List<Link> _links = new();
    private NodeViewModel? _selectedNode;
    private NoteViewModel? _selectedNote;

    public MainViewModel()
    {
        AddGoalCommand = new RelayCommand(_ => AddGoal());
        AddTaskCommand = new RelayCommand(_ => AddTask(), _ => SelectedNode != null);
        DeleteCommand = new RelayCommand(_ => DeleteSelected(), _ => SelectedNode != null);
        CreateNoteCommand = new RelayCommand(_ => CreateNote(), _ => SelectedNode != null && SelectedNote == null);

        Seed();
    }

    public ObservableCollection<NodeViewModel> Roots { get; } = new();

    /// <summary>Shown in the banner above the note area.</summary>
    public string TodayText { get; } = DateTime.Now.ToString("dddd, MMMM d, yyyy");

    public NodeViewModel? SelectedNode
    {
        get => _selectedNode;
        private set
        {
            if (!Set(ref _selectedNode, value)) return;
            SelectedNote = FindNoteFor(value);
        }
    }

    public NoteViewModel? SelectedNote
    {
        get => _selectedNote;
        private set => Set(ref _selectedNote, value);
    }

    public ICommand AddGoalCommand { get; }
    public ICommand AddTaskCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CreateNoteCommand { get; }

    private NodeViewModel CreateVm(Node model, NodeViewModel? parent) => new(model, parent, n => SelectedNode = n);

    private NodeViewModel AddGoal(string title = "New goal", bool select = true)
    {
        var vm = CreateVm(new Goal { UserId = LocalUserId, Title = title }, null);
        Roots.Add(vm);
        if (select) vm.IsSelected = true;
        return vm;
    }

    private NodeViewModel AddTask(NodeViewModel? parent = null, string title = "New task", bool select = true)
    {
        parent ??= SelectedNode!;
        var model = new TaskItem { UserId = LocalUserId, ParentId = parent.Model.Id, Title = title };
        var vm = CreateVm(model, parent);
        parent.Children.Add(vm);
        parent.IsExpanded = true;
        if (select) vm.IsSelected = true;
        return vm;
    }

    private void DeleteSelected()
    {
        var node = SelectedNode;
        if (node is null) return;

        var ids = new HashSet<Guid>();
        Collect(node, ids);

        if (node.Parent is null) Roots.Remove(node);
        else node.Parent.Children.Remove(node);

        // Notes that were tied to the deleted nodes go with them.
        var noteIds = _links.Where(l => ids.Contains(l.TargetId)).Select(l => l.SourceId).ToHashSet();
        _notes.RemoveAll(n => noteIds.Contains(n.Id));
        _links.RemoveAll(l => ids.Contains(l.TargetId) || noteIds.Contains(l.SourceId));

        SelectedNode = null;
    }

    private static void Collect(NodeViewModel node, HashSet<Guid> ids)
    {
        ids.Add(node.Model.Id);
        foreach (var c in node.Children) Collect(c, ids);
    }

    private void CreateNote()
    {
        if (SelectedNode is { } node) SelectedNote = CreateNoteFor(node);
    }

    private NoteViewModel CreateNoteFor(NodeViewModel node)
    {
        var note = new Note { UserId = LocalUserId, Title = node.Title };
        note.Blocks.Add(new TextBlock());
        _notes.Add(note);
        _links.Add(new Link { UserId = LocalUserId, SourceId = note.Id, TargetId = node.Model.Id });
        return new NoteViewModel(note);
    }

    private NoteViewModel? FindNoteFor(NodeViewModel? node)
    {
        if (node is null) return null;
        foreach (var link in _links.Where(l => l.TargetId == node.Model.Id))
        {
            var note = _notes.FirstOrDefault(n => n.Id == link.SourceId);
            if (note != null) return new NoteViewModel(note);
        }
        return null;
    }

    // A little starter data so the window isn't empty on first run. Delete freely.
    private void Seed()
    {
        var goal = AddGoal("Welcome", select: false);
        var task = AddTask(goal, "Click me to see my note", select: false);
        AddTask(task, "Subtasks nest to any depth", select: false);
        goal.IsExpanded = true;

        var note = CreateNoteFor(task);
        note.Title = "Welcome";
        ((TextBlockViewModel)note.Blocks[0]).Text = "Notes are lists of blocks. Add text or checkbox blocks below.";
        note.AddCheckboxCommand.Execute(null);
    }
}

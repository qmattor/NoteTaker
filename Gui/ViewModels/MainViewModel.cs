using System.Collections.ObjectModel;
using System.Windows.Input;
using NoteTaker.Core;

namespace NoteTakerGui.ViewModels;

/// <summary>
/// Screen state for the main window: the tree, the selection, and the commands the UI binds to.
/// All rules (parenting, cascade delete, note links) live in Core's NoteService.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly NoteService _service;
    private NodeViewModel? _selectedNode;
    private NoteViewModel? _selectedNote;

    public MainViewModel(NoteService service)
    {
        _service = service;

        AddGoalCommand = new RelayCommand(_ => AddGoal());
        AddTaskCommand = new RelayCommand(_ => AddTask(), _ => SelectedNode != null);
        DeleteCommand = new RelayCommand(_ => DeleteSelected(), _ => SelectedNode != null);
        CreateNoteCommand = new RelayCommand(_ => CreateNote(), _ => SelectedNode != null && SelectedNote == null);

        if (!_service.GetGoals().Any()) Seed();
        LoadTree();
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

    private void LoadTree()
    {
        Roots.Clear();
        foreach (Goal goal in _service.GetGoals())
        {
            NodeViewModel vm = BuildNode(goal, null);
            vm.IsExpanded = true;
            Roots.Add(vm);
        }
    }

    private NodeViewModel BuildNode(Node model, NodeViewModel? parent)
    {
        NodeViewModel vm = new NodeViewModel(model, parent, _service, n => SelectedNode = n);
        foreach (TaskItem task in _service.GetChildTasks(model.Id))
            vm.Children.Add(BuildNode(task, vm));
        return vm;
    }

    private void AddGoal()
    {
        NodeViewModel vm = new NodeViewModel(_service.AddGoal("New goal"), null, _service, n => SelectedNode = n);
        Roots.Add(vm);
        vm.IsSelected = true;
    }

    private void AddTask()
    {
        NodeViewModel? parent = SelectedNode;
        if (parent is null) return;

        NodeViewModel vm = new NodeViewModel(_service.AddTask(parent.Model.Id, "New task"), parent, _service, n => SelectedNode = n);
        parent.Children.Add(vm);
        parent.IsExpanded = true;
        vm.IsSelected = true;
    }

    private void DeleteSelected()
    {
        NodeViewModel? node = SelectedNode;
        if (node is null) return;

        _service.Delete(node.Model.Id);

        if (node.Parent is null) Roots.Remove(node);
        else node.Parent.Children.Remove(node);

        SelectedNode = null;
    }

    private void CreateNote()
    {
        if (SelectedNode is { } node)
            SelectedNote = new NoteViewModel(_service.CreateNote(node.Model.Id, node.Title), _service);
    }

    private NoteViewModel? FindNoteFor(NodeViewModel? node)
    {
        if (node is null) return null;
        Note? note = _service.GetNoteFor(node.Model.Id);
        return note is null ? null : new NoteViewModel(note, _service);
    }

    // A little starter data so the window isn't empty on first run. Delete freely.
    private void Seed()
    {
        Goal goal = _service.AddGoal("Welcome");
        TaskItem task = _service.AddTask(goal.Id, "Click me to see my note");
        _service.AddTask(task.Id, "Subtasks nest to any depth");

        Note note = _service.CreateNote(task.Id, "Welcome");
        ((TextBlock)note.Blocks[0]).Text = "Notes are lists of blocks. Add text or checkbox blocks below.";
        note.Blocks.Add(new CheckboxBlock());
        _service.Save(note);
    }
}

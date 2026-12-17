using System.Collections.ObjectModel;
using System.Windows.Input;
using NoteTaker.Core;
using NoteTaker.Shared;

namespace NoteTakerGui.ViewModels;

/// <summary>
/// Screen state for the main window: the tree, the selection, and what the service served.
/// Read-only for now: the outline and pages come from the API, nothing is written back.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly ApiClient _client;
    private NodeViewModel? _selectedNode;
    private Page? _selectedPage;
    private NoteViewModel? _selectedNote;
    private string _statusText = "";

    public MainViewModel(ApiClient client)
    {
        _client = client;
        RefreshCommand = new RelayCommand(_ => Refresh());
        Refresh();
    }

    public ObservableCollection<NodeViewModel> Roots { get; } = new();

    /// <summary>Shown in the banner above the note area.</summary>
    public string TodayText { get; } = DateTime.Now.ToString("dddd, MMMM d, yyyy");

    public string StatusText
    {
        get => _statusText;
        private set => Set(ref _statusText, value);
    }

    public NodeViewModel? SelectedNode
    {
        get => _selectedNode;
        private set
        {
            if (!Set(ref _selectedNode, value)) return;
            LoadPage(value);
        }
    }

    public Page? SelectedPage
    {
        get => _selectedPage;
        private set => Set(ref _selectedPage, value);
    }

    public NoteViewModel? SelectedNote
    {
        get => _selectedNote;
        private set => Set(ref _selectedNote, value);
    }

    public ICommand RefreshCommand { get; }

    private void Refresh()
    {
        Roots.Clear();
        SelectedNode = null;

        try
        {
            List<OutlineItem> outline = _client.GetOutline();
            BuildTree(outline);
            StatusText = $"Loaded {outline.Count} items from the service.";
        }
        catch (Exception ex)
        {
            StatusText = "Can't reach the service: " + ex.Message;
        }
    }

    // The outline is depth-first, so a parent always arrives before its children.
    private void BuildTree(List<OutlineItem> outline)
    {
        Dictionary<Guid, NodeViewModel> byId = new();
        foreach (OutlineItem item in outline)
        {
            NodeViewModel vm = new(item, n => SelectedNode = n) { IsExpanded = true };
            byId[item.Id] = vm;

            if (item.ParentId is { } parentId && byId.TryGetValue(parentId, out NodeViewModel? parent))
                parent.Children.Add(vm);
            else
                Roots.Add(vm);
        }
    }

    private void LoadPage(NodeViewModel? node)
    {
        SelectedPage = null;
        SelectedNote = null;
        if (node is null) return;

        try
        {
            Page page = _client.GetPage(node.Id);
            SelectedPage = page;
            SelectedNote = page.Note is null ? null : new NoteViewModel(page.Note);
        }
        catch (Exception ex)
        {
            StatusText = "Can't load that page: " + ex.Message;
        }
    }
}

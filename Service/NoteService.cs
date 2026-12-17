using NoteTaker.Shared;

namespace NoteTaker.Service;

/// <summary>
/// The rules for working with goals, tasks, notes and links. Every client (GUI, MCP server)
/// reaches this class through the API, so they cannot disagree. (MCP permission scopes will
/// wrap this on the server side.)
/// </summary>
public class NoteService
{
    private readonly INoteStore _store;

    public NoteService(INoteStore store, Guid userId)
    {
        _store = store;
        UserId = userId;
    }

    public Guid UserId { get; }

    // ----- reading -----

    public IReadOnlyList<Goal> GetGoals() => _store.GetGoals();

    public IReadOnlyList<TaskItem> GetChildTasks(Guid parentId) => _store.GetChildTasks(parentId);

    /// <summary>The note tied to a goal or task, if it has one.</summary>
    public Note? GetNoteFor(Guid nodeId)
    {
        foreach (Link link in _store.GetLinksTo(nodeId))
        {            Note? note = _store.GetNote(link.SourceId);
            if (note != null) return note;
        }
        return null;
    }

    /// <summary>Every goal and task, depth-first, with just enough to draw the tree.</summary>
    public List<OutlineItem> GetOutline()
    {
        List<OutlineItem> outline = new();
        foreach (Goal goal in _store.GetGoals()) AddOutline(goal, null, "goal", outline);
        return outline;
    }

    private void AddOutline(Node node, Guid? parentId, string kind, List<OutlineItem> into)
    {
        into.Add(new OutlineItem(node.Id, parentId, kind, node.Title, node.Status, node.DueDate,
            node.UpdatedAt, GetNoteFor(node.Id) != null));
        foreach (TaskItem child in _store.GetChildTasks(node.Id)) AddOutline(child, node.Id, "task", into);
    }

    /// <summary>The page for a goal or task, or null if the id is unknown.</summary>
    public Page? GetPage(Guid nodeId)
    {
        Node? node = _store.GetNode(nodeId);
        if (node is null) return null;
        return new Page(node.Id, node.Title, node.Summary, GetNoteFor(node.Id));
    }

    // ----- writing -----

    public Goal AddGoal(string title)
    {
        Goal goal = new Goal { UserId = UserId, Title = title };
        _store.Add(goal);
        return goal;
    }

    /// <summary>Adds a task under a goal or another task (exactly one parent).</summary>
    public TaskItem AddTask(Guid parentId, string title)
    {
        if (_store.GetNode(parentId) is null)
            throw new ArgumentException("Parent goal or task not found.", nameof(parentId));

        TaskItem task = new TaskItem { UserId = UserId, ParentId = parentId, Title = title };
        _store.Add(task);
        return task;
    }

    /// <summary>Creates the note for a goal or task, tied to it by a Link (note -> node).</summary>
    public Note CreateNote(Guid nodeId, string title)
    {
        if (_store.GetNode(nodeId) is null)
            throw new ArgumentException("Goal or task not found.", nameof(nodeId));
        if (GetNoteFor(nodeId) != null)
            throw new InvalidOperationException("That goal or task already has a note.");

        Note note = new Note { UserId = UserId, Title = title };
        note.Blocks.Add(new TextBlock());
        _store.Add(note);
        _store.Add(new Link { UserId = UserId, SourceId = note.Id, TargetId = nodeId });
        return note;
    }

    /// <summary>Call after changing a record's fields: stamps UpdatedAt and persists.</summary>
    public void Save(Record record)
    {
        record.Touch();
        _store.Update(record);
    }

    /// <summary>
    /// Deletes a goal or task with all its subtasks, plus the notes tied to any of them
    /// and every link involving those records.
    /// </summary>
    public void Delete(Guid nodeId)
    {
        Node? root = _store.GetNode(nodeId);
        if (root is null) return;

        List<Node> subtree = new List<Node>();
        Collect(root, subtree);

        foreach (Node node in subtree)
        {
            foreach (Link link in _store.GetLinksTo(node.Id))
            {
                Note? note = _store.GetNote(link.SourceId);
                if (note != null)
                {
                    foreach (Link outgoing in _store.GetLinksFrom(note.Id)) _store.Remove(outgoing);
                    _store.Remove(note);
                }
                _store.Remove(link);
            }
            foreach (Link outgoing in _store.GetLinksFrom(node.Id)) _store.Remove(outgoing);
        }

        // Children first, so no task is ever left pointing at a missing parent.
        for (int i = subtree.Count - 1; i >= 0; i--) _store.Remove(subtree[i]);
    }

    private void Collect(Node node, List<Node> into)
    {
        into.Add(node);
        foreach (TaskItem child in _store.GetChildTasks(node.Id)) Collect(child, into);
    }
}

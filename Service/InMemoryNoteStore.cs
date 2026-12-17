using NoteTaker.Shared;

namespace NoteTaker.Service;

public class InMemoryNoteStore : INoteStore
{
    private readonly List<Goal> _goals = new();
    private readonly List<TaskItem> _tasks = new();
    private readonly List<Note> _notes = new();
    private readonly List<Link> _links = new();

    public IReadOnlyList<Goal> GetGoals() => _goals.ToList();

    public IReadOnlyList<TaskItem> GetChildTasks(Guid parentId) =>
        _tasks.Where(t => t.ParentId == parentId).ToList();

    public Node? GetNode(Guid id) =>
        _goals.FirstOrDefault(g => g.Id == id) as Node ?? _tasks.FirstOrDefault(t => t.Id == id);

    public Note? GetNote(Guid id) => _notes.FirstOrDefault(n => n.Id == id);

    public IReadOnlyList<Link> GetLinksTo(Guid targetId) =>
        _links.Where(l => l.TargetId == targetId).ToList();

    public IReadOnlyList<Link> GetLinksFrom(Guid sourceId) =>
        _links.Where(l => l.SourceId == sourceId).ToList();

    public void Add(Record record)
    {
        switch (record)
        {
            case Goal g: _goals.Add(g); break;
            case TaskItem t: _tasks.Add(t); break;
            case Note n: _notes.Add(n); break;
            case Link l: _links.Add(l); break;
            default: throw new ArgumentException($"Unsupported record type {record.GetType().Name}");
        }
    }

    // Records are the same instances the callers hold, so there is nothing to write back.
    public void Update(Record record) { }

    public void Remove(Record record)
    {
        switch (record)
        {
            case Goal g: _goals.Remove(g); break;
            case TaskItem t: _tasks.Remove(t); break;
            case Note n: _notes.Remove(n); break;
            case Link l: _links.Remove(l); break;
            default: throw new ArgumentException($"Unsupported record type {record.GetType().Name}");
        }
    }
}

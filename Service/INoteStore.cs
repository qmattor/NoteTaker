using NoteTaker.Shared;

namespace NoteTaker.Service;

/// <summary>
/// Where records live. NoteService holds the rules; a store only reads and writes.
/// In-memory now, SQLite/Azure later, with no change to NoteService or its callers.
/// </summary>
public interface INoteStore
{
    IReadOnlyList<Goal> GetGoals();
    IReadOnlyList<TaskItem> GetChildTasks(Guid parentId);
    Node? GetNode(Guid id);                       // goal or task
    Note? GetNote(Guid id);
    IReadOnlyList<Link> GetLinksTo(Guid targetId);
    IReadOnlyList<Link> GetLinksFrom(Guid sourceId);

    void Add(Record record);
    void Update(Record record);
    void Remove(Record record);
}

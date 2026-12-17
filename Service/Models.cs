using NoteTaker.Shared;

namespace NoteTaker.Service;

// Basic data model (Phase 0). Principles from the README:
//  - every record: UUID Id, UserId, UpdatedAt
//  - strict one-parent tree via ParentId
//  - note bodies are a JSON list of typed blocks
//  - backlinks are rows in a links table (source id -> target id)
// Nothing here is added "just in case"; extend when a phase needs it.

/// <summary>Fields shared by goals and tasks.</summary>
public abstract class Node : Record
{
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";    // backlinks typically live here
    public ItemStatus Status { get; set; } = ItemStatus.Open;
    public DateOnly? DueDate { get; set; }       // optional; a calendar date, no time zone
}

/// <summary>A root of the forest. Goals have no parent.</summary>
public class Goal : Node
{
}

/// <summary>
/// A task or subtask. Has exactly one parent: a Goal or another TaskItem (ParentId is
/// that record's Id). Cross-relevance is expressed with Links, never a second parent.
/// </summary>
public class TaskItem : Node
{
    public Guid ParentId { get; set; }
}

/// <summary>A custom note outline; stamped into new notes via CreateNote().</summary>
public class Template : Record
{
    public string Name { get; set; } = "";
    public List<Block> Blocks { get; set; } = new();   // stored as JSON

    public Note CreateNote(string title) => new()
    {
        UserId = UserId,
        Title = title,
        // Round-trip through JSON so the new note gets its own copies of the blocks.
        Blocks = BlockJson.Clone(Blocks),
    };
}

/// <summary>
/// Backlink: SourceId points at TargetId. Ids can refer to any record
/// (goal, task, note, later meetings). Reverse lookup = query by TargetId.
/// </summary>
public class Link : Record
{
    public Guid SourceId { get; set; }
    public Guid TargetId { get; set; }
}

/// <summary>JSON helpers for block lists (used for the DB column and for cloning).</summary>
public static class BlockJson
{
    public static string Serialize(List<Block> blocks) =>
        System.Text.Json.JsonSerializer.Serialize(blocks);

    public static List<Block> Deserialize(string json) =>
        System.Text.Json.JsonSerializer.Deserialize<List<Block>>(json) ?? new();

    public static List<Block> Clone(List<Block> blocks) => Deserialize(Serialize(blocks));
}
